using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Santa's arms, cut out of a person of the Poly Christmas pack. The bones of the fingers are bent into
    /// three poses, and every pose is saved as a mesh of its own: fingers point along Z, the back of the
    /// hand is up, the thumb of the right hand points to the left.
    /// </summary>
    internal static class HandMeshes
    {
        private const string Folder = "Assets/_Project/Art/Hands";
        private const string Person = "Man_Santahat_Christmas";
        private const string TexturePath =
            "Assets/ThirdParty/polyperfect/Poly Christmas/Textures/Universal/Universal_A_Alb.png";

        /// <summary>Size of the hands compared to the person, because a held box is small as well.</summary>
        private const float Scale = 0.45f;

        // Colours of the person in the texture of the pack.
        private static readonly Color32 SleeveColor = new Color32(0x85, 0x29, 0x29, 255);
        private static readonly Color32 CuffColor = new Color32(0x5D, 0x11, 0x11, 255);

        internal struct Hand
        {
            /// <summary>Submesh 0 is the hand, 1 the sleeve, 2 the fur.</summary>
            public Mesh Mesh;

            /// <summary>Middle of the palm, or of the fist, from the origin of the mesh.</summary>
            public Vector3 Center;

            /// <summary>The end of the index finger.</summary>
            public Vector3 FingerTip;
        }

        /// <summary>Degrees the joints are bent towards the palm, from the hand to the tip.</summary>
        private struct Pose
        {
            public Vector3 Fingers;

            /// <summary>Around the arm, then the two joints towards the palm.</summary>
            public Vector3 Thumb;
        }

        /// <summary>
        /// A flat hand that lies on the side of a box. The origin is in the middle of the palm, and no part of
        /// the hand is below it.
        /// </summary>
        public static Hand LeftHold() => Create("LeftHold", true, true, new Pose
        {
            Fingers = new Vector3(-19f, -2f, 3f), Thumb = new Vector3(-32f, 0f, 0f)
        });

        /// <summary>A hand that picks at the paper.</summary>
        public static Hand RightPick() => Create("RightPick", false, false, new Pose
        {
            Fingers = new Vector3(18f, 28f, 18f), Thumb = new Vector3(34f, 12f, 10f)
        });

        /// <summary>A fist around a handle. The origin is inside of it.</summary>
        public static Hand RightGrip() => Create("RightGrip", false, false, new Pose
        {
            Fingers = new Vector3(52f, 78f, 48f), Thumb = new Vector3(52f, 38f, 34f)
        });

        private static Hand Create(string name, bool isLeft, bool isFlat, Pose pose)
        {
            CreateFolder(Folder);
            GameObject person = Object.Instantiate(ChristmasPack.LoadPerson(Person));
            try
            {
                return Bake(name, person, isLeft, isFlat, pose);
            }
            finally
            {
                Object.DestroyImmediate(person);
            }
        }

        // The person stands with the arms out: the right hand points along X, its palm looks down.
        private static Hand Bake(string name, GameObject person, bool isLeft, bool isFlat, Pose pose)
        {
            var skin = person.GetComponentInChildren<SkinnedMeshRenderer>();
            var bones = new Dictionary<string, Transform>();
            foreach (Transform bone in skin.bones)
                bones[bone.name] = bone;

            foreach (string finger in new[] { "Index", "Middle", "Ring", "Pinky" })
            {
                for (int i = 0; i < 3; i++)
                    bones[$"RightHand{finger}{i + 1}"].Rotate(Vector3.forward, -pose.Fingers[i], Space.World);
            }

            bones["RightHandThumb1"].Rotate(Vector3.right, pose.Thumb.x, Space.World);
            bones["RightHandThumb2"].Rotate(Vector3.up, pose.Thumb.y, Space.World);
            bones["RightHandThumb3"].Rotate(Vector3.up, pose.Thumb.z, Space.World);

            Vector3 wrist = bones["RightHand"].position;
            Vector3 knuckles = (bones["RightHandIndex1"].position + bones["RightHandPinky1"].position) * 0.5f;
            Vector3 tip = bones["RightHandIndex4"].position;
            Vector3 fist = (bones["RightHandMiddle1"].position + bones["RightHandMiddle3"].position) * 0.5f;

            (Vector3[] points, Vector3[] normals) = Skin(skin);
            List<int>[] parts = FindArm(skin);
            var palm = new Vector3(Mathf.Lerp(wrist.x, knuckles.x, 0.75f), 0f, knuckles.z);
            if (isFlat)
            {
                // The lowest point of the hand touches the box.
                palm.y = float.MaxValue;
                foreach (int index in parts[0])
                    palm.y = Mathf.Min(palm.y, points[index].y);
            }

            Vector3 origin = isFlat ? palm : fist;

            // X becomes Z, the thumb points along -X; the left hand is the mirror image.
            float side = isLeft ? 1f : -1f;
            Vector3 Turn(Vector3 v) => new Vector3(v.z * side, v.y, v.x);
            Vector3 Place(Vector3 v) => Turn(v - origin) * Scale;

            var vertices = new List<Vector3>();
            var directions = new List<Vector3>();
            var triangles = new List<int>[3];
            for (int part = 0; part < triangles.Length; part++)
            {
                triangles[part] = new List<int>();
                var known = new Dictionary<int, int>();
                foreach (int index in parts[part])
                {
                    if (!known.TryGetValue(index, out int slot))
                    {
                        slot = vertices.Count;
                        known.Add(index, slot);
                        vertices.Add(Place(points[index]));
                        directions.Add(Turn(normals[index]));
                    }

                    triangles[part].Add(slot);
                }
            }

            // Swapping X and Z mirrors the mesh once; for the right hand the other sign mirrors it back.
            if (isLeft)
            {
                foreach (List<int> list in triangles)
                    list.Reverse();
            }

            Vector3 cuff = wrist + new Vector3(-0.022f, -0.006f, -0.006f);
            AddFur(Place(cuff), vertices, directions, triangles[2]);

            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetNormals(directions);
            mesh.subMeshCount = triangles.Length;
            for (int i = 0; i < triangles.Length; i++)
                mesh.SetTriangles(triangles[i], i);
            mesh.RecalculateBounds();

            return new Hand
            {
                Mesh = OverwriteMesh($"{Folder}/{name}.asset", mesh),
                Center = Place(new Vector3(palm.x, (wrist.y + fist.y) * 0.5f, palm.z)),
                FingerTip = Place(tip)
            };
        }

        private static (Vector3[] Points, Vector3[] Normals) Skin(SkinnedMeshRenderer renderer)
        {
            Mesh mesh = renderer.sharedMesh;
            Vector3[] points = mesh.vertices;
            Vector3[] normals = mesh.normals;
            BoneWeight[] weights = mesh.boneWeights;
            Matrix4x4[] matrices = mesh.bindposes;
            for (int i = 0; i < matrices.Length; i++)
                matrices[i] = renderer.bones[i].localToWorldMatrix * matrices[i];

            for (int i = 0; i < points.Length; i++)
            {
                BoneWeight weight = weights[i];
                var matrix = new Matrix4x4();
                for (int j = 0; j < 16; j++)
                {
                    matrix[j] = matrices[weight.boneIndex0][j] * weight.weight0 + matrices[weight.boneIndex1][j] * weight.weight1 +
                                matrices[weight.boneIndex2][j] * weight.weight2 + matrices[weight.boneIndex3][j] * weight.weight3;
                }

                points[i] = matrix.MultiplyPoint3x4(points[i]);
                normals[i] = matrix.MultiplyVector(normals[i]).normalized;
            }

            return (points, normals);
        }

        /// <summary>The triangles of the right arm: hand, sleeve and cuff.</summary>
        private static List<int>[] FindArm(SkinnedMeshRenderer renderer)
        {
            Mesh mesh = renderer.sharedMesh;
            BoneWeight[] weights = mesh.boneWeights;
            Vector2[] uvs = mesh.uv;
            var texture = new Texture2D(2, 2);
            texture.LoadImage(System.IO.File.ReadAllBytes(TexturePath));

            bool IsArm(int index)
            {
                string bone = renderer.bones[weights[index].boneIndex0].name;
                return bone.StartsWith("RightArm") || bone.StartsWith("RightForeArm") || bone.StartsWith("RightHand");
            }

            var parts = new[] { new List<int>(), new List<int>(), new List<int>() };
            int[] triangles = mesh.triangles;
            for (int i = 0; i < triangles.Length; i += 3)
            {
                if (!IsArm(triangles[i]) || !IsArm(triangles[i + 1]) || !IsArm(triangles[i + 2]))
                    continue;

                Vector2 uv = uvs[triangles[i]];
                Color32 color = texture.GetPixel((int)(uv.x * texture.width), (int)(uv.y * texture.height));
                int part = IsSame(color, SleeveColor) ? 1 : IsSame(color, CuffColor) ? 2 : 0;
                for (int j = 0; j < 3; j++)
                    parts[part].Add(triangles[i + j]);
            }

            Object.DestroyImmediate(texture);
            return parts;
        }

        private static bool IsSame(Color32 a, Color32 b) =>
            Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < 12;

        /// <summary>A thick, uneven ring of white fur around the wrist.</summary>
        private static void AddFur(Vector3 center, List<Vector3> vertices, List<Vector3> normals, List<int> triangles)
        {
            const int around = 14;
            const int across = 7;
            var random = new System.Random(3);
            var radius = new Vector2(0.0265f, 0.0195f);
            var points = new Vector3[around, across];
            for (int i = 0; i < around; i++)
            {
                float u = i * 2f * Mathf.PI / around;
                for (int j = 0; j < across; j++)
                {
                    float v = j * 2f * Mathf.PI / across;
                    float thickness = 0.0095f + (float)random.NextDouble() * 0.0025f;
                    float outwards = Mathf.Cos(v) * thickness;
                    points[i, j] = center + new Vector3(Mathf.Cos(u) * (radius.x + outwards), Mathf.Sin(u) * (radius.y + outwards),
                        Mathf.Sin(v) * thickness * 1.5f);
                }
            }

            void Add(Vector3 a, Vector3 b, Vector3 c, Vector3 inside)
            {
                Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
                if (Vector3.Dot(normal, a - inside) < 0f)
                {
                    (b, c) = (c, b);
                    normal = -normal;
                }

                foreach (Vector3 point in new[] { a, b, c })
                {
                    triangles.Add(vertices.Count);
                    vertices.Add(point);
                    normals.Add(normal);
                }
            }

            for (int i = 0; i < around; i++)
            {
                float u = (i + 0.5f) * 2f * Mathf.PI / around;
                Vector3 inside = center + new Vector3(Mathf.Cos(u) * radius.x, Mathf.Sin(u) * radius.y, 0f);
                for (int j = 0; j < across; j++)
                {
                    Vector3 a = points[i, j];
                    Vector3 b = points[(i + 1) % around, j];
                    Vector3 c = points[(i + 1) % around, (j + 1) % across];
                    Vector3 d = points[i, (j + 1) % across];
                    Add(a, b, c, inside);
                    Add(a, c, d, inside);
                }
            }
        }
    }
}
