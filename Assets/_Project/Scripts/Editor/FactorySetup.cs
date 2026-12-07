using Noel.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Builds the player, the packing hall blockout and its lights as prefabs and places them in
    /// the Factory scene. Anything that already exists is kept; delete a prefab to rebuild it.
    /// After rebuilding the player, run Build Hands and Connect Scene again.
    /// </summary>
    public static class FactorySetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string InputPath = "Assets/_Project/Input/NoelInput.inputactions";
        private const string ConfigPath = "Assets/_Project/Data/PlayerConfig.asset";
        private const string PlayerPath = "Assets/_Project/Prefabs/Player.prefab";
        private const string BlockoutPath = "Assets/_Project/Prefabs/FactoryBlockout.prefab";
        private const string LightingPath = "Assets/_Project/Prefabs/FactoryLighting.prefab";

        // Inner size of the packing hall in metres; the door is on the +Z side.
        internal const float HallWidth = 20f;
        internal const float HallLength = 30f;
        internal const float HallHeight = 10f;
        private const float WallThickness = 0.5f;

        // The door leaves themselves belong to EndingSetup.
        internal const float DoorWidth = 6.06f;
        internal const float DoorHeight = 6f;

        private static readonly Vector3 PlayerStart = new Vector3(0f, 0f, -12.5f);

        [MenuItem("Noel/Setup/Build Factory Blockout")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Place(scene, GetOrCreatePrefab(BlockoutPath, CreateBlockout), Vector3.zero);
            Place(scene, GetOrCreatePrefab(LightingPath, CreateLighting), Vector3.zero);
            Place(scene, GetOrCreatePrefab(PlayerPath, CreatePlayer), PlayerStart);

            // The hall is closed, so there is no sky: a dim warm fill keeps the shadows readable.
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.30f, 0.24f, 0.19f);
            RenderSettings.reflectionIntensity = 0f;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static GameObject CreatePlayer()
        {
            var input = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);

            var player = new GameObject { tag = "Player" };
            var body = player.AddComponent<CharacterController>();
            body.height = 1.8f;
            body.radius = 0.35f;
            body.center = new Vector3(0f, 0.9f, 0f);
            body.stepOffset = 0.3f;

            var head = new GameObject("Head") { tag = "MainCamera" };
            head.transform.SetParent(player.transform, false);
            head.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            var camera = head.AddComponent<Camera>();
            camera.fieldOfView = 70f;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 100f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            head.AddComponent<AudioListener>();

            SetReferences(player.AddComponent<PlayerInputGate>(), ("_input", input));
            SetReferences(player.AddComponent<PlayerController>(),
                ("_config", GetOrCreateConfig()), ("_input", input), ("_head", head.transform));
            return player;
        }

        private static PlayerConfig GetOrCreateConfig()
        {
            var config = AssetDatabase.LoadAssetAtPath<PlayerConfig>(ConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<PlayerConfig>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }

            return config;
        }

        private static GameObject CreateBlockout()
        {
            Material floor = CreateGray("Blockout_Floor", 0.35f);
            Material wall = CreateGray("Blockout_Wall", 0.60f);

            var root = new GameObject();
            Transform parent = root.transform;
            const float t = WallThickness;
            const float sideX = (HallWidth + t) / 2f;
            const float endZ = (HallLength + t) / 2f;
            const float midY = HallHeight / 2f;

            AddBox(parent, "Floor", new Vector3(0f, -t / 2f, 0f),
                new Vector3(HallWidth + 2f * t, t, HallLength + 2f * t), floor);
            AddBox(parent, "Ceiling", new Vector3(0f, HallHeight + t / 2f, 0f),
                new Vector3(HallWidth + 2f * t, t, HallLength + 2f * t), wall);
            AddBox(parent, "Wall_Left", new Vector3(-sideX, midY, 0f),
                new Vector3(t, HallHeight, HallLength + 2f * t), wall);
            AddBox(parent, "Wall_Right", new Vector3(sideX, midY, 0f),
                new Vector3(t, HallHeight, HallLength + 2f * t), wall);
            AddBox(parent, "Wall_Back", new Vector3(0f, midY, -endZ),
                new Vector3(HallWidth, HallHeight, t), wall);
            AddDoorWall(parent, wall);
            return root;
        }

        /// <summary>The wall with the opening for the door, made of three boxes.</summary>
        internal static void AddDoorWall(Transform parent, Material wall)
        {
            const float t = WallThickness;
            const float z = (HallLength + t) / 2f;
            const float sideWidth = (HallWidth - DoorWidth) / 2f;
            const float sideX = (DoorWidth + sideWidth) / 2f;
            const float topHeight = HallHeight - DoorHeight;

            AddBox(parent, "DoorWall_Left", new Vector3(-sideX, HallHeight / 2f, z),
                new Vector3(sideWidth, HallHeight, t), wall);
            AddBox(parent, "DoorWall_Right", new Vector3(sideX, HallHeight / 2f, z),
                new Vector3(sideWidth, HallHeight, t), wall);
            AddBox(parent, "DoorWall_Top", new Vector3(0f, DoorHeight + topHeight / 2f, z),
                new Vector3(DoorWidth, topHeight, t), wall);
        }

        internal static GameObject AddBox(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.isStatic = true;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            return box;
        }

        internal static Material CreateGray(string name, float gray) =>
            GetOrCreateMaterial(name, "Universal Render Pipeline/Lit", m =>
            {
                m.SetColor("_BaseColor", new Color(gray, gray, gray));
                m.SetFloat("_Smoothness", 0.1f);
            });

        private static GameObject CreateLighting()
        {
            var root = new GameObject();
            for (int row = -1; row <= 1; row++)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    var lamp = new GameObject($"Lamp_{row + 2}_{(side < 0 ? "Left" : "Right")}");
                    lamp.transform.SetParent(root.transform, false);
                    lamp.transform.localPosition = new Vector3(side * 5f, 7f, row * 10f);

                    var light = lamp.AddComponent<Light>();
                    light.type = LightType.Point;
                    light.color = new Color(1f, 0.78f, 0.52f);
                    light.intensity = 35f;
                    light.range = 18f;
                    // Point light shadows cost six faces each; the middle pair is enough.
                    light.shadows = row == 0 ? LightShadows.Soft : LightShadows.None;
                }
            }

            return root;
        }
    }
}
