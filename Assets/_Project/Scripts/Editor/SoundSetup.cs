using Noel.Presentation;
using UnityEditor;
using UnityEngine;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>Adds the win sounds and the music moods to the finished prefabs. Can be run again.</summary>
    public static class SoundSetup
    {
        private const string PrefabFolder = "Assets/_Project/Prefabs";
        private const int ChimeSourceCount = 6;

        [MenuItem("Noel/Setup/Rebuild Sounds")]
        public static void Rebuild()
        {
            var mixer = MixerSetup.GetOrCreate();
            MixerSetup.SetMoods(mixer);
            foreach (string name in new[] { "Music_Calm", "Music_Beat", "Music_Storm" })
                GameAudio.LoadMusic(name);

            using (var juice = new PrefabUtility.EditPrefabContentsScope(PrefabFolder + "/Juice.prefab"))
            {
                AddWins(juice.prefabContentsRoot.transform);
                AddChimeSources(juice.prefabContentsRoot.GetComponentInChildren<ComboChime>());
                foreach (AudioSource source in juice.prefabContentsRoot.GetComponentsInChildren<AudioSource>())
                {
                    if (source.outputAudioMixerGroup == null)
                        source.outputAudioMixerGroup = MixerSetup.FindGroup(mixer, "Sfx");
                }
            }

            using (var grinder = new PrefabUtility.EditPrefabContentsScope(PrefabFolder + "/Grinder.prefab"))
            {
                SetReferences(grinder.prefabContentsRoot.GetComponent<GrinderView>(), ("_bigPayClip", GameAudio.Load("BigPay")));
                foreach (AudioSource source in grinder.prefabContentsRoot.GetComponentsInChildren<AudioSource>())
                {
                    if (!source.name.StartsWith("Landing_"))
                        continue;

                    source.clip = GameAudio.Load("Fill");
                    source.volume = 0.8f;
                }
            }

            AssetDatabase.SaveAssets();
        }

        private static void AddWins(Transform root)
        {
            Transform old = root.Find("WinSounds");
            if (old != null)
                Object.DestroyImmediate(old.gameObject);

            GameObject wins = GiftSetup.AddGroup(root, "WinSounds", Vector3.zero).gameObject;
            var sounds = wins.AddComponent<WinSounds>();
            AudioSource tick = AddFlat(wins.transform, "Tick", GameAudio.Load("Tick"));
            tick.volume = 0.35f;
            SetReferences(sounds, ("_tick", tick),
                ("_win", AddFlat(wins.transform, "Win", null)),
                ("_mediumClip", GameAudio.Load("WinMedium")), ("_bigClip", GameAudio.Load("WinBig")));
            SetReferenceArray(sounds, "_smallClips",
                GameAudio.Load("WinSmall_1"), GameAudio.Load("WinSmall_2"), GameAudio.Load("WinSmall_3"));
        }

        // The bells ring longer than the next note takes to come.
        private static void AddChimeSources(ComboChime chime)
        {
            var sources = new Object[ChimeSourceCount];
            AudioSource first = chime.GetComponentInChildren<AudioSource>();
            for (int i = 0; i < sources.Length; i++)
            {
                Transform part = chime.transform.Find("Audio_" + i);
                AudioSource source = part != null ? part.GetComponent<AudioSource>() : AddFlat(chime.transform, "Audio_" + i, first.clip);
                source.volume = first.volume;
                sources[i] = source;
            }

            SetReferenceArray(chime, "_sources", sources);
        }

        private static AudioSource AddFlat(Transform parent, string name, AudioClip clip)
        {
            var source = GiftSetup.AddGroup(parent, name, Vector3.zero).gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = clip;
            return source;
        }
    }
}
