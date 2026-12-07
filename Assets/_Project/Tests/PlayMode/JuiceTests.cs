using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using NUnit.Framework;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>The layer of feel reacts to what really happens in the hall.</summary>
    public sealed class JuiceTests : FactorySceneTest
    {
        [UnityTest, Timeout(60000)]
        public IEnumerator StarBox_BringsSnow_Confetti_Music_AndAWideView_UntilTheStormEnds()
        {
            var camera = Player.GetComponentInChildren<Camera>();
            var music = Object.FindAnyObjectByType<MusicPlayer>();
            ParticleSystem snow = FindParticles("Snow");
            float restView = camera.fieldOfView;
            Assert.AreEqual(MusicMood.Calm, music.Mood);
            Assert.IsFalse(snow.isEmitting);

            yield return OpenBox("star");
            Assert.Greater(FindParticles("Confetti").particleCount, 100);
            Assert.AreEqual(MusicMood.Storm, music.Mood);

            yield return new WaitForSeconds(2f);
            Assert.Greater(snow.particleCount, 500);
            Assert.Greater(camera.fieldOfView, restView + 1f);
            AssertFalling(snow);

            yield return new WaitForSeconds(21.5f);
            Assert.IsFalse(snow.isEmitting);
            Assert.AreEqual(0, snow.particleCount);
            Assert.AreEqual(restView, camera.fieldOfView, 0.001f);
            Assert.AreEqual(MusicMood.Calm, music.Mood);
        }

        [UnityTest]
        public IEnumerator GiantBox_ShakesTheCamera_AndASmallOneDoesNot()
        {
            Transform head = Player.GetComponentInChildren<Camera>().transform;
            Vector3 rest = head.localPosition;

            yield return OpenBox("small");
            Assert.AreEqual(rest, head.localPosition);

            yield return LookAt(FindCell("giant"));
            yield return Press(GamepadButton.South);
            yield return TearOpen();
            float largest = 0f;
            for (float time = 0f; time < 0.3f; time += Time.deltaTime)
            {
                largest = Mathf.Max(largest, Vector3.Distance(rest, head.localPosition));
                yield return null;
            }

            Assert.That(largest, Is.InRange(0.003f, 0.1f));
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(0f, Vector3.Distance(rest, head.localPosition), 0.0001f);
        }

        [UnityTest]
        public IEnumerator Hall_IsWarmer_AndHasMoreLights_WhenTheGiftsAreNearlyGone()
        {
            Assert.AreEqual(10, CountLitStrings());
            Light lamp = FindLamp();
            Color lateColor = lamp.color;
            float lateIntensity = lamp.intensity;

            yield return Reload(null);

            Assert.AreEqual(1, CountLitStrings());
            lamp = FindLamp();
            Assert.Less(lamp.intensity, lateIntensity);
            Assert.Less(lamp.color.r / lamp.color.b, lateColor.r / lateColor.b);
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator BusyStorm_StaysInsideThePerformanceBudget()
        {
            yield return Reload(CreateBusySave());

            // The box in front of the player is a star. From then on the button stays down.
            yield return LookAt(FindFrontCell(Pile.Grid));
            ParticleSystem[] systems = Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include);
            int before = Pile.Remaining;
            int mostActive = 0;
            int drawn = 0;
            Coroutine holding = Player.GetComponent<PlayerController>().StartCoroutine(Hold(new GamepadState(GamepadButton.South), 8f));
            yield return new WaitForSeconds(2f);
            Assert.IsTrue(FindParticles("Snow").isEmitting, "The star box starts the storm");
            using var loop = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "PlayerLoop", 2000);
            for (float time = 0f; time < 5f; time += Time.deltaTime)
            {
                int active = 0;
                foreach (ParticleSystem system in systems)
                    active += system.particleCount > 0 ? 1 : 0;
                mostActive = Mathf.Max(mostActive, active);
                drawn = Mathf.Max(drawn, Object.FindAnyObjectByType<PileView>().DrawnCount);
                yield return null;
            }

            yield return holding;
            int opened = before - Pile.Remaining;
            double total = 0d;
            for (int i = 0; i < loop.Count; i++)
                total += loop.GetSample(i).Value;
            double average = total / loop.Count / 1e6d;
            Debug.Log($"Busy storm: {average:0.00} ms PlayerLoop on average over {loop.Count} frames, {mostActive} active particle systems, {drawn} boxes drawn, {opened} gifts opened");

            Assert.Greater(loop.Count, 30);
            Assert.Greater(opened, 15);
            Assert.LessOrEqual(mostActive, 20);
            Assert.Less(average, 16.6d);
        }

        /// <summary>The full pile with every upgrade, and a star in front of the player.</summary>
        private static SaveData CreateBusySave()
        {
            PileConfig config = LoadPileConfig(LastFloor);
            var grid = new PileGrid(config);
            grid.Fill(config.TotalGifts, 3);
            string[] columns = grid.Encode().Split('/');
            PileCell front = FindFrontCell(grid);
            string column = columns[front.Column];
            columns[front.Column] = column.Substring(0, column.Length - 1) + (char)('a' + config.IndexOfType("star"));
            return new SaveData
            {
                giftsLeft = config.TotalGifts, pile = string.Join("/", columns), pileTypes = TypeIds(config), goldenSeed = 5,
                floor = LastFloor,
                upgrades = StrongHands(("hold", 4), ("quick_hands", 4), ("bag", 6), ("first_elf", 3), ("elf_team", 5),
                    ("elf_speed", 4), ("grinder_size", 4), ("grinder_speed", 4), ("blast_chance", 5), ("blast_size", 5),
                    ("gold_chance", 4))
            };
        }

        /// <summary>On top of the outermost column on the side where the player starts.</summary>
        private static PileCell FindFrontCell(PileGrid grid)
        {
            for (float z = -8f; z < 0f; z += 0.1f)
            {
                int column = grid.ColumnAt(new Vector3(0.1f, 0f, z));
                if (column >= 0 && grid.HeightOf(column) > 0)
                    return new PileCell(column, grid.HeightOf(column) - 1);
            }

            Assert.Fail("No box in front of the player");
            return PileCell.None;
        }

        private static void AssertFalling(ParticleSystem snow)
        {
            var flakes = new ParticleSystem.Particle[snow.main.maxParticles];
            int count = snow.GetParticles(flakes);
            float speed = 0f;
            for (int i = 0; i < count; i++)
                speed += flakes[i].velocity.y;
            Assert.Less(speed / count, -1f);
        }

        private static ParticleSystem FindParticles(string name)
        {
            foreach (ParticleSystem system in Object.FindObjectsByType<ParticleSystem>())
            {
                if (system.name == name && (name != "Confetti" || system.transform.parent.name == "GiftFeedback"))
                    return system;
            }

            Assert.Fail($"No particle system {name}");
            return null;
        }

        private static Light FindLamp() => Object.FindAnyObjectByType<HallWarmth>().GetComponentInChildren<Light>();

        private static int CountLitStrings()
        {
            int count = 0;
            foreach (LightString lights in Object.FindObjectsByType<LightString>())
                count += lights.IsOn ? 1 : 0;
            return count;
        }
    }
}
