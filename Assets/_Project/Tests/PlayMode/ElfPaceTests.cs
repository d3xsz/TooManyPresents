using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>The whole team at its fastest on the full pile, loaded from a save.</summary>
    public sealed class ElfPaceTests : FactorySceneTest
    {
        private int _opened;

        protected override SaveData CreateInitialSave() => new SaveData
        {
            floor = LastFloor,
            giftsLeft = 10000,
            upgrades = new[]
            {
                new UpgradeSave { id = "first_elf", level = 3 }, new UpgradeSave { id = "elf_team", level = 5 },
                new UpgradeSave { id = "elf_speed", level = 4 }, new UpgradeSave { id = "grinder_size", level = 7 }
            }
        };

        [SetUp]
        public void Listen()
        {
            _opened = 0;
            GameEvents.GiftOpened += OnGiftOpened;
        }

        [TearDown]
        public void StopListening() => GameEvents.GiftOpened -= OnGiftOpened;

        [UnityTest, Timeout(90000)]
        public IEnumerator SavedTeam_Returns_KeepsItsPace_AndStaysOnThePile()
        {
            ElfHelper[] elves = Object.FindObjectsByType<ElfHelper>();
            yield return new WaitForSeconds(8f);
            foreach (ElfHelper elf in elves)
                Assert.AreNotEqual(ElfState.Away, elf.State);

            int before = _opened;
            int inTheAir = 0;
            int frames = 0;
            for (float time = 0f; time < 28f; time += Time.deltaTime)
            {
                foreach (ElfHelper elf in elves)
                {
                    Vector3 position = elf.transform.position;
                    frames++;
                    if (Mathf.Abs(Pile.GroundAt(position) - position.y) > 0.9f)
                        inTheAir++;
                }

                yield return null;
            }

            // The upgrades say 2.6 seconds, but the way to the next gift takes its time. The balance
            // simulation counts on 2.5 to 3.5 seconds per gift.
            float pace = 28f * elves.Length / (_opened - before);
            Debug.Log($"Fastest elves: one gift in {pace:0.00} s each");
            Assert.That(pace, Is.InRange(2.3f, 4f));
            Assert.Less(inTheAir / (float)frames, 0.1f, "The elves walk on the boxes");
        }

        // A powder box an elf opens blasts its neighbours; those say nothing about the elves.
        private void OnGiftOpened(GiftBox box, ToyType toy, double value)
        {
            if (!box.IsBlasted)
                _opened++;
        }
    }
}
