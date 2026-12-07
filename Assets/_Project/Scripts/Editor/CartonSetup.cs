using System;
using System.Collections.Generic;
using Noel.Presentation;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static Noel.Editor.GiftSetup;
using static Noel.Editor.SetupUtility;
using Object = UnityEngine.Object;

namespace Noel.Editor
{
    /// <summary>
    /// The cardboard box below the wrapping paper: a printed, hollow carton with tape, four flaps on
    /// hinges, crumpled paper inside and light that shines out.
    /// </summary>
    internal static class CartonSetup
    {
        internal const string Folder = "Assets/_Project/Art/Carton";

        private const float Half = 0.48f;
        private const float Height = 0.94f;
        private const float Wall = 0.03f;
        private const float Inner = Half - Wall;

        /// <summary>Puts the carton into gift boxes that were built before it existed. Can be run again.</summary>
        [MenuItem("Noel/Setup/Rebuild Gift Carton")]
        public static void Rebuild()
        {
            AssetDatabase.DeleteAsset(Folder);
            AssetDatabase.DeleteAsset("Assets/_Project/Materials/Carton.mat");
            AssetDatabase.DeleteAsset("Assets/_Project/Materials/Carton_Light.mat");
            using (var box = new PrefabUtility.EditPrefabContentsScope(BoxPath))
            {
                Transform visual = box.prefabContentsRoot.transform.Find("Visual");
                foreach (string old in new[] { "Body", "Lid", "Carton" })
                {
                    Transform part = visual.Find(old);
                    if (part != null)
                        Object.DestroyImmediate(part.gameObject);
                }

                Add(visual, box.prefabContentsRoot.GetComponent<GiftBoxView>());
            }

            AssetDatabase.SaveAssets();
        }

        /// <summary>Adds the carton below the paper, which is already there, and connects it.</summary>
        public static void Add(Transform visual, GiftBoxView view)
        {
            CreateFolder(Folder);
            Material card = GetOrCreateMaterial("Carton", "Universal Render Pipeline/Lit", m =>
            {
                (Texture2D color, Texture2D normal) = CartonTexture.CreateAtlas();
                m.SetTexture("_BaseMap", color);
                m.SetTexture("_BumpMap", normal);
                m.EnableKeyword("_NORMALMAP");
                m.SetFloat("_Smoothness", 0.12f);
            });
            Material light = GetOrCreateMaterial("Carton_Light", "Universal Render Pipeline/Unlit", m =>
            {
                m.SetTexture("_BaseMap", CartonTexture.CreateLight());
                m.SetColor("_BaseColor", new Color(1.5f, 1.05f, 0.45f, 0.55f));
                m.SetFloat("_Cull", (float)CullMode.Off);
                ChristmasPack.MakeTransparent(m, BlendMode.One);
            });

            Transform carton = AddGroup(visual, "Carton", Vector3.zero);
            AddMesh(carton, "Body", "Body", Vector3.zero, 0f, card, BuildBody);
            AddMesh(carton, "Filling", "Filling", Vector3.zero, 0f, card, BuildFilling);

            // The short flaps lie below the long ones, as in every parcel.
            Mesh LongFlap() => BuildFlap(Half * 2f, Half - 0.002f);
            Mesh ShortFlap() => BuildFlap(Half * 2f - 0.04f, 0.36f);
            var flaps = new Object[]
            {
                AddMesh(carton, "FlapFront", "FlapLong", new Vector3(0f, 0.974f, -Half), 0f, card, LongFlap),
                AddMesh(carton, "FlapBack", "FlapLong", new Vector3(0f, 0.974f, Half), 180f, card, LongFlap),
                AddMesh(carton, "FlapLeft", "FlapShort", new Vector3(-Half, 0.956f, 0f), 90f, card, ShortFlap),
                AddMesh(carton, "FlapRight", "FlapShort", new Vector3(Half, 0.956f, 0f), -90f, card, ShortFlap)
            };
            Transform tape = AddMesh(carton, "Tape", "Tape", Vector3.zero, 0f, card, BuildTape);
            Transform shaft = AddMesh(carton, "Light", "Light", new Vector3(0f, 0.5f, 0f), 0f, light, BuildLight);
            var renderer = shaft.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            SetReferences(view, ("_carton", carton), ("_tape", tape), ("_light", shaft));
            SetReferenceArray(view, "_flaps", flaps);
            TearPaperEdges(visual.Find("Paper"));
        }

        private static Transform AddMesh(Transform parent, string name, string mesh, Vector3 position, float yaw,
            Material material, Func<Mesh> build)
        {
            Transform part = AddGroup(parent, name, position);
            part.localRotation = Quaternion.Euler(0f, yaw, 0f);
            part.gameObject.AddComponent<MeshFilter>().sharedMesh = GetOrCreateMesh($"{Folder}/{mesh}.asset", build);
            part.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
            return part;
        }

        // Both halves of a side share one ragged line, so the paper looks whole until it is ripped.
        private static void TearPaperEdges(Transform paper)
        {
            Mesh left = GetOrCreateMesh(Folder + "/PaperLeft.asset", () => BuildPaper(-1f));
            Mesh right = GetOrCreateMesh(Folder + "/PaperRight.asset", () => BuildPaper(1f));
            var center = new Vector3(0f, 0.5f, 0f);
            foreach (Transform piece in paper)
            {
                float x = (Quaternion.Inverse(piece.localRotation) * (piece.localPosition - center)).x;
                piece.GetComponent<MeshFilter>().sharedMesh = x < 0f ? left : right;
            }
        }

        /// <summary>A part of a part of the atlas, a little away from its neighbours.</summary>
        private static Rect Inside(Rect part, float y = 0f, float height = 1f)
        {
            const float seam = 4f / CartonTexture.AtlasSize;
            float h = part.height - seam * 2f;
            return new Rect(part.x + seam, part.y + seam + y * h, part.width - seam * 2f, height * h);
        }

        private static Mesh BuildBody()
        {
            var mesh = new MeshBuilder();
            for (int i = 0; i < 4; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, i * 90f, 0f);
                mesh.Quad(turn * new Vector3(0f, Height / 2f, -Half), turn * new Vector3(Half, 0f, 0f),
                    new Vector3(0f, Height / 2f, 0f), Inside(CartonTexture.Side));
                mesh.Quad(turn * new Vector3(0f, (Height + Wall) / 2f, -Inner), turn * new Vector3(-Inner, 0f, 0f),
                    new Vector3(0f, (Height - Wall) / 2f, 0f), Inside(CartonTexture.Lining));
                mesh.Quad(turn * new Vector3(0f, Height, -Half + Wall / 2f), turn * new Vector3(i % 2 == 0 ? Half : Inner, 0f, 0f),
                    turn * new Vector3(0f, 0f, Wall / 2f), Inside(CartonTexture.Edge));
            }

            mesh.Quad(Vector3.zero, new Vector3(Half, 0f, 0f), new Vector3(0f, 0f, -Half), Inside(CartonTexture.Flap));
            mesh.Quad(new Vector3(0f, Wall, 0f), new Vector3(Inner, 0f, 0f), new Vector3(0f, 0f, Inner),
                Inside(CartonTexture.Lining, 0f, 0.2f));
            return mesh.Build();
        }

        /// <summary>Crumpled paper the toy lies on.</summary>
        private static Mesh BuildFilling()
        {
            const int cells = 9;
            var random = new System.Random(7);
            var points = new Vector3[cells + 1, cells + 1];
            for (int x = 0; x <= cells; x++)
            {
                for (int z = 0; z <= cells; z++)
                {
                    float shift = x == 0 || z == 0 || x == cells || z == cells ? 0f : 0.07f;
                    points[x, z] = new Vector3(
                        Mathf.Lerp(-Inner, Inner, x / (float)cells) + ((float)random.NextDouble() - 0.5f) * shift,
                        0.42f + (float)random.NextDouble() * 0.15f,
                        Mathf.Lerp(-Inner, Inner, z / (float)cells) + ((float)random.NextDouble() - 0.5f) * shift);
                }
            }

            Rect uv = Inside(CartonTexture.Crumple);
            Vector2 Uv(Vector3 point) => Rect.NormalizedToPoint(uv,
                new Vector2(Mathf.InverseLerp(-Inner, Inner, point.x), Mathf.InverseLerp(-Inner, Inner, point.z)));

            var mesh = new MeshBuilder();
            for (int x = 0; x < cells; x++)
            {
                for (int z = 0; z < cells; z++)
                {
                    Vector3 a = points[x, z];
                    Vector3 b = points[x, z + 1];
                    Vector3 c = points[x + 1, z + 1];
                    Vector3 d = points[x + 1, z];
                    mesh.Triangle(a, b, c, Uv(a), Uv(b), Uv(c));
                    mesh.Triangle(a, c, d, Uv(a), Uv(c), Uv(d));
                }
            }

            return mesh.Build();
        }

        /// <summary>Its hinge is the origin; closed it lies along the Z axis.</summary>
        private static Mesh BuildFlap(float width, float length)
        {
            const float thickness = 0.016f;
            var right = new Vector3(width / 2f, 0f, 0f);
            var along = new Vector3(0f, 0f, length / 2f);
            var up = new Vector3(0f, thickness / 2f, 0f);
            var middle = new Vector3(0f, -thickness / 2f, length / 2f);
            Rect face = Inside(CartonTexture.Flap, 0f, length);
            Rect edge = Inside(CartonTexture.Edge, 0.2f, 0.6f);

            var mesh = new MeshBuilder();
            mesh.Quad(middle + up, right, along, face);
            mesh.Quad(middle - up, -right, along, face);
            mesh.Quad(middle + along, -right, up, edge);
            mesh.Quad(middle - right, -along, up, edge);
            mesh.Quad(middle + right, along, up, edge);
            return mesh.Build();
        }

        private static Mesh BuildTape()
        {
            const float width = 0.07f;
            const float top = 0.98f;
            const float side = 0.484f;
            const float drop = 0.09f;
            Rect uv = Inside(CartonTexture.Tape);

            var mesh = new MeshBuilder();
            mesh.Quad(new Vector3(0f, top, 0f), new Vector3(side, 0f, 0f), new Vector3(0f, 0f, width), uv);
            mesh.Quad(new Vector3(-side, top - drop, 0f), new Vector3(0f, 0f, -width), new Vector3(0f, drop, 0f), uv);
            mesh.Quad(new Vector3(side, top - drop, 0f), new Vector3(0f, 0f, width), new Vector3(0f, drop, 0f), uv);
            return mesh.Build();
        }

        /// <summary>Four sheets of light that lean outwards. The origin is at their lower end.</summary>
        private static Mesh BuildLight()
        {
            var mesh = new MeshBuilder();
            for (int i = 0; i < 4; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, i * 90f, 0f);
                mesh.Quad(turn * new Vector3(0f, 0.5f, -0.45f), turn * new Vector3(0.42f, 0f, 0f),
                    turn * new Vector3(0f, 0.5f, -0.12f), new Rect(0f, 0f, 1f, 1f));
            }

            return mesh.Build();
        }

        /// <summary>
        /// One half of the paper of a side: -1 is the left, 1 the right one. A piece is half as wide as
        /// the box, which its scale takes care of.
        /// </summary>
        private static Mesh BuildPaper(float half)
        {
            float[] tear = { 0.02f, -0.035f, 0.025f, -0.01f, 0.045f, -0.03f, 0.01f, -0.045f, 0.03f, -0.015f, 0.04f, -0.025f, 0.015f };
            int rows = tear.Length - 1;
            var mesh = new MeshBuilder();

            Vector3 Point(float x, float y) => new Vector3((x - half * 0.25f) / 0.5f, y, -0.5f);
            Vector2 Uv(Vector3 point) => new Vector2(point.x * 0.5f + half * 0.25f + 0.5f, point.y + 0.5f);

            // Flying paper is seen from both sides.
            void Add(Vector3 a, Vector3 b, Vector3 c)
            {
                mesh.Triangle(a, b, c, Uv(a), Uv(b), Uv(c));
                mesh.Triangle(a, c, b, Uv(a), Uv(c), Uv(b));
            }

            for (int i = 0; i < rows; i++)
            {
                float low = i / (float)rows - 0.5f;
                float high = (i + 1f) / rows - 0.5f;
                Vector3 innerHigh = Point(tear[i + 1], high);
                Vector3 outerLow = Point(half * 0.5f, low);
                Add(outerLow, Point(half * 0.5f, high), innerHigh);
                Add(outerLow, innerHigh, Point(tear[i], low));
            }

            return mesh.Build();
        }

        private sealed class MeshBuilder
        {
            private readonly List<Vector3> _vertices = new List<Vector3>();
            private readonly List<Vector3> _normals = new List<Vector3>();
            private readonly List<Vector2> _uvs = new List<Vector2>();
            private readonly List<int> _triangles = new List<int>();

            /// <summary>Right and up are half of the size, as somebody sees them who looks at the front.</summary>
            public void Quad(Vector3 center, Vector3 right, Vector3 up, Rect uv)
            {
                Vector3 a = center - right - up;
                Vector3 b = center - right + up;
                Vector3 c = center + right + up;
                Vector3 d = center + right - up;
                var uvC = new Vector2(uv.xMax, uv.yMax);
                Triangle(a, b, c, uv.min, new Vector2(uv.xMin, uv.yMax), uvC);
                Triangle(a, c, d, uv.min, uvC, new Vector2(uv.xMax, uv.yMin));
            }

            /// <summary>Clockwise, as seen from the front.</summary>
            public void Triangle(Vector3 a, Vector3 b, Vector3 c, Vector2 uvA, Vector2 uvB, Vector2 uvC)
            {
                Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
                Vertex(a, normal, uvA);
                Vertex(b, normal, uvB);
                Vertex(c, normal, uvC);
            }

            public Mesh Build()
            {
                var mesh = new Mesh();
                mesh.SetVertices(_vertices);
                mesh.SetNormals(_normals);
                mesh.SetUVs(0, _uvs);
                mesh.SetTriangles(_triangles, 0);
                mesh.RecalculateTangents();
                mesh.RecalculateBounds();
                return mesh;
            }

            private void Vertex(Vector3 position, Vector3 normal, Vector2 uv)
            {
                _triangles.Add(_vertices.Count);
                _vertices.Add(position);
                _normals.Add(normal);
                _uvs.Add(uv);
            }
        }
    }
}
