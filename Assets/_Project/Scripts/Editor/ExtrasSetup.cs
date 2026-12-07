using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Noel.Editor.ExtrasData;
using static Noel.Editor.FloorDecorSetup;
using static Noel.Editor.GiftSetup;
using static Noel.Editor.HandsSetup;
using static Noel.Editor.SetupUtility;
using static Noel.Editor.UiSetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Builds the key chest, the board with the wishes, the toy shelf and the floor events. The prefabs are
    /// built anew and the data is written from ExtrasData every time. The giant gift is in GiantGiftSetup.
    /// Run Connect Scene afterwards.
    /// </summary>
    public static class ExtrasSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string PrefabFolder = "Assets/_Project/Prefabs/";
        private const string DataFolder = "Assets/_Project/Data/";
        private const string HudPath = PrefabFolder + "Hud.prefab";
        internal const string MeshFolder = "Assets/_Project/Art/Extras";

        // Beside the slot machine, beside the grinder and at the back wall.
        private static readonly Vector3 BoardPlace = new Vector3(-9.86f, 0f, -10f);
        private static readonly Vector3 ShelfPlace = new Vector3(3.9f, 0f, -14.75f);

        internal static Material Gold => AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Golden_Wrap.mat");
        internal static Material Scraps => AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/GiftParticle.mat");
        internal static Material Spark => AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Golden_Spark.mat");
        private static Material Paper => Paint("Extras_Paper", Color.white, 0.1f);

        [MenuItem("Noel/Setup/Build Extras")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            CreateFolder(MeshFolder);
            ExtrasData.Write();
            TextTable texts = GetOrCreateTexts(Texts);
            OverwriteTexts(Texts);
            foreach (Happening happening in Events)
                WriteEvent(happening, CreateTarget(happening));

            RemoveChest(scene);
            Put(scene, "RequestBoard", CreateBoard(texts), BoardPlace, Vector3.right);
            Put(scene, "ToyShelf", CreateShelf(texts), ShelfPlace, Vector3.forward);
            Put(scene, "FloorEvents", CreateEvents(), Vector3.zero, Vector3.forward);
            GiantGiftSetup.AddToHatch();
            TrashSetup.Build(scene, texts);
            ConveyorSetup.Build(scene);
            AddSystems();
            AddHud(texts);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        // The key chest of an older build: its instance, prefab, config and cards go.
        private static void RemoveChest(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.name == "KeyChest")
                    Object.DestroyImmediate(root);
            }

            foreach (string path in new[] { PrefabFolder + "KeyChest.prefab", DataFolder + "ChestConfig.asset" })
                AssetDatabase.DeleteAsset(path);
            ExtrasData.DeleteCards();
        }

        private static void Put(Scene scene, string name, GameObject root, Vector3 place, Vector3 facing)
        {
            foreach (AudioSource source in root.GetComponentsInChildren<AudioSource>(true))
                source.outputAudioMixerGroup = MixerSetup.FindGroup(MixerSetup.GetOrCreate(), "Sfx");
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabFolder}{name}.prefab");
            Object.DestroyImmediate(root);
            Place(scene, prefab, place);
            foreach (GameObject instance in scene.GetRootGameObjects())
            {
                if (PrefabUtility.GetCorrespondingObjectFromSource(instance) == prefab)
                    instance.transform.SetPositionAndRotation(place, Quaternion.LookRotation(facing));
            }
        }

        // Hangs on a wall and faces +Z.
        private static GameObject CreateBoard(TextTable texts)
        {
            const float Y = 1.75f;
            var root = new GameObject();
            var board = root.AddComponent<RequestBoard>();
            SetReferences(board, ("_config", ExtrasData.Load<RequestConfig>(DataFolder + "RequestConfig.asset")));

            var b = new ModelBuilder();
            b.Box(Wood, new Vector3(0f, Y, 0f), new Vector3(2.9f, 1.7f, 0.08f), 0.035f)
                .Box(LightWood, new Vector3(0f, Y - 0.1f, 0.02f), new Vector3(2.7f, 1.3f, 0.08f), 0.02f)
                .Box(Green, new Vector3(0f, Y + 0.7f, 0.05f), new Vector3(1.7f, 0.3f, 0.06f), 0.026f);
            MachineParts.AddSnowEdge(b, Snow, new Vector3(0f, Y + 0.86f, 0.02f), 1.46f);
            foreach (float x in new[] { -1.43f, 1.43f })
                MachineParts.AddCandyPost(b, Red, Snow, Brass, new Vector3(x, Y - 0.9f, 0.04f), 0.045f, 1.8f);
            AddMesh(root.transform, "Board", b, Vector3.zero);
            TMP_Text title = AddLabel(root.transform, "Title", new Vector3(0f, Y + 0.7f, 0.09f), new Vector2(1.6f, 0.26f), 1.9f, UiSetupUtility.Gold);

            var paper = new ModelBuilder().Box(Paper, new Vector3(0f, -0.5f, 0f), new Vector3(0.8f, 1.06f, 0.015f), 0.006f, null, 1);
            var pin = new ModelBuilder().Turned(Red, Vector3.zero, Quaternion.Euler(90f, 0f, 0f), 16, new Vector2(0f, 0f), new Vector2(0.02f, 0f),
                new Vector2(0.018f, 0.02f), new Vector2(0.04f, 0.03f), new Vector2(0.035f, 0.05f), new Vector2(0f, 0.055f));
            var ink = new Color(0.25f, 0.1f, 0.06f);
            int count = RequestBoard.Size;
            Object[] notes = new Object[count], papers = new Object[count], wishes = new Object[count], progress = new Object[count], rewards = new Object[count];
            for (int i = 0; i < count; i++)
            {
                Transform note = AddGroup(root.transform, "Note_" + i, new Vector3((1 - i) * 0.88f, Y + 0.45f, 0.09f));
                var collider = note.gameObject.AddComponent<BoxCollider>();
                collider.center = new Vector3(0f, -0.5f, 0f);
                collider.size = new Vector3(0.84f, 1.1f, 0.08f);
                var serialized = new SerializedObject(note.gameObject.AddComponent<RequestNote>());
                serialized.FindProperty("_board").objectReferenceValue = board;
                serialized.FindProperty("_place").intValue = i;
                serialized.ApplyModifiedPropertiesWithoutUndo();

                papers[i] = AddMesh(note, "Board_Paper", paper, Vector3.zero);
                AddMesh(note, "Board_Pin", pin, Vector3.forward * 0.005f);
                wishes[i] = AddLabel(note, "Wish", new Vector3(0f, -0.27f, 0.012f), new Vector2(0.72f, 0.34f), 1.15f, ink, true);
                progress[i] = AddLabel(note, "Progress", new Vector3(0f, -0.6f, 0.012f), new Vector2(0.72f, 0.24f), 1.5f, new Color(0.62f, 0.08f, 0.09f), true);
                rewards[i] = AddLabel(note, "Reward", new Vector3(0f, -0.88f, 0.012f), new Vector2(0.72f, 0.18f), 1.15f, new Color(0.07f, 0.36f, 0.16f));
                notes[i] = note;
            }

            ParticleSystem confetti = AddBurst(root.transform, "Confetti", 2.6f, 1.4f);
            AudioSource audio = PileSetup.AddSound(root.transform, "Audio", null, 0.8f);
            var view = root.AddComponent<RequestBoardView>();
            SetReferences(view, ("_board", board), ("_texts", texts), ("_title", title), ("_confetti", confetti), ("_audio", audio),
                ("_newClip", GameAudio.Load("Ribbon")), ("_payClip", GameAudio.Load("WinMedium")));
            SetReferenceArray(view, "_notes", notes);
            SetReferenceArray(view, "_papers", papers);
            SetReferenceArray(view, "_wishes", wishes);
            SetReferenceArray(view, "_progress", progress);
            SetReferenceArray(view, "_rewards", rewards);
            return root;
        }

        // Stands with its back to the wall and faces +Z; five toys in a row.
        private static GameObject CreateShelf(TextTable texts)
        {
            const int Columns = 5;
            const float Step = 0.5f;
            const float RowHeight = 0.47f;
            const float Depth = 0.42f;
            const float Foot = 0.3f;
            const float ToySize = 0.33f;
            var config = ExtrasData.Load<ShelfConfig>(DataFolder + "ShelfConfig.asset");
            int rows = Mathf.CeilToInt(config.Toys.Count / (float)Columns);
            float width = Columns * Step + 0.1f;
            float height = Foot + rows * RowHeight;

            var root = new GameObject();
            var collider = root.AddComponent<BoxCollider>();
            // Only the back: the places in front take the looks of the player.
            collider.center = new Vector3(0f, height / 2f, Depth * 0.15f);
            collider.size = new Vector3(width + 0.1f, height, Depth * 0.3f);
            var shelf = root.AddComponent<ToyShelf>();
            SetReferences(shelf, ("_config", config));

            var b = new ModelBuilder();
            b.Box(Green, new Vector3(0f, height / 2f, 0.02f), new Vector3(width, height, 0.04f), 0.015f)
                .Box(Wood, new Vector3(0f, Foot / 2f, Depth / 2f), new Vector3(width + 0.1f, Foot, Depth), 0.03f)
                .Box(Red, new Vector3(0f, height + 0.3f, Depth / 2f), new Vector3(width + 0.14f, 0.6f, Depth + 0.04f), 0.05f)
                .Box(Brass, new Vector3(0f, height + 0.3f, Depth + 0.01f), new Vector3(width - 0.06f, 0.5f, 0.04f), 0.015f)
                .Box(Dark, new Vector3(0f, height + 0.3f, Depth + 0.02f), new Vector3(width - 0.12f, 0.44f, 0.04f), 0.015f);
            MachineParts.AddSnowEdge(b, Snow, new Vector3(0f, height + 0.6f, Depth), width / 2f + 0.07f);
            for (int row = 1; row <= rows; row++)
                b.Box(LightWood, new Vector3(0f, Foot + row * RowHeight - 0.015f, Depth / 2f), new Vector3(width, 0.03f, Depth), 0.012f);
            foreach (float side in new[] { -1f, 1f })
            {
                b.Box(Wood, new Vector3(side * width / 2f, height / 2f, Depth / 2f), new Vector3(0.07f, height, Depth), 0.025f);
                MachineParts.AddCandyPost(b, Red, Snow, Brass, new Vector3(side * (width / 2f + 0.02f), 0f, Depth + 0.02f), 0.035f, height);
            }

            AddMesh(root.transform, "Shelf", b, Vector3.zero);
            TMP_Text title = AddLabel(root.transform, "Title", new Vector3(0f, height + 0.39f, Depth + 0.045f), new Vector2(width - 0.2f, 0.26f), 2.1f, UiSetupUtility.Gold);
            TMP_Text count = AddLabel(root.transform, "Count", new Vector3(0f, height + 0.18f, Depth + 0.045f), new Vector2(width - 0.2f, 0.16f), 1.2f, Cream);

            var places = new Object[config.Toys.Count];
            for (int i = 0; i < places.Length; i++)
            {
                ToyType toy = config.Toys[i];
                float bottom = height - (i / Columns + 1) * RowHeight;
                var middle = new Vector3(((Columns - 1) / 2f - i % Columns) * Step, bottom - toy.Mesh.bounds.min.y * ToySize + 0.005f, Depth * 0.55f);
                Transform place = AddGroup(root.transform, "Toy_" + i, middle);
                place.localScale = Vector3.one * ToySize;
                place.gameObject.AddComponent<MeshFilter>().sharedMesh = toy.Mesh;
                var renderer = place.gameObject.AddComponent<MeshRenderer>();
                renderer.sharedMaterials = toy.Materials;
                places[i] = renderer;

                var slot = place.gameObject.AddComponent<BoxCollider>();
                slot.center = new Vector3(0f, (bottom + RowHeight * 0.45f - middle.y) / ToySize, 0f);
                slot.size = new Vector3(Step * 0.96f, RowHeight * 0.9f, Depth * 0.6f) / ToySize;
                var choice = new SerializedObject(place.gameObject.AddComponent<ShelfPlace>());
                choice.FindProperty("_shelf").objectReferenceValue = shelf;
                choice.FindProperty("_index").intValue = i;
                choice.ApplyModifiedPropertiesWithoutUndo();
            }

            // A brass plate with the name of its set below every row.
            var labels = new Object[rows];
            var plates = new ModelBuilder();
            for (int row = 0; row < rows; row++)
            {
                float bottom = height - (row + 1) * RowHeight;
                plates.Box(Brass, new Vector3(0f, bottom - 0.05f, Depth + 0.012f), new Vector3(1.3f, 0.075f, 0.02f), 0.01f, null, 1);
                labels[row] = AddLabel(root.transform, "Set_" + row, new Vector3(0f, bottom - 0.05f, Depth + 0.024f), new Vector2(1.24f, 0.07f), 0.55f, Dark.color);
            }

            AddMesh(root.transform, "Shelf_Plates", plates, Vector3.zero);

            ParticleSystem sparkle = CreateParticles(root.transform, "Sparkle", Spark, new Vector3(0.03f, 0.03f, 1f), 1.2f, 0.9f);
            AudioSource audio = PileSetup.AddSound(root.transform, "Audio", null, 0.7f);
            audio.transform.localPosition = Vector3.up * 1.6f;
            audio.spatialBlend = 0.5f;
            var view = root.AddComponent<ToyShelfView>();
            SetReferences(view, ("_shelf", shelf), ("_texts", texts), ("_title", title), ("_count", count), ("_gold", Gold),
                ("_unknown", Paint("Extras_Unknown", new Color(0.035f, 0.075f, 0.055f), 0f)), ("_sparkle", sparkle), ("_audio", audio),
                ("_foundClip", GameAudio.Load("Sparkle")), ("_goldenClip", GameAudio.Load("GoldenRibbon")), ("_setClip", GameAudio.Load("WinBig")),
                ("_confetti", AddBurst(root.transform, "Confetti", 4f, 2f)),
                ("_waiting", GetOrCreateMaterial("Extras_Waiting", "Universal Render Pipeline/Unlit", m => m.SetColor("_BaseColor", new Color(1.7f, 1.35f, 0.7f)))));
            SetReferenceArray(view, "_places", places);
            SetReferenceArray(view, "_setLabels", labels);
            SetReferences(view, ("_landClip", GameAudio.Load("Pop")));
            AddBook(root.transform, shelf, new Vector3(-(width / 2f + 0.55f), 0f, Depth * 0.6f));
            var colors = new SerializedObject(view);
            colors.FindProperty("_setColor").colorValue = new Color(0.16f, 0.1f, 0.05f);
            colors.FindProperty("_setDoneColor").colorValue = new Color(0.62f, 0.08f, 0.09f);
            colors.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        private static EventTarget CreateTarget(Happening happening)
        {
            if (happening.Count == 0)
                return null;

            var root = new GameObject();
            Transform model = AddGroup(root.transform, "Model", Vector3.zero);
            var collider = root.AddComponent<BoxCollider>();
            float spin = 0f;
            float lean = 14f;
            float hop = 0f;
            var b = new ModelBuilder();
            switch (happening.Id)
            {
                case "wind":
                    AddGift(b, Red, Vector3.zero, 0.42f);
                    AddMesh(model, "Target_Gift", b, Vector3.zero);
                    collider.size = Vector3.one * 0.8f;
                    lean = 25f;
                    break;
                case "march":
                    Transform soldier = AddGroup(model, "Soldier", Vector3.up * 0.4f);
                    ToyType toy = LoadToy("Nutcracker");
                    soldier.localScale = Vector3.one * 0.8f;
                    soldier.gameObject.AddComponent<MeshFilter>().sharedMesh = toy.Mesh;
                    soldier.gameObject.AddComponent<MeshRenderer>().sharedMaterials = toy.Materials;
                    collider.center = Vector3.up * 0.5f;
                    collider.size = new Vector3(0.8f, 1f, 0.8f);
                    hop = 0.12f;
                    lean = 12f;
                    break;
                case "frost":
                    AddGift(b, Green, Vector3.up * 0.42f, 0.4f);
                    AddMesh(model, "Target_Frozen", b, Vector3.zero);
                    var ice = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Decor_Ice.mat");
                    b = new ModelBuilder().Box(ice, Vector3.up * 0.42f, new Vector3(0.86f, 0.84f, 0.86f), 0.09f, null, 1)
                        .Box(ice, new Vector3(0.34f, 0.22f, 0.3f), new Vector3(0.4f, 0.46f, 0.36f), 0.08f, Quaternion.Euler(8f, 30f, 12f), 1)
                        .Box(ice, new Vector3(-0.36f, 0.18f, 0.22f), new Vector3(0.36f, 0.38f, 0.4f), 0.08f, Quaternion.Euler(-6f, 20f, -14f), 1);
                    AddMesh(model, "Target_Ice", b, Vector3.zero);
                    collider.center = Vector3.up * 0.42f;
                    collider.size = new Vector3(1f, 0.9f, 1f);
                    break;
                case "stars":
                    Material star = GetOrCreateMaterial("Extras_Star", "Universal Render Pipeline/Unlit", m => m.SetColor("_BaseColor", new Color(2.4f, 1.7f, 0.5f)));
                    MachineParts.AddStar(b, star, Vector3.zero, Quaternion.identity, 0.34f);
                    AddMesh(model, "Target_Star", b, Vector3.zero);
                    collider.size = new Vector3(0.8f, 0.8f, 0.8f);
                    spin = 120f;
                    lean = 0f;
                    break;
            }

            AddTrail(root.transform, happening.Id == "frost" ? 4f : 14f);
            var target = root.AddComponent<EventTarget>();
            SetReferences(target, ("_collider", collider));
            var view = root.AddComponent<EventTargetView>();
            SetReferences(view, ("_target", target), ("_model", model));
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_spin").floatValue = spin;
            serialized.FindProperty("_lean").floatValue = lean;
            serialized.FindProperty("_hop").floatValue = hop;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabFolder}EventTarget_{happening.Id}.prefab");
            Object.DestroyImmediate(root);
            return prefab.GetComponent<EventTarget>();
        }

        // Golden sparkles that trail behind it and glitter around it, so that it shows across the hall.
        private static void AddTrail(Transform root, float perSecond)
        {
            ParticleSystem trail = CreateParticles(root, "Trail", Spark, new Vector3(0.05f, 0.05f, 1f), 0.25f, 1.1f);
            ParticleSystem.MainModule main = trail.main;
            main.playOnAwake = true;
            main.loop = true;
            main.gravityModifier = -0.05f;
            main.startColor = new Color(1f, 0.85f, 0.4f);
            ParticleSystem.EmissionModule emission = trail.emission;
            emission.enabled = true;
            emission.rateOverTime = perSecond;
            emission.rateOverDistance = 6f;
            ParticleSystem.ShapeModule shape = trail.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.35f;
            ParticleSystem.SizeOverLifetimeModule size = trail.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
        }

        private static void AddGift(ModelBuilder b, Material paper, Vector3 center, float size)
        {
            float band = size * 0.2f;
            b.Box(paper, center, Vector3.one * size, size * 0.04f, null, 1)
                .Box(Gold, center, new Vector3(band, size * 1.02f, size * 1.02f), size * 0.02f, null, 1)
                .Box(Gold, center, new Vector3(size * 1.02f, size * 1.02f, band), size * 0.02f, null, 1);
            foreach (float side in new[] { -1f, 1f })
                b.Box(Gold, center + new Vector3(side * size * 0.2f, size * 0.6f, 0f), new Vector3(size * 0.38f, size * 0.1f, size * 0.22f), size * 0.045f, Quaternion.Euler(0f, 0f, side * 25f));
        }

        private static GameObject CreateEvents()
        {
            var root = new GameObject();
            root.AddComponent<FloorEventSystem>();
            var feedback = root.AddComponent<FloorEventFeedback>();
            var flake = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Storm_Flake.mat");
            var steam = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Grinder_Steam.mat");
            SetReferenceArray(feedback, "_events", System.Array.ConvertAll(Events, happening => (Object)LoadEvent(happening.Id)));
            SetReferenceArray(feedback, "_weather",
                AddWeather(root.transform, "Wind", flake, new Vector3(0f, 90f, 0f), new Vector3(26f, 5f, 1f), new Vector3(-9.5f, 2.6f, 0f), Color.white, 0.08f, 9f, 2.1f, 220f),
                AddWeather(root.transform, "Confetti", Spark, new Vector3(90f, 0f, 0f), new Vector3(18f, 28f, 1f), new Vector3(0f, 9f, 0f), new Color(1f, 0.6f, 0.3f), 0.05f, 2f, 4f, 50f),
                AddWeather(root.transform, "Frost", flake, new Vector3(90f, 0f, 0f), new Vector3(18f, 28f, 1f), new Vector3(0f, 9f, 0f), new Color(0.7f, 0.9f, 1f), 0.09f, 2.5f, 3.4f, 160f),
                AddWeather(root.transform, "Steam", steam, new Vector3(-90f, 0f, 0f), new Vector3(18f, 28f, 1f), new Vector3(0f, 0.1f, 0f), Color.white, 1.5f, 0.9f, 4f, 14f),
                AddWeather(root.transform, "Stars", Spark, new Vector3(90f, 0f, 0f), new Vector3(18f, 28f, 1f), new Vector3(0f, 9.5f, 0f), new Color(1f, 0.9f, 0.5f), 0.06f, 1.8f, 5f, 70f));
            SetReferenceArray(feedback, "_loopClips", GameAudio.Load("Wind"), null, GameAudio.Load("Wind"), GameAudio.Load("Fire"), null);

            AudioSource loop = ChimneySetup.AddFlatSound(root.transform, "Loop", null, 0f);
            loop.loop = true;
            SetReferences(feedback, ("_confetti", AddBurst(root.transform, "CatchConfetti", 3.4f, 1.2f)),
                ("_flat", ChimneySetup.AddFlatSound(root.transform, "Flat", null, 0.7f)), ("_loop", loop), ("_startClip", GameAudio.Load("StarJingle")),
                ("_hitClip", GameAudio.Load("Clonk")), ("_catchClip", GameAudio.Load("WinSmall_2")), ("_chimeClip", GameAudio.Load("ComboNote")));
            return root;
        }

        private static ParticleSystem AddWeather(Transform parent, string name, Material material, Vector3 direction, Vector3 area, Vector3 place,
            Color color, float size, float speed, float seconds, float rate)
        {
            var system = AddGroup(parent, "Weather_" + name, place).gameObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 1000;
            main.startLifetime = seconds;
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.7f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
            main.startColor = color;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.rotation = direction;
            shape.scale = area;
            ParticleSystem.NoiseModule gusts = system.noise;
            gusts.enabled = true;
            gusts.strength = 0.6f;
            gusts.frequency = 0.3f;
            ParticleSystem.SizeOverLifetimeModule fade = system.sizeOverLifetime;
            fade.enabled = true;
            fade.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(0.2f, 1f), new Keyframe(0.8f, 1f), new Keyframe(1f, 0f)));
            system.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            return system;
        }

        private static void AddSystems()
        {
            using var systems = new PrefabUtility.EditPrefabContentsScope(FloorSetup.SystemsPath);
            GameObject root = systems.prefabContentsRoot;
            if (!root.TryGetComponent(out BoostSystem boosts))
                boosts = root.AddComponent<BoostSystem>();
            SetReferenceArray(boosts, "_saved", new Object[] { AssetDatabase.LoadAssetAtPath<BoostDefinition>("Assets/_Project/Data/Boosts/Stove.asset") });
        }

        /// <summary>A lectern with the open collection book on it, beside the shelf.</summary>
        private static void AddBook(Transform shelfRoot, ToyShelf shelf, Vector3 place)
        {
            Transform root = AddGroup(shelfRoot, "Book", place);
            // The reader stands in front of the shelf, so the book faces the room.
            root.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var collider = root.gameObject.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.6f, 0f);
            collider.size = new Vector3(0.62f, 1.2f, 0.5f);
            SetReferences(root.gameObject.AddComponent<CollectionBook>(), ("_shelf", shelf));

            Material cream = Paint("Book_Paper", new Color(0.97f, 0.93f, 0.82f), 0.1f);
            var tilt = Quaternion.Euler(-25f, 0f, 0f);
            var top = new Vector3(0f, 1.02f, 0f);
            var b = new ModelBuilder();
            b.Box(Wood, new Vector3(0f, 0.04f, 0f), new Vector3(0.5f, 0.08f, 0.4f), 0.02f)
                .Box(Wood, new Vector3(0f, 0.5f, 0f), new Vector3(0.12f, 0.9f, 0.12f), 0.02f)
                .Box(Wood, top, new Vector3(0.56f, 0.04f, 0.42f), 0.015f, tilt)
                .Box(Red, top + tilt * new Vector3(0f, 0.03f, 0f), new Vector3(0.6f, 0.025f, 0.44f), 0.01f, tilt);
            for (int side = -1; side <= 1; side += 2)
            {
                // Two open pages that rise a little towards the spine.
                Quaternion page = tilt * Quaternion.Euler(0f, 0f, side * -6f);
                b.Box(cream, top + tilt * new Vector3(side * 0.14f, 0.06f, 0f), new Vector3(0.27f, 0.035f, 0.4f), 0.01f, page);
                for (int line = 0; line < 5; line++)
                    b.Box(Dark, top + tilt * new Vector3(side * 0.14f, 0.08f, 0.12f - line * 0.06f), new Vector3(0.18f, 0.004f, 0.012f), 0.002f, page);
            }

            b.Box(Gold, top + tilt * new Vector3(0.02f, 0.08f, -0.24f), new Vector3(0.03f, 0.005f, 0.14f), 0.002f, tilt);
            MachineParts.AddCandyPost(b, Red, Snow, Brass, new Vector3(0.22f, 0f, 0.17f), 0.025f, 0.95f);
            AddMesh(root, "Book_Lectern", b, Vector3.zero);
        }

        private static void AddHud(TextTable texts)
        {
            using var hud = new PrefabUtility.EditPrefabContentsScope(HudPath);
            Transform root = hud.prefabContentsRoot.transform;
            foreach (string old in new[] { "Requests", "Boosts", "News", "Book", "FoundCard", "EventCard", "EventLive" })
            {
                Transform found = root.Find(old);
                if (found != null)
                    Object.DestroyImmediate(found.gameObject);
            }

            AddRequests(root, texts);
            AddBoosts(root, texts);
            AddNews(root, texts);
            BookSetup.AddBookPage(root, texts, ExtrasData.Load<ShelfConfig>(DataFolder + "ShelfConfig.asset").SetSize);
            AddFoundCard(root, texts);
            AddEventCard(root, texts);
        }

        // Under the toy that turns in the middle of the view.
        private static void AddFoundCard(Transform root, TextTable texts)
        {
            var middle = new Vector2(0.5f, 0.5f);
            RectTransform holder = AddRect(root, "FoundCard", middle, middle, new Vector2(0f, -40f), new Vector2(1000f, 140f));
            RectTransform titleRect = AddRect(holder, "Title", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -30f), new Vector2(0f, 64f));
            TMP_Text title = AddText(titleRect, 56f, UiSetupUtility.Gold, TextAlignmentOptions.Center);
            UiTheme.SetFont(title, UiTheme.TextFont, true);
            RectTransform nameRect = AddRect(holder, "Name", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -94f), new Vector2(0f, 44f));
            TMP_Text name = AddText(nameRect, 32f, Cream, TextAlignmentOptions.Center);
            UiTheme.SetFont(name, UiTheme.TextFont, true);
            name.enableAutoSizing = true;
            name.fontSizeMin = 20f;
            name.fontSizeMax = 32f;
            RectTransform setRect = AddRect(holder, "Set", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -146f), new Vector2(0f, 40f));
            TMP_Text set = AddText(setRect, 28f, UiSetupUtility.Gold, TextAlignmentOptions.Center);
            UiTheme.SetFont(set, UiTheme.TextFont, true);
            const int Icons = 5;
            var icons = new Object[Icons];
            for (int i = 0; i < Icons; i++)
            {
                var top = new Vector2(0.5f, 1f);
                RectTransform iconRect = AddRect(holder, "Icon_" + i, top, top, new Vector2((i - (Icons - 1) / 2f) * 84f, -206f), new Vector2(76f, 76f));
                UnityEngine.UI.Image icon = AddImage(iconRect, null, Color.white);
                icon.preserveAspect = true;
                icons[i] = icon;
            }

            ParticleSystem burst = CreateParticles(holder, "Burst", Spark, new Vector3(0.012f, 0.012f, 1f), 0.9f, 0.9f);
            ParticleSystem.MainModule burstMain = burst.main;
            burstMain.gravityModifier = 0.15f;
            burstMain.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.4f), new Color(1f, 1f, 1f)) { mode = ParticleSystemGradientMode.TwoColors };
            ParticleSystem.ShapeModule burstShape = burst.shape;
            burstShape.shapeType = ParticleSystemShapeType.Sphere;
            burstShape.radius = 0.04f;
            AudioSource audio = PileSetup.AddSound(holder, "Audio", null, 0.9f);
            audio.spatialBlend = 0f;
            audio.outputAudioMixerGroup = MixerSetup.FindGroup(MixerSetup.GetOrCreate(), "Sfx");
            var card = holder.gameObject.AddComponent<ToyFoundCard>();
            SetReferences(card, ("_texts", texts), ("_title", title), ("_name", name),
                ("_punch", AddPunch(title)), ("_audio", audio), ("_newClip", GameAudio.Load("StarJingle")),
                ("_goldenClip", GameAudio.Load("GoldenToy")), ("_gold", Gold), ("_set", set), ("_burst", burst), ("_popClip", GameAudio.Load("Sparkle")));
            SetReferenceArray(card, "_setIcons", icons);
        }

        // A card above the middle of the view when an event starts and ends, and its count at the top.
        private static void AddEventCard(Transform root, TextTable texts)
        {
            // In the lane of the news, which waits meanwhile; the live count sits under the snowstorm bar.
            var top = new Vector2(0.5f, 1f);
            RectTransform holder = AddRect(root, "EventCard", top, top, new Vector2(0f, -236f), new Vector2(1200f, 220f));
            TMP_Text title = AddCardText(holder, "Title", 0f, 76f, 68f);
            TMP_Text line = AddCardText(holder, "Line", -80f, 44f, 32f);
            line.color = Cream;
            TMP_Text joy = AddCardText(holder, "Joy", -134f, 64f, 54f);
            joy.color = UiSetupUtility.Gold;

            RectTransform liveRect = AddRect(root, "EventLive", top, top, new Vector2(0f, -166f), new Vector2(900f, 54f));
            TMP_Text live = AddText(liveRect, 38f, Cream, TextAlignmentOptions.Center);
            UiTheme.SetFont(live, UiTheme.TextFont, true);
            live.enableAutoSizing = true;
            live.fontSizeMin = 22f;
            live.fontSizeMax = 38f;

            AudioSource audio = PileSetup.AddSound(holder, "Audio", null, 0.85f);
            audio.spatialBlend = 0f;
            audio.outputAudioMixerGroup = MixerSetup.FindGroup(MixerSetup.GetOrCreate(), "Sfx");
            SetReferences(holder.gameObject.AddComponent<FloorEventHud>(), ("_texts", texts), ("_title", title), ("_line", line), ("_joy", joy),
                ("_titlePunch", AddPunch(title)), ("_joyPunch", AddPunch(joy)), ("_live", live), ("_livePunch", AddPunch(live)),
                ("_audio", audio), ("_allClip", GameAudio.Load("WinBig")), ("_missClip", GameAudio.Load("Deny")), ("_countClip", GameAudio.Load("Tick")));
        }

        private static TMP_Text AddCardText(RectTransform holder, string name, float top, float height, float size)
        {
            var upper = new Vector2(0f, 1f);
            RectTransform rect = AddRect(holder, name, upper, new Vector2(1f, 1f), new Vector2(0f, top), new Vector2(0f, height));
            TMP_Text text = AddText(rect, size, UiSetupUtility.Gold, TextAlignmentOptions.Center);
            UiTheme.SetFont(text, UiTheme.TextFont, true);
            text.enableAutoSizing = true;
            text.fontSizeMin = size * 0.5f;
            text.fontSizeMax = size;
            return text;
        }

        // Below the name of the floor.
        private static void AddRequests(Transform root, TextTable texts)
        {
            RectTransform panel = AddPanel(root, "Requests", new Vector2(0f, 1f), new Vector2(32f, -296f), new Vector2(430f, 168f));
            TMP_Text title = AddLine(panel, "Title", 12f, 32f, 24f, UiSetupUtility.Gold, TextAlignmentOptions.Left);
            int count = RequestBoard.Size;
            Object[] lines = new Object[count], progress = new Object[count], punches = new Object[count];
            for (int i = 0; i < count; i++)
            {
                float top = 48f + i * 35f;
                TMP_Text line = AddFitting(panel, "Line_" + i, top, new Vector2(24f, -150f), 22f, TextAlignmentOptions.Left);
                progress[i] = AddFitting(panel, "Progress_" + i, top, new Vector2(286f, -24f), 22f, TextAlignmentOptions.Right);
                lines[i] = line;
                punches[i] = AddPunch(line);
            }

            var view = panel.gameObject.AddComponent<RequestHud>();
            SetReferences(view, ("_texts", texts), ("_title", title));
            SetReferenceArray(view, "_lines", lines);
            SetReferenceArray(view, "_progress", progress);
            SetReferenceArray(view, "_punches", punches);
        }

        // Below the gifts that are left and the golden ribbon.
        private static void AddBoosts(Transform root, TextTable texts)
        {
            const int Count = 4;
            var corner = Vector2.one;
            RectTransform group = AddRect(root, "Boosts", corner, corner, new Vector2(-32f, -236f), new Vector2(380f, 300f));
            Object[] rows = new Object[Count], names = new Object[Count], values = new Object[Count], bars = new Object[Count];
            for (int i = 0; i < Count; i++)
            {
                RectTransform row = AddPanel(group, "Row_" + i, corner, new Vector2(0f, i * -80f), new Vector2(380f, 74f));
                names[i] = AddFitting(row, "Name", 9f, new Vector2(24f, -110f), 24f, TextAlignmentOptions.Left);
                values[i] = AddFitting(row, "Value", 9f, new Vector2(270f, -24f), 24f, TextAlignmentOptions.Right);
                RectTransform track = UiPolish.GetRect(row, "BarTrack", Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, 12f), new Vector2(-44f, 18f));
                bars[i] = UiPolish.FillBar(track, new Color32(0xFF, 0xC2, 0x3C, 0xFF)).rectTransform;
                rows[i] = row.gameObject;
            }

            var view = group.gameObject.AddComponent<BoostHud>();
            SetReferences(view, ("_texts", texts));
            SetReferenceArray(view, "_rows", rows);
            SetReferenceArray(view, "_names", names);
            SetReferenceArray(view, "_values", values);
            SetReferenceArray(view, "_bars", bars);
        }

        private static void AddNews(Transform root, TextTable texts)
        {
            var top = new Vector2(0.5f, 1f);
            RectTransform rect = AddRect(root, "News", top, top, new Vector2(0f, -310f), new Vector2(1050f, 100f));
            TMP_Text label = AddText(rect, 36f, Cream, TextAlignmentOptions.Center);
            UiTheme.SetFont(label, UiTheme.TextFont, true);
            // One line that gets smaller when it is long, so that it never covers the rest of the screen.
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.enableAutoSizing = true;
            label.fontSizeMin = 22f;
            label.fontSizeMax = 36f;
            label.overflowMode = TextOverflowModes.Ellipsis;
            SetReferences(rect.gameObject.AddComponent<NewsBanner>(), ("_texts", texts), ("_label", label), ("_punch", AddPunch(label)));
        }

        /// <summary>One line that gets smaller when it is long. The sides are offsets from the left and the right edge.</summary>
        private static TMP_Text AddFitting(Transform panel, string name, float top, Vector2 sides, float size, TextAlignmentOptions alignment)
        {
            TMP_Text text = AddLine(panel, name, top, 34f, size, Cream, alignment);
            text.rectTransform.offsetMin = new Vector2(sides.x, text.rectTransform.offsetMin.y);
            text.rectTransform.offsetMax = new Vector2(sides.y, text.rectTransform.offsetMax.y);
            text.enableAutoSizing = true;
            text.fontSizeMin = 13f;
            text.fontSizeMax = size;
            return text;
        }

        internal static ParticleSystem AddBurst(Transform parent, string name, float speed, float seconds)
        {
            ParticleSystem confetti = CreateParticles(parent, name, Scraps, new Vector3(0.05f, 0.07f, 1f), speed, seconds);
            ParticleSystem.MainModule main = confetti.main;
            main.startColor = JuiceSetup.ConfettiColors();
            return confetti;
        }

        internal static Renderer AddMesh(Transform parent, string name, ModelBuilder model, Vector3 place) =>
            ModelBuilder.AddTo(parent, name, place, $"{MeshFolder}/{name}.asset", model);

        /// <summary>Gets smaller when the text is long.</summary>
        private static TMP_Text AddLabel(Transform parent, string name, Vector3 place, Vector2 area, float size, Color color, bool hasLines = false)
        {
            TMP_Text label = GrinderSetup.AddLabel(parent, name, place, size, color);
            label.rectTransform.sizeDelta = area;
            label.enableAutoSizing = true;
            label.fontSizeMin = 0.4f;
            label.fontSizeMax = size;
            if (hasLines)
                label.textWrappingMode = TextWrappingModes.Normal;
            return label;
        }
    }
}
