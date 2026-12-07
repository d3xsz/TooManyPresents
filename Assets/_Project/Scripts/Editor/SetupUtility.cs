using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Noel.Editor
{
    /// <summary>Shared helpers for the Noel > Setup commands. Existing assets are never overwritten.</summary>
    internal static class SetupUtility
    {
        private const string MaterialFolder = "Assets/_Project/Materials/";

        public static GameObject GetOrCreatePrefab(string path, Func<GameObject> create)
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
                return existing;

            GameObject instance = create();
            instance.name = Path.GetFileNameWithoutExtension(path);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, path);
            UnityEngine.Object.DestroyImmediate(instance);
            return prefab;
        }

        /// <summary>Adds the prefab to the scene unless an instance of it is already there.</summary>
        public static void Place(Scene scene, GameObject prefab, Vector3 position)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (PrefabUtility.GetCorrespondingObjectFromSource(root) == prefab)
                    return;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            instance.transform.position = position;
        }

        public static T FindInScene<T>(Scene scene) where T : Component
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                var found = root.GetComponentInChildren<T>(true);
                if (found != null)
                    return found;
            }

            throw new InvalidOperationException($"The scene has no {typeof(T).Name}. Run the earlier setup commands first.");
        }

        public static Material GetOrCreateMaterial(string name, string shader, Action<Material> setUp)
        {
            string path = MaterialFolder + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find(shader));
                setUp(material);
                AssetDatabase.CreateAsset(material, path);
            }

            return material;
        }

        public static void SetReferences(Component target, params (string Name, UnityEngine.Object Value)[] fields)
        {
            var serialized = new SerializedObject(target);
            foreach ((string name, UnityEngine.Object value) in fields)
                serialized.FindProperty(name).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetReferenceArray(Component target, string name, params UnityEngine.Object[] values)
        {
            var serialized = new SerializedObject(target);
            SetArray(serialized.FindProperty(name), values);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetArray(SerializedProperty array, params UnityEngine.Object[] values)
        {
            array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        public static Mesh GetOrCreateMesh(string path, Func<Mesh> create)
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null)
                return mesh;

            mesh = create();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        /// <summary>Keeps the references to a mesh that is already there.</summary>
        public static Mesh OverwriteMesh(string path, Mesh mesh)
        {
            mesh.name = Path.GetFileNameWithoutExtension(path);
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }

            EditorUtility.CopySerialized(mesh, existing);
            UnityEngine.Object.DestroyImmediate(mesh);
            return existing;
        }

        public static void CreateFolder(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
        }
    }
}
