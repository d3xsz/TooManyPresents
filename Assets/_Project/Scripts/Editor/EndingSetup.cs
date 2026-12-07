using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Noel.Editor.SetupUtility;
using static Noel.Editor.UiSetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Cuts the door opening into the hall, builds the moving door with the Christmas morning behind
    /// it and the ending. Anything that already exists is kept; delete an asset to rebuild it.
    /// </summary>
    public static class EndingSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string BlockoutPath = "Assets/_Project/Prefabs/FactoryBlockout.prefab";
        private const string DoorPath = "Assets/_Project/Prefabs/FactoryDoor.prefab";
        private const string EndingPath = "Assets/_Project/Prefabs/Ending.prefab";
        internal const string ConePath = "Assets/_Project/Art/ElfHat.asset";

        private static readonly (string Key, string Text)[] Texts =
        {
            ("ending.title", "Mutlu Noeller, Noel Baba!"),
            ("ending.thanks", "Buradaki her hediye bir teşekkürdü.\nBu da senin için: oynadığın için teşekkürler!"),
            ("ending.gifts", "Açılan hediye: {0}"),
            ("ending.time", "Süre: {0}"),
            ("ending.continue", "Hediye açmaya devam et"),
            ("ending.restart", "Yeniden başla")
        };

        [MenuItem("Noel/Setup/Build Ending")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            TextTable texts = GetOrCreateTexts(Texts);
            CutDoorOpening();
            Place(scene, GetOrCreatePrefab(DoorPath, CreateDoor), new Vector3(0f, 0f, FactorySetup.HallLength / 2f));
            Place(scene, GetOrCreatePrefab(EndingPath, () => CreateEnding(texts)), Vector3.zero);
            AddRestart();

            var ending = FindInScene<EndingSequence>(scene);
            SetReferences(ending,
                ("_player", FindInScene<PlayerController>(scene)), ("_gate", FindInScene<PlayerInputGate>(scene)),
                ("_golden", FindInScene<GoldenGiftController>(scene)), ("_playTime", FindInScene<PlayTime>(scene)),
                ("_door", FindInScene<FactoryDoor>(scene)));
            SetReferenceArray(ending, "_gameUi",
                FindInScene<JoyCounter>(scene).GetComponentInParent<Canvas>(true),
                FindInScene<UpgradeTreePanel>(scene).GetComponent<Canvas>(),
                FindInScene<GoldenHud>(scene).GetComponent<Canvas>());

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        /// <summary>The first blockout had a solid wall with two fixed leaves in front of it.</summary>
        private static void CutDoorOpening()
        {
            using var blockout = new PrefabUtility.EditPrefabContentsScope(BlockoutPath);
            Transform root = blockout.prefabContentsRoot.transform;
            Transform solidWall = root.Find("Wall_Door");
            if (solidWall == null)
                return;

            Material wall = solidWall.GetComponent<MeshRenderer>().sharedMaterial;
            Object.DestroyImmediate(solidWall.gameObject);
            Object.DestroyImmediate(root.Find("Door_Left").gameObject);
            Object.DestroyImmediate(root.Find("Door_Right").gameObject);
            FactorySetup.AddDoorWall(root, wall);
        }

        /// <summary>The pivot is in the middle of the threshold, on the inner side of the wall.</summary>
        private static GameObject CreateDoor()
        {
            var root = new GameObject();
            Material leaf = FactorySetup.CreateGray("Blockout_Door", 0.20f);
            Transform left = AddLeaf(root.transform, "Hinge_Left", -1f, leaf);
            Transform right = AddLeaf(root.transform, "Hinge_Right", 1f, leaf);

            // Keeps the player inside when the door stands open after the ending.
            var barrier = new GameObject("Barrier") { layer = LayerMask.NameToLayer("Ignore Raycast") };
            barrier.transform.SetParent(root.transform, false);
            var barrierCollider = barrier.AddComponent<BoxCollider>();
            barrierCollider.center = new Vector3(0f, FactorySetup.DoorHeight / 2f, 0.3f);
            barrierCollider.size = new Vector3(FactorySetup.DoorWidth, FactorySetup.DoorHeight, 0.3f);

            var audio = root.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.clip = GameAudio.Load("DoorOpens");

            GameObject outside = CreateOutside(root.transform);
            SetReferences(root.AddComponent<FactoryDoor>(),
                ("_leftHinge", left), ("_rightHinge", right), ("_outside", outside), ("_audio", audio));
            outside.SetActive(false);
            return root;
        }

        private static Transform AddLeaf(Transform parent, string name, float side, Material material)
        {
            Transform hinge = new GameObject(name).transform;
            hinge.SetParent(parent, false);
            hinge.localPosition = new Vector3(side * FactorySetup.DoorWidth / 2f, 0f, -0.1f);

            // The leaves nearly touch in the middle.
            const float width = FactorySetup.DoorWidth / 2f - 0.01f;
            GameObject leaf = FactorySetup.AddBox(hinge, "Leaf",
                new Vector3(-side * width / 2f, FactorySetup.DoorHeight / 2f, 0f),
                new Vector3(width, FactorySetup.DoorHeight, 0.2f), material);
            leaf.isStatic = false;
            return hinge;
        }

        /// <summary>Unlit shapes, so the morning is bright without needing a sun.</summary>
        private static GameObject CreateOutside(Transform parent)
        {
            Material snow = CreateUnlit("Morning_Snow", new Color(0.86f, 0.92f, 1f));
            Material hill = CreateUnlit("Morning_Hill", new Color(0.72f, 0.82f, 0.96f));
            Material sky = CreateUnlit("Morning_Sky", new Color(0.98f, 0.80f, 0.66f));
            Material sun = CreateUnlit("Morning_Sun", new Color(1.6f, 1.4f, 0.95f));
            Material tree = CreateUnlit("Morning_Tree", new Color(0.16f, 0.36f, 0.33f));

            var outside = new GameObject("Outside");
            outside.transform.SetParent(parent, false);

            // Starts behind the floor of the hall, which reaches to the outer side of the wall.
            AddShape(outside.transform, "Snow", PrimitiveType.Cube,
                new Vector3(0f, -0.27f, 30.5f), new Vector3(170f, 0.5f, 60f), snow);
            AddShape(outside.transform, "Sky", PrimitiveType.Quad,
                new Vector3(0f, 25f, 60f), new Vector3(180f, 80f, 1f), sky);
            AddShape(outside.transform, "Sun", PrimitiveType.Sphere,
                new Vector3(9f, 11f, 58f), new Vector3(8f, 8f, 1f), sun);
            AddShape(outside.transform, "Hill_Left", PrimitiveType.Sphere,
                new Vector3(-24f, -5f, 48f), new Vector3(60f, 22f, 14f), hill);
            AddShape(outside.transform, "Hill_Right", PrimitiveType.Sphere,
                new Vector3(30f, -6f, 50f), new Vector3(70f, 24f, 12f), hill);

            var cone = AssetDatabase.LoadAssetAtPath<Mesh>(ConePath);
            AddTree(outside.transform, cone, new Vector3(-6f, 0f, 14f), 1.1f, tree, snow);
            AddTree(outside.transform, cone, new Vector3(7f, 0f, 17f), 1.3f, tree, snow);
            AddTree(outside.transform, cone, new Vector3(-11f, 0f, 22f), 1.5f, tree, snow);
            AddTree(outside.transform, cone, new Vector3(13f, 0f, 26f), 1.2f, tree, snow);
            AddTree(outside.transform, cone, new Vector3(-4f, 0f, 30f), 1f, tree, snow);
            AddTree(outside.transform, cone, new Vector3(21f, 0f, 30f), 1.6f, tree, snow);
            AddTree(outside.transform, cone, new Vector3(-20f, 0f, 32f), 1.7f, tree, snow);

            // The morning light falling into the hall.
            var lamp = new GameObject("MorningLight");
            lamp.transform.SetParent(outside.transform, false);
            lamp.transform.localPosition = new Vector3(0f, 4f, 2f);
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.88f, 0.72f);
            light.intensity = 60f;
            light.range = 16f;

            CreateSnowfall(outside.transform);
            return outside;
        }

        private static void AddTree(Transform parent, Mesh cone, Vector3 position, float size, Material needles, Material snow)
        {
            Transform tree = new GameObject("Tree").transform;
            tree.SetParent(parent, false);
            tree.localPosition = position;
            tree.localScale = Vector3.one * size;

            AddCone(tree, cone, 0.1f, new Vector3(10f, 7f, 10f), needles);
            AddCone(tree, cone, 1.2f, new Vector3(7.5f, 6f, 7.5f), needles);
            AddCone(tree, cone, 2.2f, new Vector3(5f, 5f, 5f), needles);
            AddCone(tree, cone, 3.15f, new Vector3(2.3f, 2.3f, 2.3f), snow);
        }

        private static void AddCone(Transform parent, Mesh mesh, float height, Vector3 scale, Material material)
        {
            var cone = new GameObject("Cone");
            cone.transform.SetParent(parent, false);
            cone.transform.localPosition = Vector3.up * height;
            cone.transform.localScale = scale;
            cone.AddComponent<MeshFilter>().sharedMesh = mesh;
            cone.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static void CreateSnowfall(Transform parent)
        {
            Material flake = GetOrCreateMaterial("Morning_Flake", "Universal Render Pipeline/Particles/Unlit",
                m => m.SetColor("_BaseColor", Color.white));

            var snowfall = new GameObject("Snowfall");
            snowfall.transform.SetParent(parent, false);
            snowfall.transform.localPosition = new Vector3(0f, 9f, 14f);
            var system = snowfall.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = system.main;
            main.prewarm = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 500;
            main.startLifetime = 9f;
            main.startSpeed = 1.1f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.08f);

            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 50f;

            // A box shape blows along its own forward axis, which points down here.
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.rotation = new Vector3(90f, 0f, 0f);
            shape.scale = new Vector3(30f, 24f, 1f);

            system.GetComponent<ParticleSystemRenderer>().sharedMaterial = flake;
        }

        private static Material CreateUnlit(string name, Color color) =>
            GetOrCreateMaterial(name, "Universal Render Pipeline/Unlit", m => m.SetColor("_BaseColor", color));

        private static void AddShape(Transform parent, string name, PrimitiveType type, Vector3 position, Vector3 scale,
            Material material)
        {
            GameObject shape = GameObject.CreatePrimitive(type);
            shape.name = name;
            Object.DestroyImmediate(shape.GetComponent<Collider>());
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = position;
            shape.transform.localScale = scale;
            shape.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        // Two buttons side by side at the bottom of the end screen.
        private static readonly Vector2 ContinuePlace = new Vector2(-250f, 60f);
        private static readonly Vector2 RestartPlace = new Vector2(250f, 60f);

        private static Button AddButton(Transform panel, string name, out TMP_Text label)
        {
            var red = new Color(0.60f, 0.14f, 0.12f);
            var bottom = new Vector2(0.5f, 0f);
            RectTransform buttonRect = AddRect(panel, name, bottom, bottom, name == "Restart" ? RestartPlace : ContinuePlace, new Vector2(460f, 90f));
            Image background = AddImage(buttonRect, UiTheme.BoxSprite, Color.white);
            background.raycastTarget = true;
            var button = buttonRect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            SetSelectableColors(button, red, new Color(0.78f, 0.22f, 0.17f), new Color(0.42f, 0.10f, 0.08f));
            RectTransform labelRect = AddRect(buttonRect, "Label", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            label = AddText(labelRect, 36f, Cream, TextAlignmentOptions.Center);
            return button;
        }

        /// <summary>The button that starts a new game; added to an ending built before it existed.</summary>
        private static void AddRestart()
        {
            using var scope = new PrefabUtility.EditPrefabContentsScope(EndingPath);
            var ending = scope.prefabContentsRoot.GetComponent<EndingSequence>();
            Transform panel = scope.prefabContentsRoot.transform.Find("Panel");
            Transform old = panel.Find("Restart");
            if (old != null)
                Object.DestroyImmediate(old.gameObject);
            ((RectTransform)panel.Find("Continue")).anchoredPosition = ContinuePlace;
            Button restart = AddButton(panel, "Restart", out TMP_Text label);
            SetReferences(ending, ("_restart", restart), ("_restartLabel", label));
        }

        private static GameObject CreateEnding(TextTable texts)
        {
            var root = new GameObject("Ending", typeof(RectTransform));
            AddCanvas(root, 100);
            root.AddComponent<GraphicRaycaster>();

            RectTransform coverRect = AddRect(root.transform, "Cover", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image cover = AddImage(coverRect, null, Color.clear);

            RectTransform panel = AddRect(root.transform, "Panel", Center, Center, Vector2.zero, new Vector2(1200f, 640f));
            var ink = new Color(0.30f, 0.10f, 0.08f);
            var red = new Color(0.60f, 0.14f, 0.12f);
            TMP_Text title = AddLine(panel, "Title", 20f, 110f, 84f, red, TextAlignmentOptions.Center);
            TMP_Text thanks = AddLine(panel, "Thanks", 150f, 120f, 38f, ink, TextAlignmentOptions.Center);
            TMP_Text gifts = AddLine(panel, "Gifts", 310f, 60f, 44f, ink, TextAlignmentOptions.Center);
            TMP_Text time = AddLine(panel, "Time", 375f, 60f, 44f, ink, TextAlignmentOptions.Center);

            Button button = AddButton(panel, "Continue", out TMP_Text label);

            SetReferences(root.AddComponent<EndingSequence>(),
                ("_texts", texts), ("_cover", cover), ("_panel", panel.gameObject), ("_title", title), ("_thanks", thanks),
                ("_gifts", gifts), ("_time", time), ("_continue", button), ("_continueLabel", label));
            panel.gameObject.SetActive(false);
            return root;
        }
    }
}
