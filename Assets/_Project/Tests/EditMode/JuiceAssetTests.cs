using Noel.Presentation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Noel.Tests.EditMode
{
    public sealed class JuiceAssetTests
    {
        private const string PrefabFolder = "Assets/_Project/Prefabs";

        [Test]
        public void ComboChime_ClimbsAndThenStaysHigh()
        {
            var chime = LoadJuice().GetComponentInChildren<ComboChime>();
            for (int count = 3; count <= 15; count++)
                Assert.Greater(chime.PitchFor(count), chime.PitchFor(count - 1), $"Combo {count}");

            for (int count = 16; count <= 100; count++)
                Assert.That(chime.PitchFor(count), Is.InRange(chime.PitchFor(11), chime.PitchFor(15)), $"Combo {count}");

            Assert.LessOrEqual(chime.PitchFor(15), 3f, "An AudioSource cannot go higher");
        }

        [Test]
        public void EveryMood_HasMusicThatLoops()
        {
            AudioSource[] layers = LoadJuice().transform.Find("Music").GetComponentsInChildren<AudioSource>();
            Assert.AreEqual(3, layers.Length);
            foreach (AudioSource layer in layers)
            {
                Assert.Greater(layer.clip.length, 30f, layer.name);
                Assert.AreEqual(AudioClipLoadType.Streaming, layer.clip.loadType, layer.name);
                Assert.IsTrue(layer.loop, layer.name);
            }
        }

        [Test]
        public void Wins_GrowWithTheValue()
        {
            var sounds = LoadJuice().GetComponentInChildren<WinSounds>();
            Assert.AreEqual(WinSize.Small, sounds.SizeOf(1d, 1d));
            Assert.AreEqual(WinSize.Medium, sounds.SizeOf(3d, 1d));
            Assert.AreEqual(WinSize.Big, sounds.SizeOf(10d, 1d));
            Assert.AreEqual(WinSize.Small, sounds.SizeOf(10d, 10d), "The player has got used to it");
        }

        [Test]
        public void EverySound_GoesThroughTheMixer()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabFolder }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                foreach (AudioSource source in prefab.GetComponentsInChildren<AudioSource>(true))
                    Assert.IsNotNull(source.outputAudioMixerGroup, $"{prefab.name}/{source.name}");
            }
        }

        private static GameObject LoadJuice() =>
            AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/Juice.prefab");
    }
}
