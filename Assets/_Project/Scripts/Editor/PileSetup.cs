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
    /// Builds the pile prefab and adds saving to the game systems. The boxes themselves are data;
    /// what lies in the pile belongs to FloorSetup. Existing assets are kept.
    /// </summary>
    public static class PileSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string ShadowMeshPath = "Assets/_Project/Art/PileShadowBox.asset";
        private const string PilePath = "Assets/_Project/Prefabs/GiftPile.prefab";
        private const string SystemsPath = "Assets/_Project/Prefabs/GameSystems.prefab";

        [MenuItem("Noel/Setup/Build Gift Pile")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            AddAutoSaveToSystems();
            Place(scene, GetOrCreatePrefab(PilePath, CreatePile), Vector3.zero);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static void AddAutoSaveToSystems()
        {
            using var systems = new PrefabUtility.EditPrefabContentsScope(SystemsPath);
            GameObject root = systems.prefabContentsRoot;
            if (!root.TryGetComponent(out AutoSave autoSave))
                autoSave = root.AddComponent<AutoSave>();
            SetReferences(root.GetComponent<GameBootstrap>(), ("_autoSave", autoSave));
        }

        private static GameObject CreatePile()
        {
            Mesh box = GetOrCreateMesh(ShadowMeshPath, () =>
            {
                var mesh = new Mesh();
                mesh.CombineMeshes(new[] { GiftSetup.Cube(new Vector3(0f, 0.5f, 0f), Vector3.one, 0f) }, true, true);
                mesh.RecalculateBounds();
                return mesh;
            });
            Material shadow = GetOrCreateMaterial("Pile_Shadow", "Universal Render Pipeline/Lit", m => m.enableInstancing = true);
            Material highlight = GetOrCreateMaterial("Pile_Highlight", "Universal Render Pipeline/Unlit", m =>
            {
                m.SetColor("_BaseColor", new Color(1f, 0.85f, 0.45f, 0.35f));
                ChristmasPack.MakeTransparent(m, UnityEngine.Rendering.BlendMode.One);
            });

            var root = new GameObject();
            Transform colliders = GiftSetup.AddGroup(root.transform, "Colliders", Vector3.zero);
            Transform boxes = GiftSetup.AddGroup(root.transform, "Boxes", Vector3.zero);
            AudioSource thud = AddSound(root.transform, "Thud", GameAudio.Load("Thud"), 0.35f);

            var pile = root.AddComponent<GiftPile>();
            SetReferences(pile, ("_colliderRoot", colliders.gameObject), ("_boxRoot", boxes));
            SetReferences(root.AddComponent<PileView>(),
                ("_pile", pile), ("_shadowMesh", box), ("_shadowMaterial", shadow), ("_highlightMaterial", highlight),
                ("_audio", thud));
            return root;
        }

        internal static AudioSource AddSound(Transform parent, string name, AudioClip clip, float volume)
        {
            var source = GiftSetup.AddGroup(parent, name, Vector3.zero).gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = clip;
            source.volume = volume;
            source.spatialBlend = 0.8f;
            source.minDistance = 3f;
            source.maxDistance = 25f;
            return source;
        }
    }
}
