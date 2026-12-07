using System.IO;
using Noel.Presentation;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Turns the grey hall into a warm one: wallpaper, wood, trims and a decorated door. The boxes of the
    /// blockout and their colliders stay; they only get new materials and texture coordinates.
    /// </summary>
    internal static class HallSetup
    {
        private const string BlockoutPath = "Assets/_Project/Prefabs/FactoryBlockout.prefab";
        private const string LightingPath = "Assets/_Project/Prefabs/FactoryLighting.prefab";
        private const string DoorPath = "Assets/_Project/Prefabs/FactoryDoor.prefab";
        private const string MeshFolder = "Assets/_Project/Art/Hall";
        private const string PlanksPath = "Assets/_Project/Art/Planks.png";
        private const string TrimName = "Trim";

        private const float WallpaperMetres = 4f;
        private const float PlanksMetres = 2.4f;

        private const float W = FactorySetup.HallWidth;
        private const float L = FactorySetup.HallLength;
        private const float H = FactorySetup.HallHeight;

        public static void Dress()
        {
            if (!AssetDatabase.IsValidFolder(MeshFolder))
                AssetDatabase.CreateFolder("Assets/_Project/Art", "Hall");

            DressHall();
            DressDoor();
            BrightenLamps();
        }

        internal static Material Wood(string name, Color tint) =>
            GetOrCreateMaterial(name, "Universal Render Pipeline/Lit", m =>
            {
                m.SetTexture("_BaseMap", GetOrCreatePlanks());
                m.SetColor("_BaseColor", tint);
                m.SetFloat("_Smoothness", 0.25f);
            });

        private static void DressHall()
        {
            using var prefab = new PrefabUtility.EditPrefabContentsScope(BlockoutPath);
            Transform root = prefab.prefabContentsRoot.transform;
            if (root.Find(TrimName) != null)
                return;

            Material floor = Wood("Hall_Floor", new Color(0.78f, 0.56f, 0.38f));
            Material ceiling = Wood("Hall_Ceiling", new Color(0.50f, 0.34f, 0.24f));
            Material panel = Wood("Hall_Panel", new Color(0.22f, 0.40f, 0.28f));
            Material trim = GetOrCreateMaterial("Hall_Trim", "Universal Render Pipeline/Lit", m =>
            {
                m.SetColor("_BaseColor", new Color(0.86f, 0.70f, 0.42f));
                m.SetFloat("_Smoothness", 0.4f);
            });

            foreach (Transform box in root)
            {
                if (box.name == "Floor")
                    Cover(box, floor, PlanksMetres);
                else if (box.name == "Ceiling")
                    Cover(box, ceiling, PlanksMetres);
                else
                    Cover(box, ChristmasPack.Wallpaper(), WallpaperMetres);
            }

            Transform parts = new GameObject(TrimName).transform;
            parts.SetParent(root, false);
            AddAlongWalls(parts, "Panel", 0.75f, new Vector2(0.08f, 1.5f), panel, PlanksMetres);
            AddAlongWalls(parts, "Rail", 1.55f, new Vector2(0.14f, 0.1f), trim, 0f);
            AddAlongWalls(parts, "Skirting", 0.08f, new Vector2(0.14f, 0.16f), trim, 0f);

            for (int i = -2; i <= 2; i++)
                AddPart(parts, $"Beam_{i + 3}", new Vector3(0f, H - 0.2f, i * 6f), new Vector3(W, 0.4f, 0.4f), ceiling, PlanksMetres);

            // A frame around the door, standing a little out of the wall.
            const float frame = 0.35f;
            const float doorX = (FactorySetup.DoorWidth + frame) / 2f;
            AddPart(parts, "Frame_Left", new Vector3(-doorX, FactorySetup.DoorHeight / 2f, L / 2f - 0.08f),
                new Vector3(frame, FactorySetup.DoorHeight, 0.16f), trim, 0f);
            AddPart(parts, "Frame_Right", new Vector3(doorX, FactorySetup.DoorHeight / 2f, L / 2f - 0.08f),
                new Vector3(frame, FactorySetup.DoorHeight, 0.16f), trim, 0f);
            AddPart(parts, "Frame_Top", new Vector3(0f, FactorySetup.DoorHeight + frame / 2f, L / 2f - 0.08f),
                new Vector3(FactorySetup.DoorWidth + 2f * frame, frame, 0.16f), trim, 0f);
        }

        /// <summary>One strip along every wall; section is how far it stands out and how high it is.</summary>
        private static void AddAlongWalls(Transform parent, string name, float y, Vector2 section, Material material, float metres)
        {
            float x = (W - section.x) / 2f;
            float z = (L - section.x) / 2f;
            AddPart(parent, name + "_Left", new Vector3(-x, y, 0f), new Vector3(section.x, section.y, L), material, metres);
            AddPart(parent, name + "_Right", new Vector3(x, y, 0f), new Vector3(section.x, section.y, L), material, metres);
            AddPart(parent, name + "_Back", new Vector3(0f, y, -z), new Vector3(W, section.y, section.x), material, metres);

            const float doorSide = (W - FactorySetup.DoorWidth) / 2f;
            const float doorSideX = (FactorySetup.DoorWidth + doorSide) / 2f;
            AddPart(parent, name + "_DoorLeft", new Vector3(-doorSideX, y, z), new Vector3(doorSide, section.y, section.x), material, metres);
            AddPart(parent, name + "_DoorRight", new Vector3(doorSideX, y, z), new Vector3(doorSide, section.y, section.x), material, metres);
        }

        private static void AddPart(Transform parent, string name, Vector3 position, Vector3 size, Material material, float metres)
        {
            GameObject part = FactorySetup.AddBox(parent, name, position, size, material);
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            if (metres > 0f)
                Cover(part.transform, material, metres);
        }

        private static void DressDoor()
        {
            using var prefab = new PrefabUtility.EditPrefabContentsScope(DoorPath);
            Transform root = prefab.prefabContentsRoot.transform;
            Transform left = root.Find("Hinge_Left");
            if (left.Find("Wreath_Wall") != null)
                return;

            Material wood = Wood("Hall_Door", new Color(0.42f, 0.24f, 0.15f));
            foreach (Transform hinge in new[] { left, root.Find("Hinge_Right") })
            {
                Transform leaf = hinge.Find("Leaf");
                Cover(leaf, wood, PlanksMetres);
                Vector3 front = leaf.localPosition + new Vector3(0f, 0.6f, -0.13f);
                ChristmasPack.AddModel(hinge, "Wreath_Wall", front, 180f, 2.6f);
            }

            Transform outside = root.Find("Outside");
            ChristmasPack.AddModel(outside, "Snowman_A", new Vector3(-3.2f, 0f, 8f), 160f, 1.2f);
            ChristmasPack.AddModel(outside, "Snowman_B", new Vector3(3.4f, 0f, 9f), 205f, 1.2f);
        }

        // Red wallpaper swallows more light than the grey walls did.
        private static void BrightenLamps()
        {
            using var prefab = new PrefabUtility.EditPrefabContentsScope(LightingPath);
            if (!prefab.prefabContentsRoot.TryGetComponent(out HallWarmth warmth) ||
                prefab.prefabContentsRoot.transform.Find("Lamp_Shades") != null)
                return;

            var serialized = new SerializedObject(warmth);
            serialized.FindProperty("_coldIntensity").floatValue = 40f;
            serialized.FindProperty("_warmIntensity").floatValue = 56f;
            serialized.FindProperty("_coldAmbient").colorValue = new Color(0.32f, 0.31f, 0.34f);
            serialized.FindProperty("_warmAmbient").colorValue = new Color(0.48f, 0.36f, 0.26f);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            Material metal = GetOrCreateMaterial("Hall_LampShade", "Universal Render Pipeline/Lit", m =>
            {
                m.SetColor("_BaseColor", new Color(0.10f, 0.26f, 0.18f));
                m.SetFloat("_Smoothness", 0.5f);
            });
            Material bulb = GetOrCreateMaterial("Hall_LampBulb", "Universal Render Pipeline/Unlit",
                m => m.SetColor("_BaseColor", new Color(2.4f, 1.9f, 1.2f)));
            var cone = AssetDatabase.LoadAssetAtPath<Mesh>(EndingSetup.ConePath);

            Transform shades = new GameObject("Lamp_Shades").transform;
            shades.SetParent(prefab.prefabContentsRoot.transform, false);
            foreach (Light lamp in prefab.prefabContentsRoot.GetComponentsInChildren<Light>())
            {
                Vector3 position = lamp.transform.localPosition;
                AddShape(shades, "Cord", PrimitiveType.Cube, position + Vector3.up * ((H - position.y) / 2f + 0.2f),
                    new Vector3(0.04f, H - position.y - 0.4f, 0.04f), metal);
                AddShape(shades, "Bulb", PrimitiveType.Sphere, position, Vector3.one * 0.28f, bulb);
                GameObject shade = AddShape(shades, "Shade", PrimitiveType.Cube, position + Vector3.up * 0.08f,
                    new Vector3(4f, 1.6f, 4f), metal);
                shade.GetComponent<MeshFilter>().sharedMesh = cone;
            }
        }

        private static GameObject AddShape(Transform parent, string name, PrimitiveType type, Vector3 position, Vector3 scale,
            Material material)
        {
            GameObject shape = GameObject.CreatePrimitive(type);
            shape.name = name;
            Object.DestroyImmediate(shape.GetComponent<Collider>());
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = position;
            shape.transform.localScale = scale;
            var renderer = shape.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            // The light sits inside the bulb.
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return shape;
        }

        /// <summary>Gives a scaled cube a texture that keeps its size in metres.</summary>
        private static void Cover(Transform box, Material material, float metres)
        {
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            Vector3 size = box.localScale;
            string path = $"{MeshFolder}/{box.name}{(box.parent.name.StartsWith("Hinge") ? "_Door" : "")}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                mesh = Object.Instantiate(box.GetComponent<MeshFilter>().sharedMesh);
                Vector3[] vertices = mesh.vertices;
                Vector3[] normals = mesh.normals;
                var uv = new Vector2[vertices.Length];
                for (int i = 0; i < uv.Length; i++)
                {
                    Vector3 point = Vector3.Scale(vertices[i], size) / metres;
                    if (Mathf.Abs(normals[i].x) > 0.5f)
                        uv[i] = new Vector2(point.z, point.y);
                    else if (Mathf.Abs(normals[i].y) > 0.5f)
                        uv[i] = new Vector2(point.x, point.z);
                    else
                        uv[i] = new Vector2(point.x, point.y);
                }

                mesh.uv = uv;
                mesh.RecalculateTangents();
                AssetDatabase.CreateAsset(mesh, path);
            }

            box.GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        /// <summary>Eight upright planks in light grey; every material tints them.</summary>
        private static Texture2D GetOrCreatePlanks()
        {
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(PlanksPath);
            if (existing != null)
                return existing;

            const int size = 512;
            const int plankWidth = size / 8;
            var random = new System.Random(5);
            var shades = new float[16];
            var joints = new int[8];
            for (int i = 0; i < shades.Length; i++)
                shades[i] = 0.78f + (float)random.NextDouble() * 0.2f;
            for (int i = 0; i < joints.Length; i++)
                joints[i] = random.Next(size);

            var texture = new Texture2D(size, size, TextureFormat.RGB24, false);
            for (int x = 0; x < size; x++)
            {
                int plank = x / plankWidth;
                int edge = Mathf.Min(x % plankWidth, plankWidth - 1 - x % plankWidth);
                for (int y = 0; y < size; y++)
                {
                    // Every column has one joint, and the texture's own edge is the other one.
                    int joint = Mathf.Min(Mathf.Abs(y - joints[plank]), Mathf.Min(y, size - 1 - y));
                    float shade = shades[plank * 2 + (y < joints[plank] ? 0 : 1)];
                    shade *= 0.94f + 0.06f * Mathf.PerlinNoise(x * 0.35f, y * 0.012f);
                    if (edge < 2 || joint < 2)
                        shade *= 0.45f;
                    texture.SetPixel(x, y, new Color(shade, shade, shade));
                }
            }

            File.WriteAllBytes(PlanksPath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(PlanksPath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(PlanksPath);
            importer.anisoLevel = 8;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(PlanksPath);
        }
    }
}
