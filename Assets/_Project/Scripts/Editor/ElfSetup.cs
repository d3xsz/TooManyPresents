using System.Collections.Generic;
using Noel.Gameplay;
using Noel.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Builds the placeholder elf and places the whole team in the Factory scene; the elves stay away
    /// until they are hired in the shop. Anything that already exists is kept; delete an asset to rebuild it.
    /// </summary>
    public static class ElfSetup
    {
        private const int TeamSize = 6;
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string ConfigPath = "Assets/_Project/Data/ElfConfig.asset";
        private const string HatPath = "Assets/_Project/Art/ElfHat.asset";
        private const string ElfPath = "Assets/_Project/Prefabs/Elf.prefab";

        [MenuItem("Noel/Setup/Build Elf")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject prefab = GetOrCreatePrefab(ElfPath, CreateElf);
            int count = 0;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (PrefabUtility.GetCorrespondingObjectFromSource(root) == prefab)
                    count++;
            }

            for (; count < TeamSize; count++)
                PrefabUtility.InstantiatePrefab(prefab, scene).name = "Elf_" + (count + 1);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static GameObject CreateElf()
        {
            var config = AssetDatabase.LoadAssetAtPath<ElfConfig>(ConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<ElfConfig>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }

            Material coat = CreateMaterial("Elf_Coat", new Color(0.85f, 0.55f, 0.12f));
            Material hat = CreateMaterial("Elf_Hat", new Color(0.10f, 0.42f, 0.45f));
            Material skin = CreateMaterial("Elf_Skin", new Color(0.93f, 0.70f, 0.55f));
            Material dark = CreateMaterial("Elf_Dark", new Color(0.12f, 0.08f, 0.07f));

            // About 90 cm tall with the hat, facing +Z. No colliders: it never blocks the player or the view ray.
            var root = new GameObject();
            Transform visual = new GameObject("Visual").transform;
            visual.SetParent(root.transform, false);

            AddBody(visual, coat, hat, skin, dark);

            var audio = root.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.clip = GameAudio.Load("ElfArrives");

            var elf = root.AddComponent<ElfHelper>();
            SetReferences(elf, ("_config", config));
            SetReferences(root.AddComponent<ElfView>(), ("_elf", elf), ("_visual", visual), ("_audio", audio));
            visual.gameObject.SetActive(false);
            return root;
        }

        /// <summary>The sweeper elf: red coat, green hat and a paper sack on its back.</summary>
        internal static GameObject CreateSweeper(TrashConfig config)
        {
            Material coat = CreateMaterial("Sweeper_Coat", new Color(0.72f, 0.13f, 0.13f));
            Material hat = CreateMaterial("Sweeper_Hat", new Color(0.12f, 0.42f, 0.2f));
            Material skin = CreateMaterial("Elf_Skin", new Color(0.93f, 0.70f, 0.55f));
            Material dark = CreateMaterial("Elf_Dark", new Color(0.12f, 0.08f, 0.07f));
            Material sack = CreateMaterial("Sweeper_Sack", new Color(0.78f, 0.66f, 0.46f));

            var root = new GameObject("Sweeper");
            Transform visual = new GameObject("Visual").transform;
            visual.SetParent(root.transform, false);
            AddBody(visual, coat, hat, skin, dark);
            Transform back = new GameObject("Sack").transform;
            back.SetParent(visual, false);
            back.localPosition = new Vector3(0f, 0.32f, -0.17f);
            AddPart(back, "Bag", PrimitiveType.Sphere, Vector3.zero, new Vector3(0.26f, 0.3f, 0.22f), sack);
            AddPart(back, "Tie", PrimitiveType.Sphere, new Vector3(0f, 0.15f, 0f), new Vector3(0.08f, 0.06f, 0.08f), hat);

            var audio = root.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.clip = GameAudio.Load("ElfArrives");

            var sweeper = root.AddComponent<TrashElf>();
            SetReferences(sweeper, ("_config", config));
            SetReferences(root.AddComponent<ElfView>(), ("_sweeper", sweeper), ("_visual", visual), ("_audio", audio), ("_sack", back));
            visual.gameObject.SetActive(false);
            return root;
        }

        private static void AddBody(Transform visual, Material coat, Material hat, Material skin, Material dark)
        {
            AddPart(visual, "Boot_Left", PrimitiveType.Sphere, new Vector3(-0.09f, 0.05f, 0.04f), new Vector3(0.13f, 0.10f, 0.22f), dark);
            AddPart(visual, "Boot_Right", PrimitiveType.Sphere, new Vector3(0.09f, 0.05f, 0.04f), new Vector3(0.13f, 0.10f, 0.22f), dark);
            AddPart(visual, "Body", PrimitiveType.Capsule, new Vector3(0f, 0.26f, 0f), new Vector3(0.32f, 0.20f, 0.28f), coat);
            AddPart(visual, "Belt", PrimitiveType.Cylinder, new Vector3(0f, 0.22f, 0f), new Vector3(0.33f, 0.02f, 0.29f), dark);
            AddPart(visual, "Hand_Left", PrimitiveType.Sphere, new Vector3(-0.19f, 0.28f, 0.10f), Vector3.one * 0.09f, skin);
            AddPart(visual, "Hand_Right", PrimitiveType.Sphere, new Vector3(0.19f, 0.28f, 0.10f), Vector3.one * 0.09f, skin);
            AddPart(visual, "Head", PrimitiveType.Sphere, new Vector3(0f, 0.53f, 0f), Vector3.one * 0.27f, skin);
            AddPart(visual, "Nose", PrimitiveType.Sphere, new Vector3(0f, 0.52f, 0.14f), Vector3.one * 0.06f, skin);
            AddPart(visual, "Eye_Left", PrimitiveType.Sphere, new Vector3(-0.055f, 0.56f, 0.115f), Vector3.one * 0.035f, dark);
            AddPart(visual, "Eye_Right", PrimitiveType.Sphere, new Vector3(0.055f, 0.56f, 0.115f), Vector3.one * 0.035f, dark);

            var cone = new GameObject("Hat");
            cone.transform.SetParent(visual, false);
            cone.transform.localPosition = new Vector3(0f, 0.60f, -0.01f);
            cone.transform.localRotation = Quaternion.Euler(-12f, 0f, 0f);
            cone.AddComponent<MeshFilter>().sharedMesh = GetOrCreateHat();
            cone.AddComponent<MeshRenderer>().sharedMaterial = hat;
            AddPart(cone.transform, "Bobble", PrimitiveType.Sphere, new Vector3(0f, 0.32f, 0f), Vector3.one * 0.08f, coat);
        }

        private static Material CreateMaterial(string name, Color color) =>
            GetOrCreateMaterial(name, "Universal Render Pipeline/Lit", m =>
            {
                m.SetColor("_BaseColor", color);
                m.SetFloat("_Smoothness", 0.2f);
            });

        private static void AddPart(Transform parent, string name, PrimitiveType shape, Vector3 position, Vector3 scale,
            Material material)
        {
            GameObject part = GameObject.CreatePrimitive(shape);
            part.name = name;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        /// <summary>A cone, the one simple shape Unity does not have.</summary>
        private static Mesh GetOrCreateHat()
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(HatPath);
            if (mesh != null)
                return mesh;

            const int segments = 16;
            const float radius = 0.16f;
            const float height = 0.32f;
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i < segments; i++)
            {
                // Separate vertices per side keep the low-poly look.
                Vector3 a = RimPoint(i, segments, radius);
                Vector3 b = RimPoint(i + 1, segments, radius);
                int first = vertices.Count;
                vertices.AddRange(new[] { a, new Vector3(0f, height, 0f), b, a, b, Vector3.zero });
                triangles.AddRange(new[] { first, first + 1, first + 2, first + 3, first + 4, first + 5 });
            }

            mesh = new Mesh { name = "ElfHat" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, HatPath);
            return mesh;
        }

        /// <summary>In this direction around the hat the sides face outwards.</summary>
        private static Vector3 RimPoint(int index, int segments, float radius)
        {
            float angle = index * 2f * Mathf.PI / segments;
            return new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
        }
    }
}
