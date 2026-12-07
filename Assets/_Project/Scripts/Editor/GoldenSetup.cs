using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Noel.Editor.SetupUtility;
using static Noel.Editor.UiSetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Builds the Golden Gift with its signs, the ribbon counter and the play time, and places them
    /// in the Factory scene. Anything that already exists is kept; delete an asset to rebuild it.
    /// </summary>
    public static class GoldenSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string ConfigPath = "Assets/_Project/Data/GoldenGiftConfig.asset";
        private const string SystemsPath = "Assets/_Project/Prefabs/GameSystems.prefab";
        private const string GiftPath = "Assets/_Project/Prefabs/GoldenGift.prefab";
        private const string HudPath = "Assets/_Project/Prefabs/GoldenHud.prefab";

        private static readonly (string Key, string Text)[] Texts =
        {
            ("golden.ribbons", "Altın Kurdele  {0} / {1}"),
            ("golden.ribbon_found", "Bir parça altın kurdele! Yığının içindeki parıltı güçleniyor."),
            ("golden.appeared", "Yığının tepesinde altın bir şey var!")
        };

        [MenuItem("Noel/Setup/Build Golden Gift")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            TextTable texts = GetOrCreateTexts(Texts);
            AddPlayTimeToSystems();
            Place(scene, GetOrCreatePrefab(GiftPath, CreateGoldenGift), Vector3.zero);
            Place(scene, GetOrCreatePrefab(HudPath, () => CreateHud(texts)), Vector3.zero);

            var golden = FindInScene<GoldenGiftController>(scene);
            SetReferences(golden, ("_pile", FindInScene<GiftPile>(scene)));
            SetReferences(FindInScene<GameBootstrap>(scene), ("_golden", golden));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        /// <summary>Builds the gift anew over its old prefab, then connects the scene again.</summary>
        [MenuItem("Noel/Setup/Rebuild Golden Gift")]
        public static void Rebuild()
        {
            GameObject root = CreateGoldenGift();
            var effects = MixerSetup.FindGroup(MixerSetup.GetOrCreate(), "Sfx");
            foreach (AudioSource sound in root.GetComponentsInChildren<AudioSource>(true))
            {
                if (sound.outputAudioMixerGroup == null)
                    sound.outputAudioMixerGroup = effects;
            }

            PrefabUtility.SaveAsPrefabAsset(root, GiftPath);
            Object.DestroyImmediate(root);

            // The opening shakes the view hard.
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            var feel = FindInScene<CameraFeel>(scene);
            var source = PrefabUtility.GetCorrespondingObjectFromSource(feel);
            var shake = new SerializedObject(source != null ? source : feel);
            shake.FindProperty("_goldenOpenShake").floatValue = 0.14f;
            shake.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        private static void AddPlayTimeToSystems()
        {
            using var systems = new PrefabUtility.EditPrefabContentsScope(SystemsPath);
            GameObject root = systems.prefabContentsRoot;
            if (!root.TryGetComponent(out PlayTime playTime))
                playTime = root.AddComponent<PlayTime>();
            SetReferences(root.GetComponent<GameBootstrap>(), ("_playTime", playTime));
        }

        private static GameObject CreateGoldenGift()
        {
            var config = AssetDatabase.LoadAssetAtPath<GoldenGiftConfig>(ConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<GoldenGiftConfig>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }

            Material gold = GetOrCreateMaterial("Golden_Wrap", "Universal Render Pipeline/Lit", m =>
            {
                m.SetColor("_BaseColor", new Color(1f, 0.72f, 0.18f));
                m.SetFloat("_Smoothness", 0.7f);
                m.SetFloat("_Metallic", 0.3f);
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                m.SetColor("_EmissionColor", new Color(0.45f, 0.27f, 0.04f));
            });
            Material spark = GetOrCreateMaterial("Golden_Spark", "Universal Render Pipeline/Particles/Unlit",
                m => m.SetColor("_BaseColor", new Color(2.2f, 1.5f, 0.45f)));

            var root = new GameObject();

            // The gift: a 60 cm box standing on the surface.
            Transform giftRoot = AddGroup(root.transform, "Gift");
            var collider = giftRoot.gameObject.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.32f, 0f);
            collider.size = new Vector3(0.62f, 0.64f, 0.62f);
            var gift = giftRoot.gameObject.AddComponent<GoldenGift>();
            SetReferences(gift, ("_config", config), ("_collider", collider));

            // Built like every gift box, from its own parts: gold paper over the carton, a red ribbon.
            Transform visual = AddGroup(giftRoot, "Visual");
            Transform box = CopyGiftBox(visual, out Transform[] paper, out Transform[] flaps, out Transform ribbon, out Transform shaft);
            box.localScale = Vector3.one * BoxSize;
            var glow = AddGroup(giftRoot, "Glow").gameObject.AddComponent<Light>();
            glow.transform.localPosition = new Vector3(0f, BoxSize * 0.7f, 0f);
            glow.type = LightType.Point;
            glow.range = 5f;
            glow.color = new Color(1f, 0.8f, 0.4f);
            glow.intensity = 0f;
            glow.shadows = LightShadows.None;

            // The key is not part of the visual, so it does not tremble with the box.
            Transform key = AddGroup(giftRoot, "Key");
            AddPart(key, "Shaft", Vector3.zero, new Vector3(0.05f, 0.4f, 0.05f), gold);
            AddPart(key, "Bit_A", new Vector3(0.07f, -0.16f, 0f), new Vector3(0.1f, 0.05f, 0.05f), gold);
            AddPart(key, "Bit_B", new Vector3(0.06f, -0.07f, 0f), new Vector3(0.08f, 0.05f, 0.05f), gold);
            AddPart(key, "Bow_Left", new Vector3(-0.08f, 0.28f, 0f), new Vector3(0.05f, 0.2f, 0.05f), gold);
            AddPart(key, "Bow_Right", new Vector3(0.08f, 0.28f, 0f), new Vector3(0.05f, 0.2f, 0.05f), gold);
            AddPart(key, "Bow_Top", new Vector3(0f, 0.36f, 0f), new Vector3(0.2f, 0.05f, 0.05f), gold);
            AddPart(key, "Bow_Bottom", new Vector3(0f, 0.2f, 0f), new Vector3(0.2f, 0.05f, 0.05f), gold);
            key.gameObject.SetActive(false);

            var view = giftRoot.gameObject.AddComponent<GoldenGiftView>();
            SetReferences(view, ("_gift", gift), ("_visual", visual), ("_ribbon", ribbon), ("_light", shaft), ("_glow", glow), ("_key", key));
            SetReferenceArray(view, "_paper", paper);
            SetReferenceArray(view, "_flaps", flaps);

            var controller = root.AddComponent<GoldenGiftController>();
            SetReferences(controller, ("_config", config), ("_gift", gift));

            CreateSigns(root.transform, controller, config, spark);
            CreateFeedback(root.transform, spark);
            giftRoot.gameObject.SetActive(false);
            return root;
        }

        private static void CreateSigns(Transform parent, GoldenGiftController controller, GoldenGiftConfig config,
            Material spark)
        {
            Transform signs = AddGroup(parent, "Signs");

            Transform lamp = AddGroup(signs, "Glow");
            lamp.localPosition = new Vector3(0f, 1.2f, 0f);
            var light = lamp.gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.75f, 0.25f);
            light.range = 8f;
            light.shadows = LightShadows.None;

            // Glitter is placed on the surface one by one and floats up from there.
            ParticleSystem glitter = CreateSparks(signs, "Glitter", spark, 2.5f, 0f, -0.04f, 0.05f);
            ParticleSystem.ShapeModule shape = glitter.shape;
            shape.enabled = false;

            var bell = signs.gameObject.AddComponent<AudioSource>();
            bell.playOnAwake = false;
            bell.clip = GameAudio.Load("GoldenBell");
            bell.spatialBlend = 1f;
            bell.rolloffMode = AudioRolloffMode.Linear;
            bell.minDistance = 1.5f;
            bell.maxDistance = 22f;

            SetReferences(signs.gameObject.AddComponent<GoldenSigns>(),
                ("_controller", controller), ("_config", config), ("_light", light), ("_glitter", glitter), ("_bell", bell));
        }

        private static void CreateFeedback(Transform parent, Material spark)
        {
            Transform feedback = AddGroup(parent, "Feedback");
            ParticleSystem sparks = CreateSparks(feedback, "Sparks", spark, 1.4f, 4f, 0.35f, 0.07f);
            var audio = feedback.gameObject.AddComponent<AudioSource>();
            audio.playOnAwake = false;

            SetReferences(feedback.gameObject.AddComponent<GoldenFeedback>(),
                ("_sparks", sparks), ("_audio", audio), ("_ribbonClip", GameAudio.Load("GoldenRibbon")),
                ("_appearClip", GameAudio.Load("GoldenAppear")), ("_stepClip", GameAudio.Load("GoldenBell")),
                ("_openClip", GameAudio.Load("GoldenOpen")), ("_snipClip", GameAudio.Load("Snip")),
                ("_boomClip", GameAudio.Load("Boom")), ("_fanfareClip", GameAudio.Load("WinBig")));
            SetReferenceArray(feedback.GetComponent<GoldenFeedback>(), "_tearClips",
                GameAudio.Load("Tear_1"), GameAudio.Load("Tear_2"), GameAudio.Load("Tear_3"), GameAudio.Load("Tear_4"));
            var counts = new SerializedObject(feedback.GetComponent<GoldenFeedback>());
            counts.FindProperty("_openSparks").intValue = 450;
            counts.ApplyModifiedPropertiesWithoutUndo();
        }

        private static ParticleSystem CreateSparks(Transform parent, string name, Material material, float lifetime,
            float speed, float gravity, float size)
        {
            var system = AddGroup(parent, name).gameObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 400;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.6f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.3f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
            main.gravityModifier = gravity;

            // Every particle is emitted from code.
            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = false;

            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;

            ParticleSystem.SizeOverLifetimeModule twinkle = system.sizeOverLifetime;
            twinkle.enabled = true;
            twinkle.size = new ParticleSystem.MinMaxCurve(1f,
                new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.15f, 1f), new Keyframe(1f, 0f)));

            system.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            return system;
        }

        private static GameObject CreateHud(TextTable texts)
        {
            var root = new GameObject("GoldenHud", typeof(RectTransform));
            AddCanvas(root, 1);

            // Right below the counter of the gifts that are left.
            var corner = new Vector2(1f, 1f);
            RectTransform panel = AddPanel(root.transform, "Ribbons", corner, new Vector2(-32f, -168f), new Vector2(380f, 52f));
            TMP_Text count = AddLine(panel, "Count", 6f, 40f, 26f, Gold, TextAlignmentOptions.Right);

            var top = new Vector2(0.5f, 1f);
            RectTransform messageRect = AddRect(root.transform, "Message", top, top, new Vector2(0f, -190f), new Vector2(1400f, 60f));
            TMP_Text message = AddText(messageRect, 40f, Gold, TextAlignmentOptions.Center);

            SetReferences(root.AddComponent<GoldenHud>(),
                ("_texts", texts), ("_panel", panel.gameObject), ("_count", count), ("_punch", AddPunch(count)),
                ("_message", message));
            return root;
        }

        private static Transform AddGroup(Transform parent, string name)
        {
            Transform group = new GameObject(name).transform;
            group.SetParent(parent, false);
            return group;
        }

        private const float BoxSize = 0.62f;

        // Takes the paper, the carton and the ribbon of the gift box prefab, dressed in gold.
        private static Transform CopyGiftBox(Transform visual, out Transform[] paper, out Transform[] flaps, out Transform ribbon, out Transform shaft)
        {
            Material wrap = GetOrCreateMaterial("Golden_Paper", "Universal Render Pipeline/Lit", m =>
            {
                m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Art/Patterns/Stars.png"));
                m.SetTextureScale("_BaseMap", new Vector2(1f, 2f));
                m.SetColor("_BaseColor", new Color(1f, 0.78f, 0.25f));
                m.SetFloat("_Smoothness", 0.75f);
                m.SetFloat("_Metallic", 0.45f);
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                m.SetColor("_EmissionColor", new Color(0.35f, 0.2f, 0.03f));
            });
            var source = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(GiftSetup.BoxPath));
            PrefabUtility.UnpackPrefabInstance(source, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            Transform from = source.transform.Find("Visual");
            Transform box = AddGroup(visual, "Box");
            foreach (string part in new[] { "Paper", "Carton", "Ribbon" })
                from.Find(part).SetParent(box, false);
            Object.DestroyImmediate(source);

            Transform paperRoot = box.Find("Paper");
            paper = new Transform[paperRoot.childCount];
            for (int i = 0; i < paper.Length; i++)
            {
                paper[i] = paperRoot.GetChild(i);
                paper[i].GetComponent<MeshRenderer>().sharedMaterial = wrap;
            }

            ribbon = box.Find("Ribbon");
            ribbon.GetComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Ribbon_Red.mat");
            Transform carton = box.Find("Carton");
            flaps = new[] { carton.Find("FlapFront"), carton.Find("FlapBack"), carton.Find("FlapLeft"), carton.Find("FlapRight") };
            shaft = carton.Find("Light");
            shaft.gameObject.SetActive(false);
            return box;
        }

        private static Transform AddPart(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = size;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            return part.transform;
        }
    }
}
