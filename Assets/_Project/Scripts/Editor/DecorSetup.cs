using System.Collections.Generic;
using Noel.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Dresses the hall and fills it with the models of the Poly Christmas pack: trees and light strings
    /// that mark the progress, a fireplace and toys, and the things of FloorDecorSetup. The prefab is built
    /// anew every time. Run Connect Scene afterwards.
    /// </summary>
    public static class DecorSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string PrefabPath = "Assets/_Project/Prefabs/HallDecor.prefab";
        private const string TreeLightsPath = "Assets/_Project/Art/TreeLights.asset";
        private const int StringCount = 10;
        private const float TreeScale = 2f;

        private const float HalfWidth = FactorySetup.HallWidth / 2f;
        private const float HalfLength = FactorySetup.HallLength / 2f;

        private static readonly Color[] BulbColors =
        {
            new Color(1f, 0.25f, 0.16f), new Color(1f, 0.72f, 0.25f), new Color(0.25f, 0.85f, 0.35f), new Color(0.35f, 0.6f, 1f)
        };

        [MenuItem("Noel/Setup/Build Decorations")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            HallSetup.Dress();
            GameObject decor = Create();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(decor, PrefabPath);
            Object.DestroyImmediate(decor);
            Place(scene, prefab, Vector3.zero);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static GameObject Create()
        {
            var root = new GameObject();

            // The number is the order in which they switch on: from the player's start to the door.
            Transform lights = AddGroup(root.transform, "Lights", Vector3.zero);
            AddTree(lights, -1f, -1f, 0);
            AddTree(lights, 1f, -1f, 2);
            AddTree(lights, -1f, 1f, 5);
            AddTree(lights, 1f, 1f, 9);
            AddLightString(lights, -1f, -9f, 1);
            AddLightString(lights, 1f, -9f, 3);
            AddLightString(lights, -1f, 0f, 4);
            AddLightString(lights, 1f, 0f, 6);
            AddLightString(lights, -1f, 9f, 7);
            AddLightString(lights, 1f, 9f, 8);

            AddFireplace(root.transform);
            AddToyTable(root.transform);
            AddFloorToys(root.transform);
            FloorDecorSetup.Add(root.transform);
            return root;
        }

        private static void AddTree(Transform parent, float sideX, float sideZ, int order)
        {
            var position = new Vector3(sideX * (HalfWidth - 1.7f), 0f, sideZ * (HalfLength - 1.8f));
            Transform tree = ChristmasPack.AddModel(parent, "Tree_Christmass", position, order * 70f, TreeScale);
            tree.name = $"Tree_{order}";
            var collider = tree.gameObject.AddComponent<CapsuleCollider>();
            collider.radius = 0.55f;
            collider.height = 2.4f;
            collider.center = new Vector3(0f, 1.2f, 0f);

            // The particle shader, because it multiplies with the colours in the mesh.
            Material material = GetOrCreateMaterial("Decor_Bulbs", "Universal Render Pipeline/Particles/Unlit", m => { });
            var bulbs = new GameObject("Bulbs");
            bulbs.transform.SetParent(tree, false);
            bulbs.AddComponent<MeshFilter>().sharedMesh = GetOrCreateTreeLights(ChristmasPack.MeshOf(tree));
            var renderer = bulbs.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;

            // In front of the tree, on the side of the hall's middle.
            var lamp = new GameObject("Glow");
            lamp.transform.SetParent(parent, false);
            lamp.transform.localPosition = position + new Vector3(-sideX * 1.9f, 2.6f, -sideZ * 1.9f);
            lamp.transform.SetParent(tree, true);
            AddSwitch(tree, renderer, 0, AddLight(lamp, 8f, 0f), order);
        }

        private static void AddLightString(Transform parent, float side, float z, int order)
        {
            // The model runs five metres along its own -X axis, which points to +Z after the turn.
            const float scale = 1.7f;
            var position = new Vector3(side * (HalfWidth - 0.12f), 5.6f, z - 2.5f * scale);
            Transform model = ChristmasPack.AddModel(parent, "Light_String_Color_Big_5m_Christmas", position, 90f, scale);
            model.name = $"LightString_{order}";
            var renderer = model.GetComponentInChildren<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            AddSwitch(model, renderer, System.Array.IndexOf(renderer.sharedMaterials, ChristmasPack.Glowing()), null, order);
        }

        private static void AddSwitch(Transform owner, Renderer bulbs, int bulbMaterial, Light glow, int order)
        {
            var lights = owner.gameObject.AddComponent<LightString>();
            SetReferences(lights, ("_bulbs", bulbs), ("_glow", glow));
            var serialized = new SerializedObject(lights);
            serialized.FindProperty("_bulbMaterial").intValue = bulbMaterial;
            serialized.FindProperty("_lightsUpAt").floatValue = order / (float)StringCount;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Light AddLight(GameObject owner, float range, float intensity)
        {
            var light = owner.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.72f, 0.4f);
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            return light;
        }

        /// <summary>In the middle of the left wall. The model is 0.97 m deep and opens to its +Z side.</summary>
        private static void AddFireplace(Transform parent)
        {
            const float scale = 1.4f;
            const float front = 0.485f * scale;
            Transform place = AddGroup(parent, "Fireplace", new Vector3(-HalfWidth + front, 0f, 0f));
            place.localRotation = Quaternion.Euler(0f, 90f, 0f);
            ChristmasPack.AddModel(place, "Fireplace_Brick_Large", Vector3.zero, 0f, scale);
            AddSolid(place, new Vector3(0f, 2.1f, 0.05f), new Vector3(2.5f, 4.2f, 1.45f));

            Material wood = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Hall_Door.mat");
            AddBlock(place, "Mantel", new Vector3(0f, 2.3f, front + 0.12f), new Vector3(2.7f, 0.14f, 0.4f), 0f, wood);
            ChristmasPack.AddModel(place, "Christmas_Stockings", new Vector3(0f, 2.22f, front + 0.2f), 0f, 1.15f);
            ChristmasPack.AddModel(place, "Candle_Holder_Arch", new Vector3(0f, 2.37f, front + 0.16f), 0f, 1.3f);
            ChristmasPack.AddModel(place, "Nutcracker", new Vector3(0.95f, 2.37f, front + 0.16f), -10f, 1.2f);
            ChristmasPack.AddModel(place, "Snow_Globe", new Vector3(-0.95f, 2.37f, front + 0.16f), 0f, 1.4f);

            AddBlock(place, "Log_A", new Vector3(0f, 0.1f, 0.3f), new Vector3(0.9f, 0.16f, 0.16f), 12f, wood);
            AddBlock(place, "Log_B", new Vector3(0f, 0.1f, 0.48f), new Vector3(0.9f, 0.16f, 0.16f), -9f, wood);
            AddBlock(place, "Log_C", new Vector3(0f, 0.25f, 0.38f), new Vector3(0.8f, 0.15f, 0.15f), 28f, wood);
            // The fire itself is the stove of the trash (TrashSetup), which grows with the paper burnt in it.
        }

        /// <summary>At the right wall, opposite the fireplace. Everything on it looks into the hall.</summary>
        private static void AddToyTable(Transform parent)
        {
            const float scale = 1.2f;
            const float top = 0.875f * scale;
            Transform table = AddGroup(parent, "ToyTable", new Vector3(HalfWidth - 0.8f, 0f, 0f));
            table.localRotation = Quaternion.Euler(0f, -90f, 0f);
            ChristmasPack.AddModel(table, "Table_Dinner_Christmas", Vector3.zero, 0f, scale);
            AddSolid(table, new Vector3(0f, top / 2f, 0f), new Vector3(3.6f, top, 1.2f));

            ChristmasPack.AddModel(table, "Nutcracker", new Vector3(-1.4f, top, -0.1f), 15f, 1.5f);
            ChristmasPack.AddModel(table, "Toy_Teddy_Bear_A", new Vector3(-0.85f, top, 0f), 10f, 1.4f);
            ChristmasPack.AddModel(table, "Toy_Train", new Vector3(0.45f, top, 0.25f), 0f, 1.5f);
            ChristmasPack.AddModel(table, "Ginger_House", new Vector3(0.3f, top, -0.25f), 0f, 1.6f);
            ChristmasPack.AddModel(table, "Toy_Teddy_Bear_B", new Vector3(0.95f, top, -0.1f), -12f, 1.4f);
            ChristmasPack.AddModel(table, "Santa_Milk_And_Cookies", new Vector3(1.45f, top, 0.1f), 0f, 1.2f);
        }

        private static void AddFloorToys(Transform parent)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                var position = new Vector3(side * 4.3f, 0f, HalfLength - 0.65f);
                Transform guard = ChristmasPack.AddModel(parent, "Nutcracker", position, 180f, 5f);
                guard.name = side < 0f ? "DoorGuard_Left" : "DoorGuard_Right";
                AddSolid(parent, position + Vector3.up * 1.25f, new Vector3(0.75f, 2.5f, 0.6f));
            }

            ChristmasPack.AddModel(parent, "Toy_Teddy_Bear_B", new Vector3(-HalfWidth + 0.8f, 0f, 2.4f), 110f, 2.6f);
            ChristmasPack.AddModel(parent, "Wreath_Wall", new Vector3(0f, 4.2f, -HalfLength + 0.08f), 0f, 4f);
        }

        private static Transform AddGroup(Transform parent, string name, Vector3 position)
        {
            Transform group = new GameObject(name).transform;
            group.SetParent(parent, false);
            group.localPosition = position;
            return group;
        }

        private static void AddBlock(Transform parent, string name, Vector3 position, Vector3 size, float yaw, Material material)
        {
            GameObject block = FactorySetup.AddBox(parent, name, position, size, material);
            block.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Object.DestroyImmediate(block.GetComponent<Collider>());
        }

        private static void AddSolid(Transform parent, Vector3 center, Vector3 size) =>
            AddGroup(parent, "Collider", center).gameObject.AddComponent<BoxCollider>().size = size;

        /// <summary>A spiral of bulbs that sit on the outermost needles of the tree.</summary>
        private static Mesh GetOrCreateTreeLights(Mesh tree)
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(TreeLightsPath);
            if (mesh != null)
                return mesh;

            const int bulbCount = 70;
            const float bottom = 0.45f;
            const float top = 2.35f;
            const float turns = 7f;
            var data = new MeshData();
            Vector3[] needles = tree.vertices;
            for (int i = 0; i < bulbCount; i++)
            {
                // Wide branches need more bulbs than the top, so the height grows faster and faster.
                float share = 1f - Mathf.Sqrt(1f - i / (float)bulbCount);
                float angle = Mathf.Sqrt(share) * turns * 2f * Mathf.PI;
                var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float height = Mathf.Lerp(bottom, top, share);
                Vector3 best = direction * 0.1f + Vector3.up * height;
                float bestReach = 0f;
                foreach (Vector3 needle in needles)
                {
                    float reach = needle.x * direction.x + needle.z * direction.z;
                    float aside = Mathf.Abs(needle.x * direction.z - needle.z * direction.x);
                    if (reach <= bestReach || aside > 0.06f || Mathf.Abs(needle.y - height) > 0.08f)
                        continue;

                    bestReach = reach;
                    best = needle;
                }

                data.AddGem(best + direction * 0.015f, 0.032f, BulbColors[i % BulbColors.Length]);
            }

            mesh = data.ToMesh();
            AssetDatabase.CreateAsset(mesh, TreeLightsPath);
            return mesh;
        }

        private sealed class MeshData
        {
            private readonly List<Vector3> _vertices = new List<Vector3>();
            private readonly List<Color> _colors = new List<Color>();
            private readonly List<int> _triangles = new List<int>();

            /// <summary>An octahedron.</summary>
            public void AddGem(Vector3 center, float radius, Color color)
            {
                int first = _vertices.Count;
                Vector3[] corners = { Vector3.up, Vector3.right, Vector3.forward, Vector3.left, Vector3.back, Vector3.down };
                foreach (Vector3 corner in corners)
                    AddVertex(center + corner * radius, color);

                for (int side = 0; side < 4; side++)
                {
                    int a = first + 1 + side;
                    int b = first + 1 + (side + 1) % 4;
                    AddTriangle(first, b, a);
                    AddTriangle(first + 5, a, b);
                }
            }

            public Mesh ToMesh()
            {
                var mesh = new Mesh();
                mesh.SetVertices(_vertices);
                mesh.SetColors(_colors);
                mesh.SetTriangles(_triangles, 0);
                mesh.SetUVs(0, new Vector2[_vertices.Count]);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                return mesh;
            }

            private void AddVertex(Vector3 position, Color color)
            {
                _vertices.Add(position);
                _colors.Add(color);
            }

            private void AddTriangle(int a, int b, int c)
            {
                _triangles.Add(a);
                _triangles.Add(b);
                _triangles.Add(c);
            }
        }
    }
}
