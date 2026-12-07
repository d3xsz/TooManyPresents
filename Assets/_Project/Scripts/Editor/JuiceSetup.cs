using Noel.Gameplay;
using Noel.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Adds the layer of feel: mixer, music, combo notes, confetti, storm snow, camera effects and
    /// warming light. Run it after the other commands, then Build Decorations and Connect Scene,
    /// and again after rebuilding a prefab of the other commands.
    /// Anything that already exists is kept; delete an asset to rebuild it.
    /// </summary>
    public static class JuiceSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string PrefabFolder = "Assets/_Project/Prefabs";
        private const string FeedbackPath = PrefabFolder + "/GiftFeedback.prefab";
        private const string LightingPath = PrefabFolder + "/FactoryLighting.prefab";
        private const string PlayerPath = PrefabFolder + "/Player.prefab";
        private const string JuicePath = PrefabFolder + "/Juice.prefab";
        private const int ChimeSourceCount = 3;

        [MenuItem("Noel/Setup/Build Juice")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            AudioMixer mixer = MixerSetup.GetOrCreate();

            AddToFeedback();
            AddToLighting();
            AddToPlayer();
            Place(scene, GetOrCreatePrefab(JuicePath, () => CreateJuice(mixer)), Vector3.zero);
            RouteSounds(MixerSetup.FindGroup(mixer, "Sfx"));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static void AddToFeedback()
        {
            using var prefab = new PrefabUtility.EditPrefabContentsScope(FeedbackPath);
            Transform root = prefab.prefabContentsRoot.transform;
            if (root.Find("Confetti") != null)
                return;

            Material material = root.Find("Paper").GetComponent<ParticleSystemRenderer>().sharedMaterial;
            ParticleSystem confetti = GiftSetup.CreateParticles(root, "Confetti", material,
                new Vector3(0.045f, 0.07f, 1f), 7f, 3.2f);
            ParticleSystem.MainModule main = confetti.main;
            main.maxParticles = 800;
            main.startColor = ConfettiColors();

            var feedback = root.GetComponent<GiftFeedback>();
            SetReferences(feedback, ("_confetti", confetti));
            SetReferenceArray(feedback, "_tearClips",
                GameAudio.Load("Tear_1"), GameAudio.Load("Tear_2"), GameAudio.Load("Tear_3"), GameAudio.Load("Tear_4"));
        }

        internal static ParticleSystem.MinMaxGradient ConfettiColors() =>
            new ParticleSystem.MinMaxGradient(CreateConfettiColors()) { mode = ParticleSystemGradientMode.RandomColor };

        private static Gradient CreateConfettiColors()
        {
            Color[] colors =
            {
                new Color(0.90f, 0.15f, 0.15f), new Color(1.00f, 0.75f, 0.20f), new Color(0.20f, 0.70f, 0.35f),
                new Color(0.30f, 0.55f, 0.95f), new Color(0.98f, 0.94f, 0.85f)
            };

            var keys = new GradientColorKey[colors.Length];
            for (int i = 0; i < keys.Length; i++)
                keys[i] = new GradientColorKey(colors[i], (i + 1f) / keys.Length);
            var gradient = new Gradient { mode = GradientMode.Fixed };
            gradient.SetKeys(keys, new[] { new GradientAlphaKey(1f, 1f) });
            return gradient;
        }

        private static void AddToLighting()
        {
            using var prefab = new PrefabUtility.EditPrefabContentsScope(LightingPath);
            GameObject root = prefab.prefabContentsRoot;
            if (!root.TryGetComponent(out HallWarmth _))
                SetReferenceArray(root.AddComponent<HallWarmth>(), "_lamps", root.GetComponentsInChildren<Light>());
        }

        private static void AddToPlayer()
        {
            using var prefab = new PrefabUtility.EditPrefabContentsScope(PlayerPath);
            GameObject head = prefab.prefabContentsRoot.GetComponentInChildren<Camera>().gameObject;
            if (!head.TryGetComponent(out CameraFeel _))
                head.AddComponent<CameraFeel>();
        }

        private static GameObject CreateJuice(AudioMixer mixer)
        {
            var root = new GameObject();
            CreateMusic(root.transform, mixer);
            CreateChime(root.transform);
            CreateSnow(root.transform);
            return root;
        }

        private static void CreateMusic(Transform parent, AudioMixer mixer)
        {
            Transform music = AddGroup(parent, "Music");
            AudioSource calm = AddLayer(music, "Calm", GameAudio.LoadMusic("Music_Calm"), mixer);
            AudioSource beat = AddLayer(music, "Beat", GameAudio.LoadMusic("Music_Beat"), mixer);
            AudioSource storm = AddLayer(music, "Storm", GameAudio.LoadMusic("Music_Storm"), mixer);

            var player = music.gameObject.AddComponent<MusicPlayer>();
            SetReferenceArray(player, "_layers", calm, beat, storm);
            SetReferences(player, ("_calm", mixer.FindSnapshot("Calm")), ("_combo", mixer.FindSnapshot("Combo")),
                ("_storm", mixer.FindSnapshot("Storm")));
        }

        private static AudioSource AddLayer(Transform parent, string name, AudioClip clip, AudioMixer mixer)
        {
            AudioSource source = AddSource(parent, name, clip);
            source.loop = true;
            source.priority = 0;
            source.outputAudioMixerGroup = MixerSetup.FindGroup(mixer, "Music/" + name);
            return source;
        }

        private static void CreateChime(Transform parent)
        {
            Transform chime = AddGroup(parent, "ComboChime");
            var sources = new Object[ChimeSourceCount];
            for (int i = 0; i < sources.Length; i++)
            {
                AudioSource source = AddSource(chime, "Audio_" + i, GameAudio.Load("ComboNote"));
                source.volume = 0.4f;
                sources[i] = source;
            }

            SetReferenceArray(chime.gameObject.AddComponent<ComboChime>(), "_sources", sources);
        }

        private static AudioSource AddSource(Transform parent, string name, AudioClip clip)
        {
            var source = AddGroup(parent, name).gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = clip;
            return source;
        }

        private static void CreateSnow(Transform parent)
        {
            Material flake = GetOrCreateMaterial("Storm_Flake", "Universal Render Pipeline/Particles/Unlit", m =>
            {
                m.SetTexture("_BaseMap", AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd"));
                ChristmasPack.MakeTransparent(m, UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            });

            Transform holder = AddGroup(parent, "SnowstormSnow");
            var snow = AddGroup(holder, "Snow").gameObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = snow.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 1500;
            main.startLifetime = 2.2f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 4.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.12f);

            ParticleSystem.EmissionModule emission = snow.emission;
            emission.rateOverTime = 550f;

            // A box shape blows along its own forward axis, which points down here.
            ParticleSystem.ShapeModule shape = snow.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.rotation = new Vector3(90f, 0f, 0f);
            shape.scale = new Vector3(16f, 16f, 5f);

            ParticleSystem.NoiseModule gusts = snow.noise;
            gusts.enabled = true;
            gusts.strength = 1.4f;
            gusts.frequency = 0.25f;
            gusts.scrollSpeed = 0.6f;
            gusts.quality = ParticleSystemNoiseQuality.Medium;

            snow.GetComponent<ParticleSystemRenderer>().sharedMaterial = flake;
            SetReferences(holder.gameObject.AddComponent<SnowstormSnow>(), ("_snow", snow));
        }

        /// <summary>Every source that has no mixer group yet is a sound effect.</summary>
        private static void RouteSounds(AudioMixerGroup effects)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!HasUnroutedSound(AssetDatabase.LoadAssetAtPath<GameObject>(path)))
                    continue;

                using var prefab = new PrefabUtility.EditPrefabContentsScope(path);
                foreach (AudioSource source in prefab.prefabContentsRoot.GetComponentsInChildren<AudioSource>(true))
                {
                    if (source.outputAudioMixerGroup == null)
                        source.outputAudioMixerGroup = effects;
                }
            }
        }

        private static bool HasUnroutedSound(GameObject prefab)
        {
            foreach (AudioSource source in prefab.GetComponentsInChildren<AudioSource>(true))
            {
                if (source.outputAudioMixerGroup == null)
                    return true;
            }

            return false;
        }

        private static Transform AddGroup(Transform parent, string name)
        {
            Transform group = new GameObject(name).transform;
            group.SetParent(parent, false);
            return group;
        }
    }
}
