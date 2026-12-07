using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Noel.Editor.GiftSetup;
using static Noel.Editor.HandsSetup;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Builds the slot machine and places it at the right wall, opposite the grinder. The prefab and its meshes are built anew
    /// every time; the config is kept. Run Connect Scene afterwards.
    /// </summary>
    public static class SlotSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string ConfigPath = "Assets/_Project/Data/SlotConfig.asset";
        private const string PrefabPath = "Assets/_Project/Prefabs/SlotMachine.prefab";
        private const int ReelCount = 3;
        private const float ReelY = 1.5f;
        private const float ReelGap = 0.3f;

        private static readonly Vector3 Place3D = new Vector3(9.3f, 0f, -6f);
        private static readonly Vector3 LooksAt = new Vector3(0f, 0f, -6f);

        private static readonly Vector3 SignPlace = new Vector3(0f, 1.99f, 0.3f);

        // The sloping desk with the buttons for the bet.
        private static readonly Vector3 DeskPlace = new Vector3(0f, 0.965f, 0.56f);
        private static readonly Quaternion DeskTurn = Quaternion.Euler(30f, 0f, 0f);

        private static readonly (string Key, string Text)[] Texts =
        {
            ("slot.title", "Noel\nŞansı"),
            ("slot.bet", "BAHİS"),
            ("slot.times", "x{0:0.#}"),
            ("slot.storm", "KAR"),
            ("slot.jackpot", "İKRAMİYE!"),
            ("slot.poor", "NEŞE YETMİYOR"),
            ("slot.share", "%{0:0.#}"),
            ("slot.all", "HEPSİ"),
            ("hint.slot", "Tıkla, kolu çek"),
            ("hint.slot_bet", "Tıkla, bahsi seç")
        };

        // Out of 1000 pulls; three equal toys bring this many times the bet.
        private static readonly (string Toy, float Weight, double Payout, bool Storm, bool Jackpot, Vector3 Turn)[] Prizes =
        {
            ("StarCookie", 110f, 2d, false, false, new Vector3(90f, 0f, 0f)),
            ("CandyCane", 70f, 3d, false, false, Vector3.zero),
            ("Teddy", 36f, 5d, false, false, Vector3.zero),
            ("HandBell", 14f, 10d, false, false, Vector3.zero),
            ("SnowGlobe", 22f, 1d, true, false, Vector3.zero),
            ("Hat", 2.5f, 50d, false, true, new Vector3(0f, 70f, 0f))
        };

        // Places in the list of prizes. Every reel has every toy.
        private static readonly int[][] Reels =
        {
            new[] { 0, 1, 2, 0, 3, 1, 4, 5 },
            new[] { 0, 2, 1, 3, 0, 4, 1, 5 },
            new[] { 1, 0, 4, 2, 0, 5, 1, 3 }
        };

        [MenuItem("Noel/Setup/Build Slot Machine")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            TextTable texts = UiSetupUtility.GetOrCreateTexts(Texts);
            CreateFolder(ModelBuilder.MachineFolder);

            GameObject machine = Create(GetOrCreateConfig(), texts);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(machine, PrefabPath);
            Object.DestroyImmediate(machine);
            Place(scene, prefab, Place3D);
            FindInScene<SlotMachine>(scene).transform.SetPositionAndRotation(Place3D, Quaternion.LookRotation(LooksAt - Place3D));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static SlotConfig GetOrCreateConfig()
        {
            var config = AssetDatabase.LoadAssetAtPath<SlotConfig>(ConfigPath);
            if (config != null)
            {
                // Writes fields that are new since the asset was made.
                EditorUtility.SetDirty(config);
                return config;
            }

            config = ScriptableObject.CreateInstance<SlotConfig>();
            AssetDatabase.CreateAsset(config, ConfigPath);
            var serialized = new SerializedObject(config);
            SerializedProperty prizes = serialized.FindProperty("_prizes");
            prizes.arraySize = Prizes.Length;
            for (int i = 0; i < Prizes.Length; i++)
            {
                SerializedProperty prize = prizes.GetArrayElementAtIndex(i);
                prize.FindPropertyRelative("_toy").objectReferenceValue = LoadToy(Prizes[i].Toy);
                prize.FindPropertyRelative("_weight").floatValue = Prizes[i].Weight;
                prize.FindPropertyRelative("_payout").doubleValue = Prizes[i].Payout;
                prize.FindPropertyRelative("_startsSnowstorm").boolValue = Prizes[i].Storm;
                prize.FindPropertyRelative("_isJackpot").boolValue = Prizes[i].Jackpot;
                prize.FindPropertyRelative("_turn").vector3Value = Prizes[i].Turn;
            }

            SerializedProperty reels = serialized.FindProperty("_reels");
            reels.arraySize = Reels.Length;
            for (int i = 0; i < Reels.Length; i++)
            {
                var toys = new Object[Reels[i].Length];
                for (int j = 0; j < toys.Length; j++)
                    toys[j] = LoadToy(Prizes[Reels[i][j]].Toy);
                SetArray(reels.GetArrayElementAtIndex(i).FindPropertyRelative("_toys"), toys);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return config;
        }

        private static ToyType LoadToy(string name) =>
            AssetDatabase.LoadAssetAtPath<ToyType>($"Assets/_Project/Data/Toys/{name}.asset");

        // Faces +Z, so the left side of the player is +X. 1.3 m wide and 2.6 m high.
        private static GameObject Create(SlotConfig config, TextTable texts)
        {
            Material red = Paint("Grinder_Red", new Color(0.72f, 0.11f, 0.12f), 0.45f);
            Material green = Paint("Grinder_Green", new Color(0.09f, 0.33f, 0.20f), 0.45f);
            Material brass = Paint("Grinder_Brass", new Color(0.92f, 0.66f, 0.24f), 0.65f);
            Material dark = Paint("Grinder_Dark", new Color(0.09f, 0.08f, 0.09f), 0.3f);
            Material cream = Paint("Slot_Cream", new Color(0.96f, 0.89f, 0.76f), 0.35f);
            Material snow = Paint("Slot_Snow", new Color(0.95f, 0.97f, 1f), 0.15f);
            Material bulbs = GetOrCreateMaterial("Slot_Bulbs", "Universal Render Pipeline/Unlit", m =>
                m.SetColor("_BaseColor", new Color(2.6f, 1.8f, 0.7f)));

            var root = new GameObject();
            var collider = root.AddComponent<BoxCollider>();
            // The bet buttons stick out of it.
            collider.center = new Vector3(-0.06f, 1.2f, -0.02f);
            collider.size = new Vector3(1.5f, 2.4f, 0.92f);

            Transform model = AddGroup(root.transform, "Model", Vector3.zero);
            AddMesh(model, "Cabinet", CreateCabinet(red, green, brass, dark, cream, snow), Vector3.zero);
            var bulbGroups = new Object[2];
            for (int i = 0; i < bulbGroups.Length; i++)
                bulbGroups[i] = AddMesh(model, "Bulbs_" + i, CreateBulbs(bulbs, i), Vector3.zero);

            var reels = new Object[ReelCount];
            for (int i = 0; i < ReelCount; i++)
            {
                Renderer drum = AddMesh(model, "Reel_" + i, i == 0 ? CreateDrum(cream, brass) : null, new Vector3((1 - i) * ReelGap, ReelY, 0f));
                if (i > 0)
                    CopyMesh((Transform)reels[0], drum);
                reels[i] = drum.transform;
            }

            Transform lever = AddMesh(model, "Lever", CreateLever(red, brass), new Vector3(-0.72f, 1.15f, 0.05f)).transform;
            AddNutcracker(model, 0.5f);
            AddNutcracker(model, -0.5f);

            var light = AddGroup(model, "Light", new Vector3(0f, 1.72f, 0.85f)).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 2.6f;
            light.intensity = 1.2f;
            light.color = new Color(1f, 0.85f, 0.6f);

            TMP_Text title = AddLabel(model, "Title", new Vector3(0f, 2.15f, 0.4f), 1.2f, UiSetupUtility.Gold);
            TMP_Text display = AddLabel(model, "Display", new Vector3(0f, 1.135f, 0.444f), 0.9f, UiSetupUtility.Gold);

            var places = new Object[Prizes.Length];
            var labels = new Object[Prizes.Length];
            for (int i = 0; i < Prizes.Length; i++)
            {
                var place = new Vector3(0.4f - i % 3 * 0.31f, 0.59f - i / 3 * 0.24f, 0.48f);
                places[i] = AddGroup(model, "Prize_" + i, place);
                labels[i] = AddLabel(model, "PrizeLabel_" + i, place + new Vector3(-0.13f, 0f, -0.028f), 0.8f, new Color(0.45f, 0.05f, 0.07f));
            }

            Material paper = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/GiftParticle.mat");
            var spark = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Golden_Spark.mat");
            ParticleSystem coins = CreateParticles(root.transform, "SlotCoins", spark, new Vector3(0.08f, 0.08f, 1f), 4.2f, 1.5f);
            coins.transform.localPosition = new Vector3(0f, 1.05f, 0.6f);
            ParticleSystem.MainModule main = coins.main;
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.8f, 0.25f), new Color(1f, 0.95f, 0.7f));
            main.gravityModifier = 0.8f;
            ParticleSystem confetti = CreateParticles(root.transform, "SlotConfetti", paper, new Vector3(0.05f, 0.07f, 1f), 4.5f, 2f);
            confetti.transform.localPosition = new Vector3(0f, 2f, 0.4f);
            main = confetti.main;
            main.startColor = JuiceSetup.ConfettiColors();

            var slot = root.AddComponent<SlotMachine>();
            SetReferences(slot, ("_config", config), ("_collider", collider));

            AudioSource audio = PileSetup.AddSound(root.transform, "Audio", null, 0.9f);
            audio.spatialBlend = 0.3f;
            AudioSource turning = PileSetup.AddSound(root.transform, "Turning", GameAudio.Load("Reels"), 0.6f);
            turning.loop = true;
            AudioSource stop = PileSetup.AddSound(root.transform, "Stop", GameAudio.Load("ReelStop"), 0.8f);
            foreach (AudioSource source in root.GetComponentsInChildren<AudioSource>())
            {
                source.transform.localPosition = new Vector3(0f, ReelY, 0f);
                source.outputAudioMixerGroup = MixerSetup.FindGroup(MixerSetup.GetOrCreate(), "Sfx");
            }

            var view = root.AddComponent<SlotMachineView>();
            AddBetButtons(model, slot, view, config.BetShares.Count);
            SetReferences(view, ("_slot", slot), ("_texts", texts), ("_model", model), ("_lever", lever), ("_light", light),
                ("_title", title), ("_display", display), ("_coins", coins), ("_confetti", confetti),
                ("_audio", audio), ("_turning", turning), ("_stop", stop),
                ("_leverClip", GameAudio.Load("Lever")), ("_tickClip", GameAudio.Load("Tick")), ("_chooseClip", GameAudio.Load("ReelStop")),
                ("_mediumClip", GameAudio.Load("WinMedium")), ("_bigClip", GameAudio.Load("WinBig")),
                ("_jackpotClip", GameAudio.Load("GoldenToy")), ("_stormClip", GameAudio.Load("StarJingle")),
                ("_arriveClip", GameAudio.Load("BigPay")), ("_refuseClip", GameAudio.Load("Deny")));
            SetReferenceArray(view, "_reels", reels);
            SetReferenceArray(view, "_bulbs", bulbGroups);
            SetReferenceArray(view, "_prizePlaces", places);
            SetReferenceArray(view, "_prizeLabels", labels);
            return root;
        }

        private static void AddBetButtons(Transform model, SlotMachine slot, SlotMachineView view, int count)
        {
            const float Width = 1f;
            Material material = GetOrCreateMaterial("Slot_Button", "Universal Render Pipeline/Lit", m =>
            {
                m.SetFloat("_Smoothness", 0.4f);
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                m.SetColor("_EmissionColor", Color.black);
            });

            Transform desk = AddGroup(model, "Bets", DeskPlace);
            desk.localRotation = DeskTurn;
            float step = Width / count;
            var mesh = new ModelBuilder().Box(material, Vector3.zero, new Vector3(step - 0.02f, 0.045f, 0.13f), 0.015f);
            var buttons = new Object[count];
            var labels = new Object[count];
            for (int i = 0; i < count; i++)
            {
                var place = new Vector3(Width * 0.5f - step * (i + 0.5f), 0.032f, 0f);
                Renderer button = AddMesh(desk, "Bet_" + i, i == 0 ? mesh : null, place);
                if (i > 0)
                    CopyMesh(((Renderer)buttons[0]).transform, button);
                buttons[i] = button;

                // A little higher and wider than the button, so it is easy to aim at.
                var target = button.gameObject.AddComponent<BoxCollider>();
                target.center = Vector3.up * 0.01f;
                target.size = new Vector3(step, 0.09f, 0.2f);
                var choice = button.gameObject.AddComponent<SlotBetButton>();
                var serialized = new SerializedObject(choice);
                serialized.FindProperty("_slot").objectReferenceValue = slot;
                serialized.FindProperty("_choice").intValue = i;
                serialized.ApplyModifiedPropertiesWithoutUndo();

                TMP_Text label = AddLabel(button.transform, "Label", Vector3.up * 0.025f, 0.65f, new Color(0.3f, 0.03f, 0.04f));
                label.transform.localRotation = Quaternion.LookRotation(Vector3.down, Vector3.back);
                label.rectTransform.sizeDelta = new Vector2(step - 0.035f, 0.1f);
                label.enableAutoSizing = true;
                label.fontSizeMin = 0.3f;
                label.fontSizeMax = 0.65f;
                labels[i] = label;
            }

            SetReferenceArray(view, "_betButtons", buttons);
            SetReferenceArray(view, "_betLabels", labels);
        }

        private static ModelBuilder CreateCabinet(Material red, Material green, Material brass, Material dark, Material cream, Material snow)
        {
            var b = new ModelBuilder();
            b.Box(dark, new Vector3(0f, 0.05f, 0f), new Vector3(1.3f, 0.1f, 0.94f), 0.03f)
                .Box(brass, new Vector3(0f, 0.13f, 0f), new Vector3(1.26f, 0.08f, 0.9f), 0.035f)
                .Box(red, new Vector3(0f, 0.56f, 0f), new Vector3(1.22f, 0.86f, 0.84f), 0.07f)
                .Box(brass, new Vector3(0f, 1f, 0f), new Vector3(1.28f, 0.08f, 0.92f), 0.035f);

            // The list of prizes in a brass frame.
            b.Box(brass, new Vector3(0f, 0.47f, 0.41f), new Vector3(1f, 0.56f, 0.05f), 0.022f)
                .Box(cream, new Vector3(0f, 0.47f, 0.425f), new Vector3(0.94f, 0.5f, 0.05f), 0.018f);

            // The open front with the reels behind it.
            for (int side = -1; side <= 1; side += 2)
            {
                b.Box(red, new Vector3(side * 0.54f, 1.48f, 0f), new Vector3(0.16f, 0.94f, 0.84f), 0.06f)
                    .Box(green, new Vector3(side * 0.625f, 1.48f, 0f), new Vector3(0.03f, 0.7f, 0.6f), 0.014f)
                    .Box(brass, new Vector3(side * ReelGap * 0.5f, ReelY, 0.02f), new Vector3(0.014f, 0.62f, 0.76f), 0.006f)
                    .Box(brass, new Vector3(side * 0.465f, ReelY, 0.42f), new Vector3(0.035f, 0.58f, 0.05f), 0.015f);

                // Points at the row that counts.
                b.Turned(red, new Vector3(side * 0.485f, ReelY, 0.45f), Quaternion.Euler(0f, 0f, side * 90f), 20,
                    new Vector2(0f, 0f), new Vector2(0.034f, 0f), new Vector2(0.03f, 0.015f), new Vector2(0f, 0.075f));
                MachineParts.AddCandyPost(b, red, snow, brass, new Vector3(side * 0.58f, 0.16f, 0.43f), 0.036f, 1.725f);
            }

            b.Box(red, new Vector3(0f, 1.135f, 0.37f), new Vector3(0.98f, 0.21f, 0.1f), 0.03f)
                .Box(brass, new Vector3(0f, 1.135f, 0.412f), new Vector3(0.9f, 0.16f, 0.04f), 0.018f)
                .Box(dark, new Vector3(0f, 1.135f, 0.422f), new Vector3(0.86f, 0.12f, 0.04f), 0.016f)
                .Box(red, new Vector3(0f, 1.86f, 0.37f), new Vector3(0.98f, 0.16f, 0.1f), 0.03f)
                .Box(brass, new Vector3(0f, 1.785f, 0.42f), new Vector3(0.96f, 0.035f, 0.05f), 0.015f)
                .Box(brass, new Vector3(0f, 1.235f, 0.42f), new Vector3(0.96f, 0.035f, 0.05f), 0.015f)
                .Box(green, new Vector3(0f, 1.48f, -0.4f), new Vector3(1f, 0.94f, 0.06f), 0.02f)
                .Box(brass, new Vector3(0f, 1.96f, 0f), new Vector3(1.3f, 0.08f, 0.94f), 0.035f);

            // The tray with a few coins.
            b.Box(brass, new Vector3(0f, 0.8f, 0.6f), new Vector3(0.56f, 0.03f, 0.34f), 0.013f)
                .Box(brass, new Vector3(0f, 0.835f, 0.76f), new Vector3(0.56f, 0.09f, 0.025f), 0.012f)
                .Box(brass, new Vector3(0.27f, 0.835f, 0.6f), new Vector3(0.025f, 0.09f, 0.34f), 0.012f)
                .Box(brass, new Vector3(-0.27f, 0.835f, 0.6f), new Vector3(0.025f, 0.09f, 0.34f), 0.012f)
                .Box(dark, new Vector3(0f, 0.835f, 0.41f), new Vector3(0.5f, 0.07f, 0.04f), 0.015f)
                .Box(red, DeskPlace, new Vector3(1.06f, 0.05f, 0.2f), 0.022f, DeskTurn)
                .Box(brass, DeskPlace - DeskTurn * Vector3.up * 0.014f, new Vector3(1.1f, 0.03f, 0.23f), 0.013f, DeskTurn);
            for (int i = 0; i < 9; i++)
            {
                b.Turned(brass, new Vector3(-0.2f + i * 0.05f, 0.818f + i % 3 * 0.012f, 0.69f + (i % 2 - 0.5f) * 0.06f),
                    Quaternion.Euler(i * 37f % 14f, 0f, i * 23f % 16f - 8f), 20, new Vector2(0f, 0f), new Vector2(0.034f, 0f),
                    new Vector2(0.034f, 0.009f), new Vector2(0.028f, 0.009f), new Vector2(0.027f, 0.006f), new Vector2(0f, 0.006f));
            }

            // The hub of the lever.
            b.Turned(brass, new Vector3(-0.6f, 1.15f, 0.05f), Quaternion.Euler(0f, 0f, 90f), 28, new Vector2(0.11f, 0f), new Vector2(0.11f, 0.03f),
                new Vector2(0.08f, 0.05f), new Vector2(0.07f, 0.09f), new Vector2(0f, 0.09f));

            MachineParts.AddSign(b, SignPlace, brass, green, snow);
            MachineParts.AddSnowEdge(b, snow, new Vector3(0f, 1.99f, 0.46f), 0.66f);
            b.Box(snow, new Vector3(0f, 2.01f, 0f), new Vector3(1.32f, 0.05f, 0.95f), 0.022f);
            return b;
        }

        private static ModelBuilder CreateBulbs(Material material, int group)
        {
            // Around the sign, then above the window.
            var b = new ModelBuilder();
            int count = MachineParts.AddSignBulbs(b, SignPlace, material, group, 2);
            for (int i = 0; i < 13; i++)
            {
                if ((count + i) % 2 == group)
                    MachineParts.AddBulb(b, material, new Vector3(-0.42f + i * 0.07f, 1.855f, 0.418f));
            }

            return b;
        }

        private static ModelBuilder CreateDrum(Material cream, Material brass)
        {
            Quaternion lying = Quaternion.Euler(0f, 0f, 90f);
            var b = new ModelBuilder();
            b.Turned(cream, new Vector3(0.135f, 0f, 0f), lying, 48, new Vector2(0f, 0f), new Vector2(0.2f, 0f), new Vector2(0.2f, 0.27f), new Vector2(0f, 0.27f));
            foreach (float x in new[] { 0.14f, -0.12f })
            {
                b.Turned(brass, new Vector3(x, 0f, 0f), lying, 48, new Vector2(0.19f, 0f), new Vector2(0.215f, 0.004f),
                    new Vector2(0.215f, 0.016f), new Vector2(0.19f, 0.02f));
            }

            return b;
        }

        private static ModelBuilder CreateLever(Material red, Material brass) => new ModelBuilder()
            .Turned(brass, Vector3.zero, Quaternion.identity, 20, new Vector2(0f, -0.05f), new Vector2(0.035f, -0.045f), new Vector2(0.04f, 0f),
                new Vector2(0.03f, 0.04f), new Vector2(0.018f, 0.07f), new Vector2(0.015f, 0.5f))
            .Turned(red, new Vector3(0f, 0.54f, 0f), Quaternion.identity, 24, GrinderSetup.Ball(0.07f));

        private static void AddNutcracker(Transform parent, float x)
        {
            const float Height = 0.4f;
            ToyType toy = LoadToy("Nutcracker");
            Transform guard = AddGroup(parent, "Nutcracker", new Vector3(x * 1.1f, 2.03f + Height * 0.5f, 0.22f));
            guard.localScale = Vector3.one * Height;
            guard.gameObject.AddComponent<MeshFilter>().sharedMesh = toy.Mesh;
            guard.gameObject.AddComponent<MeshRenderer>().sharedMaterials = toy.Materials;
        }

        private static Renderer AddMesh(Transform parent, string name, ModelBuilder model, Vector3 position) =>
            ModelBuilder.AddTo(parent, name, position, $"{ModelBuilder.MachineFolder}/Slot_{name}.asset", model);

        private static void CopyMesh(Transform from, Renderer to)
        {
            to.GetComponent<MeshFilter>().sharedMesh = from.GetComponent<MeshFilter>().sharedMesh;
            to.sharedMaterials = from.GetComponent<MeshRenderer>().sharedMaterials;
        }

        private static TMP_Text AddLabel(Transform parent, string name, Vector3 position, float fontSize, Color color) =>
            GrinderSetup.AddLabel(parent, name, position, fontSize, color);
    }
}
