using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Access to the models of the Poly Christmas pack (polyperfect). Its own materials are made for the
    /// Built-in pipeline, so the models get URP materials of this project that use the textures of the pack.
    /// </summary>
    internal static class ChristmasPack
    {
        private const string Folder = "Assets/ThirdParty/polyperfect/Poly Christmas/";

        public static Material Universal() => GetOrCreateMaterial("Pack_Universal", "Universal Render Pipeline/Lit", m =>
        {
            m.SetTexture("_BaseMap", Atlas());
            // Without reflections in the hall, the metals of the pack would be black.
            m.SetFloat("_Smoothness", 0.3f);
            m.SetTexture("_EmissionMap", LoadTexture("Universal/Universal_A_Emit.png"));
            m.SetColor("_EmissionColor", Color.white);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        });

        /// <summary>For bulbs and candle flames; LightString changes the brightness.</summary>
        public static Material Glowing() => GetOrCreateMaterial("Pack_Glowing", "Universal Render Pipeline/Unlit", m =>
        {
            m.SetTexture("_BaseMap", Atlas());
            m.SetColor("_BaseColor", new Color(2f, 2f, 2f));
        });

        private static Material Glass() => GetOrCreateMaterial("Pack_Glass", "Universal Render Pipeline/Lit", m =>
        {
            m.SetColor("_BaseColor", new Color(0.85f, 0.93f, 1f, 0.25f));
            m.SetFloat("_Smoothness", 0.9f);
            MakeTransparent(m, BlendMode.OneMinusSrcAlpha);
        });

        public static Material Wallpaper() => GetOrCreateMaterial("Hall_Wallpaper", "Universal Render Pipeline/Lit", m =>
        {
            m.SetTexture("_BaseMap", LoadTexture("Buildings/Walls/Wall_Wallpaper_A_Christmas_Alb.png"));
            m.SetTexture("_BumpMap", LoadTexture("Buildings/Walls/Wall_Wallpaper_Christmas_Nrm.png"));
            m.EnableKeyword("_NORMALMAP");
            m.SetFloat("_Smoothness", 0.15f);
        });

        public static void MakeTransparent(Material material, BlendMode destination)
        {
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)destination);
            material.SetFloat("_ZWrite", 0f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
        }

        /// <summary>Adds the meshes of a prefab of the pack, without its colliders.</summary>
        public static Transform AddModel(Transform parent, string name, Vector3 position, float yaw, float scale)
        {
            string path = $"{Folder}Prefabs/Christmas/{name}.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
                throw new InvalidOperationException($"{path} is missing. Import the Poly Christmas pack first.");

            Transform model = new GameObject(name).transform;
            model.SetParent(parent, false);
            model.localPosition = position;
            model.localRotation = Quaternion.Euler(0f, yaw, 0f);
            model.localScale = Vector3.one * scale;

            foreach (MeshFilter source in prefab.GetComponentsInChildren<MeshFilter>())
            {
                var part = new GameObject(source.name);
                part.transform.SetParent(model, false);
                part.transform.localPosition = prefab.transform.InverseTransformPoint(source.transform.position);
                part.transform.localRotation = Quaternion.Inverse(prefab.transform.rotation) * source.transform.rotation;
                part.transform.localScale = source.transform.lossyScale;
                part.AddComponent<MeshFilter>().sharedMesh = source.sharedMesh;
                part.AddComponent<MeshRenderer>().sharedMaterials = Convert(source.GetComponent<MeshRenderer>().sharedMaterials);
            }

            return model;
        }

        /// <summary>The mesh of a gift box, which is one piece in two colours.</summary>
        public static Mesh LoadMesh(string gift)
        {
            string path = $"{Folder}Meshes/Christmas/SM_Gift_Christmas_{gift}.fbx";
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (model == null)
                throw new InvalidOperationException($"{path} is missing. Import the Poly Christmas pack first.");

            return model.GetComponentInChildren<MeshFilter>().sharedMesh;
        }

        /// <summary>A person of the pack with bones down to the fingers.</summary>
        public static GameObject LoadPerson(string name) =>
            AssetDatabase.LoadAssetAtPath<GameObject>($"{Folder}Meshes/People/Seasons People/SKM_{name}.fbx");

        public static Mesh MeshOf(Transform model) => model.GetComponentInChildren<MeshFilter>().sharedMesh;

        private static Material[] Convert(Material[] originals)
        {
            var materials = new Material[originals.Length];
            for (int i = 0; i < materials.Length; i++)
            {
                materials[i] = originals[i].name switch
                {
                    "M_Universal_A" => Universal(),
                    "M_Universal_Emit" => Glowing(),
                    "M_Universal_Glass" => Glass(),
                    _ => throw new InvalidOperationException($"No URP material for {originals[i].name}")
                };
            }

            return materials;
        }

        private static Texture2D Atlas() => LoadTexture("Universal/Universal_A_Alb.png");

        private static Texture2D LoadTexture(string path) =>
            AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "Textures/" + path);
    }
}
