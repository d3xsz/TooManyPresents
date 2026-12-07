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
    /// Builds the machine that presses the Joy out of toys and places it at the left wall.
    /// The prefab and its meshes are built anew every time, the config is kept. Run Connect Scene afterwards.
    /// </summary>
    public static class GrinderSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string ConfigPath = "Assets/_Project/Data/GrinderConfig.asset";
        private const string PrefabPath = "Assets/_Project/Prefabs/Grinder.prefab";

        private static readonly Vector3 Place3D = new Vector3(-8.75f, 0f, -6f);
        private static readonly Vector3 LooksAt = new Vector3(0f, 0f, -6f);

        /// <summary>Added on both sides of a machine that was 1.7 m wide.</summary>
        private const float Wider = 0.42f;
        private const int BarParts = 12;

        private static readonly Vector3 SignPlace = new Vector3(0f, 1.96f, -0.82f);
        private static readonly Vector3 BarPlace = new Vector3(0f, 0.375f, 0.635f);
        private static readonly Vector3 LampPlace = new Vector3(-0.68f - Wider, 2.07f, -0.8f);
        private static readonly Vector3 ChimneyPlace = new Vector3(0.7f + Wider, 2.42f, -0.9f);

        private static readonly (string Key, string Text)[] Texts =
        {
            ("grinder.sign", "Neşe\nÖğütücü")
        };

        [MenuItem("Noel/Setup/Build Grinder")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            TextTable texts = UiSetupUtility.GetOrCreateTexts(Texts);
            var config = AssetDatabase.LoadAssetAtPath<GrinderConfig>(ConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<GrinderConfig>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }

            CreateFolder(ModelBuilder.MachineFolder);
            GameObject machine = Create(config, texts);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(machine, PrefabPath);
            Object.DestroyImmediate(machine);
            Place(scene, prefab, Place3D);
            FindInScene<ToyGrinder>(scene).transform.SetPositionAndRotation(Place3D, Quaternion.LookRotation(LooksAt - Place3D));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        // Faces +Z. 2.5 m wide, the player throws over the front edge.
        private static GameObject Create(GrinderConfig config, TextTable texts)
        {
            Material red = Paint("Grinder_Red", new Color(0.72f, 0.11f, 0.12f), 0.45f);
            Material green = Paint("Grinder_Green", new Color(0.09f, 0.33f, 0.20f), 0.45f);
            Material brass = Paint("Grinder_Brass", new Color(0.92f, 0.66f, 0.24f), 0.65f);
            Material dark = Paint("Grinder_Dark", new Color(0.09f, 0.08f, 0.09f), 0.3f);
            Material steel = Paint("Tool_Steel", new Color(0.78f, 0.82f, 0.88f), 0.75f);
            Material snow = Paint("Slot_Snow", new Color(0.95f, 0.97f, 1f), 0.15f);
            Material bulbs = GetOrCreateMaterial("Slot_Bulbs", "Universal Render Pipeline/Unlit", m =>
                m.SetColor("_BaseColor", new Color(2.6f, 1.8f, 0.7f)));
            Material lampMaterial = GetOrCreateMaterial("Grinder_Lamp", "Universal Render Pipeline/Lit", m =>
            {
                m.SetColor("_BaseColor", new Color(0.5f, 0.45f, 0.35f));
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                m.SetColor("_EmissionColor", new Color(0.1f, 0.3f, 0.1f));
            });

            var root = new GameObject();
            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 1f, 0f);
            collider.size = new Vector3(1.8f + 2f * Wider, 2f, 1.4f);

            AddMesh(root.transform, "Base", Vector3.zero, new ModelBuilder()
                .Box(dark, new Vector3(0f, 0.05f, 0f), new Vector3(1.82f + 2f * Wider, 0.1f, 1.42f), 0.035f)
                .Box(brass, new Vector3(0f, 0.12f, 0f), new Vector3(1.74f + 2f * Wider, 0.06f, 1.34f), 0.025f));
            Transform body = AddGroup(root.transform, "Body", Vector3.zero);
            AddMesh(body, "Case", Vector3.zero, CreateCase(red, green, brass, dark, steel, snow, bulbs));

            Transform rollerA = AddMesh(body, "RollerA", new Vector3(0f, 1.1f, 0.255f), CreateRoller(red, snow, steel, brass)).transform;
            Transform rollerB = AddMesh(body, "RollerB", new Vector3(0f, 1.1f, -0.255f), CreateRoller(red, snow, steel, brass)).transform;
            var gears = new Object[2];
            for (int i = 0; i < gears.Length; i++)
            {
                gears[i] = AddMesh(body, "Gear_" + i, new Vector3((i == 0 ? 1f : -1f) * (0.61f + Wider), 0.5f, 0.6f),
                    MachineParts.CreateCog(brass, green, 0.135f, 10)).transform;
            }

            TMP_Text title = AddLabel(body, "Title", SignPlace + new Vector3(0f, 0.16f, 0.1f), 1.1f, UiSetupUtility.Gold);
            TMP_Text counter = AddLabel(body, "Counter", new Vector3(0f, 0.625f, 0.66f), 2.6f, UiSetupUtility.Cream);
            counter.rectTransform.sizeDelta = new Vector2(1.3f, 0.26f);
            counter.enableAutoSizing = true;
            counter.fontSizeMin = 0.8f;
            counter.fontSizeMax = 2.6f;
            Object[] bar = CreateBar(body);

            Renderer lamp = AddMesh(body, "Lamp", LampPlace, new ModelBuilder().Turned(lampMaterial, Vector3.zero, Quaternion.identity, 24,
                new Vector2(0.05f, 0f), new Vector2(0.085f, 0.04f), new Vector2(0.1f, 0.09f), new Vector2(0.095f, 0.14f), new Vector2(0.07f, 0.19f),
                new Vector2(0.035f, 0.215f), new Vector2(0f, 0.22f)));
            var light = AddGroup(body, "LampLight", LampPlace + new Vector3(0f, 0.2f, 0.3f)).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 6f;
            light.intensity = 0f;

            Transform mouth = AddGroup(root.transform, "Mouth", new Vector3(0f, 1.25f, 0f));
            (ParticleSystem steam, ParticleSystem scraps, ParticleSystem joy) = CreateEffects(root.transform);

            var grinder = root.AddComponent<ToyGrinder>();
            SetReferences(grinder, ("_config", config));

            AudioSource hum = PileSetup.AddSound(root.transform, "Hum", GameAudio.Load("Grind"), 0f);
            hum.loop = true;
            AudioSource audio = PileSetup.AddSound(root.transform, "Pay", null, 0.9f);
            audio.spatialBlend = 0.3f;
            var landings = new Object[4];
            for (int i = 0; i < landings.Length; i++)
                landings[i] = PileSetup.AddSound(root.transform, "Landing_" + i, GameAudio.Load("Fill"), 0.8f);

            var view = root.AddComponent<GrinderView>();
            SetReferences(view, ("_grinder", grinder), ("_texts", texts), ("_body", body),
                ("_rollerA", rollerA), ("_rollerB", rollerB), ("_title", title), ("_counter", counter),
                ("_lamp", lamp), ("_lampLight", light), ("_steam", steam), ("_scraps", scraps), ("_joy", joy),
                ("_hum", hum), ("_audio", audio), ("_payClip", GameAudio.Load("Pay")), ("_bigPayClip", GameAudio.Load("BigPay")), ("_mouth", mouth));
            SetReferenceArray(view, "_landings", landings);
            SetReferenceArray(view, "_gears", gears);
            SetReferenceArray(view, "_bar", bar);
            foreach (AudioSource source in root.GetComponentsInChildren<AudioSource>())
                source.outputAudioMixerGroup = MixerSetup.FindGroup(MixerSetup.GetOrCreate(), "Sfx");
            return root;
        }

        private static ModelBuilder CreateCase(Material red, Material green, Material brass, Material dark, Material steel, Material snow, Material bulbs)
        {
            var b = new ModelBuilder();
            b.Box(red, new Vector3(0f, 0.52f, 0f), new Vector3(1.6f + 2f * Wider, 0.78f, 1.2f), 0.1f)
                .Box(brass, new Vector3(0f, 0.92f, 0f), new Vector3(1.72f + 2f * Wider, 0.09f, 1.32f), 0.04f)
                .Box(dark, new Vector3(0f, 0.95f, 0f), new Vector3(1.44f + 2f * Wider, 0.06f, 1.04f), 0.01f);

            // The pit with the rollers, low at the front.
            b.Box(green, new Vector3(0f, 1.22f, -0.55f), new Vector3(1.62f + 2f * Wider, 0.6f, 0.12f), 0.04f)
                .Box(green, new Vector3(0f, 1.02f, 0.55f), new Vector3(1.62f + 2f * Wider, 0.16f, 0.12f), 0.04f)
                .Box(brass, new Vector3(0f, 1.11f, 0.55f), new Vector3(1.66f + 2f * Wider, 0.05f, 0.16f), 0.022f);
            foreach (float side in new[] { -1f, 1f })
            {
                b.Box(green, new Vector3(side * (0.75f + Wider), 1.22f, 0f), new Vector3(0.12f, 0.6f, 1.22f), 0.04f);
                b.Box(brass, new Vector3(side * (0.87f + Wider), 1.68f, -0.04f), new Vector3(0.05f, 0.5f, 1.34f), 0.022f, Quaternion.Euler(0f, 0f, side * -28f));
                MachineParts.AddCandyPost(b, red, snow, brass, new Vector3(side * (0.83f + Wider), 0.14f, 0.63f), 0.042f, 0.76f);

                // A pipe on every side.
                b.Tube(brass, 0.04f, false, MachineParts.Bend(0.1f, new Vector3(side * (0.76f + Wider), 0.36f, -0.2f), new Vector3(side * (0.95f + Wider), 0.36f, -0.2f),
                    new Vector3(side * (0.95f + Wider), 1.2f, -0.2f), new Vector3(side * (0.76f + Wider), 1.2f, -0.2f)));
                foreach (float y in new[] { 0.36f, 1.2f })
                {
                    b.Turned(dark, new Vector3(side * (0.79f + Wider), y, -0.2f), Quaternion.Euler(0f, 0f, side * -90f), 20, new Vector2(0.075f, 0f),
                        new Vector2(0.075f, 0.025f), new Vector2(0.06f, 0.04f), new Vector2(0.03f, 0.04f));
                }

                for (int i = 0; i < 4; i++)
                {
                    b.Turned(brass, new Vector3(side * (0.8f + Wider), 0.3f + i * 0.14f, 0.3f), Quaternion.Euler(0f, 0f, side * -90f), 12,
                        new Vector2(0.026f, 0f), new Vector2(0.02f, 0.014f), new Vector2(0f, 0.02f));
                }
            }

            // The funnel with a round rim, open towards the player.
            b.Box(brass, new Vector3(0f, 1.68f, -0.67f), new Vector3(1.9f + 2f * Wider, 0.5f, 0.05f), 0.022f, Quaternion.Euler(-28f, 0f, 0f));
            b.Tube(red, 0.045f, false, MachineParts.Bend(0.2f, new Vector3(0.987f + Wider, 1.9f, 0.62f), new Vector3(0.987f + Wider, 1.9f, -0.787f),
                new Vector3(-0.987f - Wider, 1.9f, -0.787f), new Vector3(-0.987f - Wider, 1.9f, 0.62f)));
            foreach (float side in new[] { -1f, 1f })
                b.Turned(brass, new Vector3(side * (0.987f + Wider), 1.9f, 0.62f), Quaternion.identity, 20, Ball(0.065f));
            MachineParts.AddSnowEdge(b, snow, new Vector3(0f, 1.935f, -0.755f), 0.8f + Wider);

            MachineParts.AddSign(b, SignPlace, brass, green, snow);
            MachineParts.AddSignBulbs(b, SignPlace, bulbs, 0, 1);

            // The chimney and the foot of the lamp.
            b.Turned(dark, new Vector3(ChimneyPlace.x, 0.9f, ChimneyPlace.z), Quaternion.identity, 28, new Vector2(0f, 0f), new Vector2(0.08f, 0f),
                new Vector2(0.08f, 1.38f), new Vector2(0.12f, 1.48f), new Vector2(0.12f, 1.52f), new Vector2(0.07f, 1.52f), new Vector2(0.06f, 1.4f));
            foreach (float y in new[] { 1.2f, 2f, 2.22f })
            {
                b.Turned(brass, new Vector3(ChimneyPlace.x, y, ChimneyPlace.z), Quaternion.identity, 28, new Vector2(0.08f, 0f), new Vector2(0.102f, 0.01f),
                    new Vector2(0.102f, 0.035f), new Vector2(0.08f, 0.045f));
            }

            // Comes out of the back of the case.
            b.Tube(dark, 0.07f, false, MachineParts.Bend(0.1f, new Vector3(ChimneyPlace.x, 0.6f, -0.55f), new Vector3(ChimneyPlace.x, 0.6f, ChimneyPlace.z),
                new Vector3(ChimneyPlace.x, 1f, ChimneyPlace.z)));
            b.Turned(brass, LampPlace - Vector3.up * 0.14f, Quaternion.identity, 24, new Vector2(0f, 0f), new Vector2(0.09f, 0f), new Vector2(0.09f, 0.03f),
                new Vector2(0.045f, 0.06f), new Vector2(0.045f, 0.11f), new Vector2(0.075f, 0.13f), new Vector2(0.075f, 0.15f), new Vector2(0f, 0.15f));

            // The panel with the counter, and below it the golden tray for the lamps of the bar.
            b.Box(brass, new Vector3(0f, 0.52f, 0.6f), new Vector3(1.62f, 0.62f, 0.07f), 0.03f)
                .Box(dark, new Vector3(0f, 0.52f, 0.615f), new Vector3(1.54f, 0.54f, 0.07f), 0.025f)
                .Box(brass, BarPlace, new Vector3(1.46f, 0.21f, 0.05f), 0.024f)
                .Box(dark, BarPlace + Vector3.forward * 0.01f, new Vector3(1.4f, 0.15f, 0.05f), 0.02f);

            // A row of bulbs on the front edge.
            const int Bulbs = 13;
            for (int i = 0; i < Bulbs; i++)
                MachineParts.AddBulb(b, bulbs, new Vector3(Mathf.Lerp(-0.75f - Wider, 0.75f + Wider, i / (Bulbs - 1f)), 1.02f, 0.61f));
            return b;
        }

        /// <summary>Striped like a candy cane, with teeth. Turns around its X axis.</summary>
        private static ModelBuilder CreateRoller(Material red, Material white, Material steel, Material brass)
        {
            Quaternion lying = Quaternion.Euler(0f, 0f, 90f);
            var b = new ModelBuilder();
            b.CandyPole(red, white, new Vector3(0.67f + Wider, 0f, 0f), lying, 0.14f, 1.34f + 2f * Wider, 36);
            foreach (float x in new[] { 0.685f + Wider, -0.625f - Wider })
            {
                b.Turned(brass, new Vector3(x, 0f, 0f), lying, 28, new Vector2(0f, 0f), new Vector2(0.15f, 0f), new Vector2(0.165f, 0.015f),
                    new Vector2(0.165f, 0.045f), new Vector2(0.15f, 0.06f), new Vector2(0f, 0.06f));
            }

            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Quaternion turn = Quaternion.Euler(i * 40f + j * 120f, 0f, 0f);
                    b.Turned(steel, turn * new Vector3(-0.56f - Wider + i * 0.14f, 0.13f, 0f), turn, 8, new Vector2(0.034f, 0f), new Vector2(0.03f, 0.03f),
                        new Vector2(0.008f, 0.08f), new Vector2(0f, 0.083f));
                }
            }

            return b;
        }

        /// <summary>Lamps like candies that light up one after the other, from the left of the player.</summary>
        private static Object[] CreateBar(Transform body)
        {
            const float Step = 0.113f;
            Material glass = GetOrCreateMaterial("Grinder_Bar", "Universal Render Pipeline/Lit", m =>
            {
                m.SetFloat("_Smoothness", 0.75f);
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            });
            EnsureGlow(glass);
            var parts = new Object[BarParts];
            Mesh mesh = null;
            for (int i = 0; i < BarParts; i++)
            {
                Vector3 place = BarPlace + new Vector3(((BarParts - 1) / 2f - i) * Step, 0f, 0.035f);
                Renderer part = AddMesh(body, "Bar_" + i, place, i == 0 ? new ModelBuilder().Box(glass, Vector3.zero, new Vector3(0.1f, 0.125f, 0.05f), 0.024f) : null);
                var filter = part.GetComponent<MeshFilter>();
                if (i == 0)
                    mesh = filter.sharedMesh;
                filter.sharedMesh = mesh;
                part.sharedMaterial = glass;
                parts[i] = part;
            }

            return parts;
        }

        /// <summary>
        /// The emission keyword of the lit material did not survive the imports, and the lamps never lit up: they
        /// are unlit now, and their color is their light.
        /// </summary>
        [MenuItem("Noel/Setup/Fix Grinder Bar Glow")]
        public static void EnsureBarGlow() => EnsureGlow(AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Grinder_Bar.mat"));

        internal static void EnsureGlow(Material material)
        {
            material.shader = Shader.Find("Universal Render Pipeline/Unlit");
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
        }

        internal static Vector2[] Ball(float radius)
        {
            var profile = new Vector2[13];
            for (int i = 0; i < profile.Length; i++)
            {
                float angle = Mathf.PI * (i / (profile.Length - 1f) - 0.5f);
                profile[i] = new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
            }

            return profile;
        }

        private static Renderer AddMesh(Transform parent, string name, Vector3 position, ModelBuilder model) =>
            ModelBuilder.AddTo(parent, name, position, $"{ModelBuilder.MachineFolder}/Grinder_{name}.asset", model);

        internal static TMP_Text AddLabel(Transform parent, string name, Vector3 position, float fontSize, Color color)
        {
            var label = AddGroup(parent, name, position).gameObject.AddComponent<TextMeshPro>();
            label.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            label.rectTransform.sizeDelta = new Vector2(1.1f, 0.3f);
            UiTheme.SetFont(label, UiTheme.TextFont, false);
            label.fontSize = fontSize;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            return label;
        }

        private static (ParticleSystem, ParticleSystem, ParticleSystem) CreateEffects(Transform parent)
        {
            Material paper = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/GiftParticle.mat");
            Material puff = GetOrCreateMaterial("Grinder_Steam", "Universal Render Pipeline/Particles/Unlit", m =>
            {
                m.SetColor("_BaseColor", new Color(1f, 0.97f, 0.93f, 0.35f));
                m.SetTexture("_BaseMap", AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd"));
                ChristmasPack.MakeTransparent(m, UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            });
            var spark = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Golden_Spark.mat");

            var steam = AddGroup(parent, "Steam", ChimneyPlace).gameObject.AddComponent<ParticleSystem>();
            steam.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            ParticleSystem.MainModule main = steam.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 80;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 1.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.9f, 1.6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
            ParticleSystem.EmissionModule emission = steam.emission;
            emission.rateOverTime = 24f;
            ParticleSystem.ShapeModule shape = steam.shape;
            shape.angle = 12f;
            shape.radius = 0.06f;
            ParticleSystem.SizeOverLifetimeModule grow = steam.sizeOverLifetime;
            grow.enabled = true;
            grow.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.4f, 1f, 1.6f));
            ParticleSystem.ColorOverLifetimeModule fade = steam.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;
            steam.GetComponent<ParticleSystemRenderer>().sharedMaterial = puff;

            ParticleSystem scraps = CreateParticles(parent, "Scraps", paper, new Vector3(0.05f, 0.07f, 1f), 3.4f, 1f);
            scraps.transform.localPosition = new Vector3(0f, 1.3f, 0f);
            main = scraps.main;
            main.loop = true;
            main.gravityModifier = 0.9f;
            main.startColor = JuiceSetup.ConfettiColors();
            emission = scraps.emission;
            emission.enabled = true;
            emission.rateOverTime = 45f;
            shape = scraps.shape;
            shape.radius = 0.7f;

            ParticleSystem joy = CreateParticles(parent, "JoyBurst", spark != null ? spark : paper, new Vector3(0.09f, 0.09f, 1f), 6.5f, 1.6f);
            joy.transform.localPosition = new Vector3(0f, 1.4f, 0.2f);
            main = joy.main;
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.8f, 0.25f), new Color(1f, 0.95f, 0.7f));
            main.gravityModifier = 0.6f;
            return (steam, scraps, joy);
        }
    }
}
