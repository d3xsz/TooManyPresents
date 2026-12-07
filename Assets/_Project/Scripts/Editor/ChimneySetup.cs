using System.IO;
using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Noel.Editor.SetupUtility;
using static Noel.Editor.UiSetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Builds everything between two floors: the hatch under the pile, the chimney to fall through, its
    /// mouth in the ceiling, the looks of the floors, and the effects of blasts and golden toys.
    /// Existing prefabs are kept; delete one to rebuild it, and run Connect Scene afterwards.
    /// </summary>
    public static class ChimneySetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string ChimneyPath = "Assets/_Project/Prefabs/Chimney.prefab";
        private const string MagicPath = "Assets/_Project/Prefabs/Magic.prefab";
        private const string BricksPath = "Assets/_Project/Art/Bricks.png";
        private const string Lit = "Universal Render Pipeline/Lit";
        private const string Unlit = "Universal Render Pipeline/Unlit";
        private const string Particles = "Universal Render Pipeline/Particles/Unlit";

        private const float HatchSize = 1.6f;
        private const float ShaftWidth = 2.4f;
        private const float ShaftDepth = 64f;

        // In front of the back wall, above the place where the game starts.
        private static readonly Vector3 MouthPosition = new Vector3(0f, FactorySetup.HallHeight, -13.1f);
        private static readonly Vector3 ShaftPosition = new Vector3(0f, -100f, 0f);

        private static readonly (string Key, string Text)[] Texts =
        {
            ("floor.1.name", "Çatı Katı"),
            ("floor.2.name", "Oyuncak Atölyesi"),
            ("floor.3.name", "Buz Mahzeni"),
            ("floor.4.name", "Kazan Dairesi"),
            ("floor.5.name", "Zemin Kat"),
            ("floor.number", "Kat {0} / {1}"),
            ("floor.label", "Kat {0}/{1}: {2}"),
            ("hatch.unlocked", "Baca kapağının kilidi açıldı! Hediyelerin en altında, tam ortada."),
            ("hatch.locked", "Baca kapağı kilitli: {0} hediye daha açmalısın"),
            ("hatch.covered", "Kapağın üstü dolu: önce üstündeki hediyeleri al"),
            ("hint.hatch", "Tıkla, bacadan aşağı atla!"),
            ("toy.golden", "Altın {0}!"),
            ("blast.popup", "PATLAMA! +{0} hediye")
        };

        [MenuItem("Noel/Setup/Build Chimney")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            TextTable texts = GetOrCreateTexts(Texts);
            Place(scene, GetOrCreatePrefab(ChimneyPath, () => CreateChimney(texts)), Vector3.zero);
            Place(scene, GetOrCreatePrefab(MagicPath, CreateMagic), Vector3.zero);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static GameObject CreateChimney(TextTable texts)
        {
            Material brick = Brick("Chimney_Brick", new Color(0.62f, 0.30f, 0.23f), new Vector2(1f, 1f));
            Material shaftBrick = Brick("Chimney_Shaft", new Color(0.46f, 0.24f, 0.19f), new Vector2(ShaftWidth / 2f, ShaftDepth / 2f));
            Material black = GetOrCreateMaterial("Chimney_Dark", Unlit, m => m.SetColor("_BaseColor", new Color(0.01f, 0.008f, 0.006f)));
            Material wood = HallSetup.Wood("Chimney_Lid", new Color(0.40f, 0.25f, 0.16f));
            Material iron = GetOrCreateMaterial("Chimney_Iron", Lit, m =>
            {
                m.SetColor("_BaseColor", new Color(0.16f, 0.16f, 0.18f));
                m.SetFloat("_Smoothness", 0.5f);
                m.SetFloat("_Metallic", 0.5f);
            });

            var root = new GameObject();
            Transform hatch = CreateHatch(root.transform, brick, black, wood, iron);
            Transform shaft = CreateShaft(root.transform, shaftBrick, brick, iron);
            Transform mouth = CreateMouth(root.transform, brick, black);
            CreateTheme(root.transform, wood, iron);
            CreateHud(root.transform, texts);
            CreateFall(root.transform, texts, hatch, shaft, mouth);
            return root;
        }

        private static Transform CreateHatch(Transform parent, Material brick, Material black, Material wood, Material iron)
        {
            Transform hatch = GiftSetup.AddGroup(parent, "Hatch", Vector3.zero);
            var collider = hatch.gameObject.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.05f, 0f);
            collider.size = new Vector3(HatchSize + 0.5f, 0.1f, HatchSize + 0.5f);
            var logic = hatch.gameObject.AddComponent<ChimneyHatch>();

            AddFrame(hatch, Vector3.up * 0.05f, HatchSize, 0.25f, 0.1f, brick);
            AddPart(hatch, "Hole", new Vector3(0f, 0.01f, 0f), new Vector3(HatchSize, 0.02f, HatchSize), black);

            Transform hinge = GiftSetup.AddGroup(hatch, "LidHinge", new Vector3(0f, 0.07f, -HatchSize / 2f));
            const int planks = 5;
            const float plank = HatchSize / planks;
            for (int i = 0; i < planks; i++)
            {
                AddPart(hinge, "Plank_" + i, new Vector3((i - (planks - 1) / 2f) * plank, 0f, HatchSize / 2f),
                    new Vector3(plank - 0.015f, 0.05f, HatchSize), wood);
            }

            AddPart(hinge, "Strap_Back", new Vector3(0f, 0.03f, 0.35f), new Vector3(HatchSize, 0.02f, 0.1f), iron);
            AddPart(hinge, "Strap_Front", new Vector3(0f, 0.03f, HatchSize - 0.35f), new Vector3(HatchSize, 0.02f, 0.1f), iron);
            AddPart(hinge, "Handle", new Vector3(0f, 0.055f, HatchSize - 0.15f), new Vector3(0.36f, 0.03f, 0.05f), iron);

            Light glow = AddLight(hatch, "Glow", new Vector3(0f, 0.45f, 0f), new Color(1f, 0.68f, 0.3f), 0f, 7f);
            ParticleSystem sparks = CreateSparks(hatch);
            AudioSource audio = PileSetup.AddSound(hatch, "Audio", null, 0.9f);
            SetReferences(hatch.gameObject.AddComponent<ChimneyHatchView>(),
                ("_hatch", logic), ("_lidHinge", hinge), ("_glow", glow), ("_sparks", sparks), ("_audio", audio),
                ("_unlockClip", GameAudio.Load("StarJingle")), ("_refuseClip", GameAudio.Load("Clonk")),
                ("_openClip", GameAudio.Load("DoorOpens")));
            return hatch;
        }

        /// <summary>Warm sparks that climb out of the gaps, so the hatch can be found.</summary>
        private static ParticleSystem CreateSparks(Transform parent)
        {
            ParticleSystem system = CreateGlitter(parent, "HatchSparks", new Color(2.2f, 1.3f, 0.4f), 60, 0.035f);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.2f, 2.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.3f);
            main.gravityModifier = -0.02f;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = true;
            emission.rateOverTime = 18f;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.scale = new Vector3(HatchSize, HatchSize, 0.05f);
            return system;
        }

        private static Transform CreateShaft(Transform parent, Material wall, Material ledge, Material iron)
        {
            Transform shaft = GiftSetup.AddGroup(parent, "Shaft", ShaftPosition);
            Transform model = GiftSetup.AddGroup(shaft, "Model", Vector3.zero);
            const float offset = ShaftWidth / 2f + 0.1f;
            const float middle = 4f - ShaftDepth / 2f;
            for (int i = 0; i < 4; i++)
            {
                Transform side = GiftSetup.AddGroup(model, "Side_" + i, new Vector3(0f, middle, 0f));
                side.localRotation = Quaternion.Euler(0f, i * 90f, 0f);
                AddPart(side, "Wall", new Vector3(0f, 0f, offset), new Vector3(ShaftWidth + 0.4f, ShaftDepth, 0.2f), wall);
            }

            for (int i = 0; i < 12; i++)
                AddFrame(model, Vector3.down * (i * 5f), ShaftWidth - 0.24f, 0.12f, 0.14f, ledge);

            Material lantern = GetOrCreateMaterial("Chimney_Lantern", Unlit, m => m.SetColor("_BaseColor", new Color(2.6f, 1.7f, 0.7f)));
            for (int i = 0; i < 6; i++)
            {
                float x = (i % 2 == 0 ? 1f : -1f) * (ShaftWidth / 2f - 0.14f);
                var position = new Vector3(x, -4f - i * 9f, 0f);
                AddPart(model, "Lantern_" + i, position, new Vector3(0.14f, 0.24f, 0.14f), lantern);
                AddPart(model, "LanternTop_" + i, position + Vector3.up * 0.15f, new Vector3(0.2f, 0.05f, 0.2f), iron);
                AddLight(model, "LanternLight_" + i, new Vector3(x * 0.6f, position.y, 0f), new Color(1f, 0.66f, 0.32f), 9f, 9f);
            }

            Material light = GetOrCreateMaterial("Chimney_Light", Unlit, m => m.SetColor("_BaseColor", new Color(2.4f, 1.8f, 1f)));
            AddPart(model, "Bottom", new Vector3(0f, 3.9f - ShaftDepth, 0f), new Vector3(ShaftWidth, 0.1f, ShaftWidth), light);
            return shaft;
        }

        private static Transform CreateMouth(Transform parent, Material brick, Material black)
        {
            Transform mouth = GiftSetup.AddGroup(parent, "Mouth", MouthPosition);
            AddFrame(mouth, Vector3.down * 0.3f, 1.3f, 0.24f, 0.6f, brick);
            AddPart(mouth, "Dark", Vector3.down * 0.02f, new Vector3(1.3f, 0.03f, 1.3f), black);
            return mouth;
        }

        private static void CreateTheme(Transform parent, Material wood, Material iron)
        {
            Transform theme = GiftSetup.AddGroup(parent, "Theme", Vector3.zero);
            Transform barricade = GiftSetup.AddGroup(theme, "Barricade", new Vector3(0f, 0f, FactorySetup.HallLength / 2f - 0.5f));
            float[] heights = { 1.3f, 2.5f, 3.7f, 4.9f };
            float[] angles = { 4f, -6f, 5f, -3f };
            for (int i = 0; i < heights.Length; i++)
            {
                Transform plank = AddPart(barricade, "Plank_" + i, new Vector3(0f, heights[i], -0.06f * (i % 2)),
                    new Vector3(FactorySetup.DoorWidth + 0.9f, 0.36f, 0.08f), wood);
                plank.localRotation = Quaternion.Euler(0f, 0f, angles[i]);
                for (int side = -1; side <= 1; side += 2)
                    AddPart(plank, "Nail", new Vector3(side * 0.465f, 0f, -0.6f), new Vector3(0.012f, 0.22f, 0.4f), iron);
            }

            var look = theme.gameObject.AddComponent<HallTheme>();
            SetReferences(look, ("_barricade", barricade.gameObject));
            var serialized = new SerializedObject(look);
            Material Hall(string name) => AssetDatabase.LoadAssetAtPath<Material>($"Assets/_Project/Materials/Hall_{name}.mat");
            SetLook(serialized.FindProperty("_original"), Hall("Wallpaper"), Hall("Floor"), Hall("Ceiling"), Hall("Panel"), Color.white, Color.white);

            SerializedProperty looks = serialized.FindProperty("_looks");
            looks.arraySize = 5;
            SetLook(looks.GetArrayElementAtIndex(0),
                HallSetup.Wood("Attic_Wall", new Color(0.66f, 0.50f, 0.36f)), HallSetup.Wood("Attic_Floor", new Color(0.50f, 0.36f, 0.26f)),
                HallSetup.Wood("Attic_Ceiling", new Color(0.38f, 0.27f, 0.20f)), HallSetup.Wood("Attic_Panel", new Color(0.46f, 0.31f, 0.21f)),
                new Color(1f, 0.95f, 0.86f), new Color(0.95f, 0.97f, 1.05f));
            SetLook(looks.GetArrayElementAtIndex(1),
                HallSetup.Wood("Workshop_Wall", new Color(0.36f, 0.58f, 0.42f)), HallSetup.Wood("Workshop_Floor", new Color(0.84f, 0.66f, 0.42f)),
                HallSetup.Wood("Workshop_Ceiling", new Color(0.62f, 0.44f, 0.28f)), HallSetup.Wood("Workshop_Panel", new Color(0.68f, 0.17f, 0.15f)),
                new Color(1f, 0.98f, 0.92f), new Color(1.05f, 1.05f, 0.98f));
            SetLook(looks.GetArrayElementAtIndex(2),
                Brick("Ice_Wall", new Color(0.66f, 0.83f, 0.96f), Vector2.one * 2f), Brick("Ice_Floor", new Color(0.52f, 0.68f, 0.82f), Vector2.one),
                Brick("Ice_Ceiling", new Color(0.36f, 0.50f, 0.66f), Vector2.one), HallSetup.Wood("Ice_Panel", new Color(0.36f, 0.56f, 0.76f)),
                new Color(0.72f, 0.88f, 1.15f), new Color(0.85f, 1.05f, 1.3f));
            SetLook(looks.GetArrayElementAtIndex(3),
                Brick("Boiler_Wall", new Color(0.56f, 0.25f, 0.19f), Vector2.one * 2f), Brick("Boiler_Floor", new Color(0.36f, 0.30f, 0.28f), Vector2.one),
                Brick("Boiler_Ceiling", new Color(0.26f, 0.20f, 0.19f), Vector2.one), HallSetup.Wood("Boiler_Panel", new Color(0.30f, 0.25f, 0.24f)),
                new Color(1.15f, 0.86f, 0.62f), new Color(1.15f, 0.88f, 0.78f));
            SetLook(looks.GetArrayElementAtIndex(4), Hall("Wallpaper"), Hall("Floor"), Hall("Ceiling"), Hall("Panel"), Color.white, Color.white);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetLook(SerializedProperty look, Material wall, Material floor, Material ceiling, Material panel,
            Color lamp, Color ambient)
        {
            look.FindPropertyRelative("Wall").objectReferenceValue = wall;
            look.FindPropertyRelative("Floor").objectReferenceValue = floor;
            look.FindPropertyRelative("Ceiling").objectReferenceValue = ceiling;
            look.FindPropertyRelative("Panel").objectReferenceValue = panel;
            look.FindPropertyRelative("Lamp").colorValue = lamp;
            look.FindPropertyRelative("Ambient").colorValue = ambient;
        }

        private static void CreateHud(Transform parent, TextTable texts)
        {
            var root = new GameObject("FloorHud", typeof(RectTransform));
            root.transform.SetParent(parent, false);
            AddCanvas(root, 1);

            // Below the hint for the upgrades.
            RectTransform panel = AddPanel(root.transform, "Floor", new Vector2(0f, 1f), new Vector2(32f, -232f), new Vector2(380f, 52f));
            TMP_Text floor = AddLine(panel, "Label", 6f, 40f, 24f, Cream, TextAlignmentOptions.Left);

            var top = new Vector2(0.5f, 1f);
            RectTransform messageRect = AddRect(root.transform, "Message", top, top, new Vector2(0f, -250f), new Vector2(1700f, 60f));
            TMP_Text message = AddText(messageRect, 38f, Gold, TextAlignmentOptions.Center);
            SetReferences(root.AddComponent<FloorHud>(),
                ("_texts", texts), ("_floor", floor), ("_message", message), ("_punch", AddPunch(message)));
        }

        private static void CreateFall(Transform parent, TextTable texts, Transform hatch, Transform shaft, Transform mouth)
        {
            var root = new GameObject("Fall", typeof(RectTransform));
            root.transform.SetParent(parent, false);
            AddCanvas(root, 90);
            Image cover = AddImage(AddRect(root.transform, "Cover", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), null, Color.clear);

            RectTransform title = AddRect(root.transform, "Title", Center, Center, new Vector2(0f, 120f), new Vector2(1600f, 240f));
            var group = title.gameObject.AddComponent<CanvasGroup>();
            TMP_Text number = AddLine(title, "Number", 0f, 60f, 44f, Gold, TextAlignmentOptions.Center);
            TMP_Text name = AddLine(title, "Name", 64f, 140f, 104f, Cream, TextAlignmentOptions.Center);

            AudioSource wind = AddFlatSound(root.transform, "Wind", GameAudio.Load("Wind"), 0f);
            wind.loop = true;
            AudioSource thump = AddFlatSound(root.transform, "Thump", GameAudio.Load("Landing"), 0.9f);
            SetReferences(root.AddComponent<ChimneyFall>(),
                ("_hatch", hatch), ("_shaft", shaft), ("_shaftModel", shaft.Find("Model").gameObject), ("_wind", wind),
                ("_mouth", mouth), ("_soot", CreateSoot(parent)), ("_thump", thump), ("_texts", texts), ("_cover", cover),
                ("_title", group), ("_number", number), ("_name", name));
        }

        private static ParticleSystem CreateSoot(Transform parent)
        {
            Material material = GetOrCreateMaterial("Chimney_Soot", Particles, m =>
            {
                m.SetTexture("_BaseMap", AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd"));
                m.SetColor("_BaseColor", new Color(0.10f, 0.09f, 0.09f, 0.55f));
                ChristmasPack.MakeTransparent(m, BlendMode.OneMinusSrcAlpha);
            });

            var system = GiftSetup.AddGroup(parent, "Soot", Vector3.zero).gameObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.5f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 100;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 3f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.8f);
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 60) });
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.4f;
            shape.rotation = new Vector3(90f, 0f, 0f);
            ParticleSystem.LimitVelocityOverLifetimeModule drag = system.limitVelocityOverLifetime;
            drag.enabled = true;
            drag.drag = 2f;
            FadeOut(system);
            system.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            return system;
        }

        private static GameObject CreateMagic()
        {
            var root = new GameObject();
            ParticleSystem sparks = CreateGlitter(root.transform, "BlastSparks", new Color(2.6f, 1.2f, 0.35f), 400, 0.09f);
            ParticleSystem.MainModule main = sparks.main;
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 7f);
            main.gravityModifier = 0.5f;

            // This one is right in front of the eyes.
            ParticleSystem glitter = CreateGlitter(root.transform, "GoldenGlitter", new Color(2.4f, 1.7f, 0.5f), 120, 0.012f);
            main = glitter.main;
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.9f);
            main.gravityModifier = 0.06f;
            ParticleSystem.ShapeModule shape = glitter.shape;
            shape.radius = 0.04f;

            Light flash = AddLight(root.transform, "Flash", Vector3.zero, new Color(1f, 0.62f, 0.25f), 0f, 8f);
            AudioSource boom = PileSetup.AddSound(root.transform, "Boom", null, 0.8f);
            AudioSource gold = AddFlatSound(root.transform, "Gold", null, 0.7f);
            SetReferences(root.AddComponent<MagicFeedback>(),
                ("_sparks", sparks), ("_glitter", glitter), ("_flash", flash),
                ("_boomAudio", boom), ("_boomClip", GameAudio.Load("Boom")),
                ("_goldAudio", gold), ("_goldClip", GameAudio.Load("GoldenToy")));
            return root;
        }

        /// <summary>Glowing dots; scripts decide when they come unless the emission is switched on.</summary>
        private static ParticleSystem CreateGlitter(Transform parent, string name, Color color, int most, float size)
        {
            Material material = GetOrCreateMaterial("Magic_" + name, Particles, m =>
            {
                m.SetTexture("_BaseMap", AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd"));
                m.SetColor("_BaseColor", color);
                ChristmasPack.MakeTransparent(m, BlendMode.One);
            });

            var system = GiftSetup.AddGroup(parent, name, Vector3.zero).gameObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = most;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 1f);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size * 1.5f);
            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;
            FadeOut(system);
            system.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            return system;
        }

        private static void FadeOut(ParticleSystem system)
        {
            ParticleSystem.SizeOverLifetimeModule shrink = system.sizeOverLifetime;
            shrink.enabled = true;
            shrink.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f)));
        }

        /// <summary>Four bars around a square hole.</summary>
        private static void AddFrame(Transform parent, Vector3 center, float inner, float width, float height, Material material)
        {
            float offset = (inner + width) / 2f;
            float length = inner + 2f * width;
            AddPart(parent, "Rim_Left", center + Vector3.left * offset, new Vector3(width, height, length), material);
            AddPart(parent, "Rim_Right", center + Vector3.right * offset, new Vector3(width, height, length), material);
            AddPart(parent, "Rim_Back", center + Vector3.back * offset, new Vector3(inner, height, width), material);
            AddPart(parent, "Rim_Front", center + Vector3.forward * offset, new Vector3(inner, height, width), material);
        }

        private static Transform AddPart(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            Renderer part = GiftSetup.AddPart(parent, name, position, size, material);
            part.shadowCastingMode = ShadowCastingMode.Off;
            return part.transform;
        }

        private static Light AddLight(Transform parent, string name, Vector3 position, Color color, float intensity, float range)
        {
            var light = GiftSetup.AddGroup(parent, name, position).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            return light;
        }

        /// <summary>A sound that is in the head of the player, not at a place.</summary>
        internal static AudioSource AddFlatSound(Transform parent, string name, AudioClip clip, float volume)
        {
            AudioSource source = PileSetup.AddSound(parent, name, clip, volume);
            source.spatialBlend = 0f;
            return source;
        }

        private static Material Brick(string name, Color tint, Vector2 tiling) =>
            GetOrCreateMaterial(name, Lit, m =>
            {
                m.SetTexture("_BaseMap", GetOrCreateBricks());
                m.SetTextureScale("_BaseMap", tiling);
                m.SetColor("_BaseColor", tint);
                m.SetFloat("_Smoothness", 0.15f);
            });

        /// <summary>Eight rows of four bricks in light grey; every material tints them.</summary>
        private static Texture2D GetOrCreateBricks()
        {
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(BricksPath);
            if (existing != null)
                return existing;

            const int size = 512;
            const int rowHeight = size / 8;
            const int brickWidth = size / 4;
            const int joint = 4;
            var random = new System.Random(9);
            var shades = new float[32];
            for (int i = 0; i < shades.Length; i++)
                shades[i] = 0.72f + (float)random.NextDouble() * 0.26f;

            var texture = new Texture2D(size, size, TextureFormat.RGB24, false);
            for (int y = 0; y < size; y++)
            {
                int row = y / rowHeight;
                for (int x = 0; x < size; x++)
                {
                    int shifted = (x + row % 2 * brickWidth / 2) % size;
                    bool isJoint = y % rowHeight < joint || shifted % brickWidth < joint;
                    float shade = isJoint ? 0.42f : shades[row * 4 + shifted / brickWidth];
                    shade *= 0.9f + 0.1f * Mathf.PerlinNoise(x * 0.12f, y * 0.12f);
                    texture.SetPixel(x, y, new Color(shade, shade, shade));
                }
            }

            File.WriteAllBytes(BricksPath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(BricksPath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(BricksPath);
            importer.anisoLevel = 8;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(BricksPath);
        }
    }
}
