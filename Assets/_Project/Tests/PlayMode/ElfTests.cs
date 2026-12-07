using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>Buys the first elf in the shop and watches it work.</summary>
    public sealed class ElfTests : FactorySceneTest
    {
        private int _opened;
        private int _comboCount;

        // Exactly enough Joy for the elf.
        protected override SaveData CreateInitialSave()
        {
            SaveData save = CreateSave("small", "star", "small", "small");
            save.joy = CostOf("first_elf");
            save.upgrades = new[] { new UpgradeSave { id = "grinder_power", level = 3 } };
            return save;
        }

        [SetUp]
        public void Listen()
        {
            _opened = 0;
            _comboCount = 0;
            GameEvents.GiftOpened += OnGiftOpened;
            GameEvents.ComboChanged += OnComboChanged;
        }

        [TearDown]
        public void StopListening()
        {
            GameEvents.GiftOpened -= OnGiftOpened;
            GameEvents.ComboChanged -= OnComboChanged;
        }

        [UnityTest]
        public IEnumerator NoElf_WithoutTheUpgrade()
        {
            yield return new WaitForSeconds(1f);

            ElfHelper[] elves = Object.FindObjectsByType<ElfHelper>();
            Assert.AreEqual(6, elves.Length);
            foreach (ElfHelper elf in elves)
            {
                Assert.AreEqual(ElfState.Away, elf.State);
                Assert.IsFalse(Visual(elf).activeInHierarchy);
            }
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator BoughtElf_Arrives_OpensEverythingButStars_AndFeedsTheGrinder()
        {
            yield return Buy("first_elf");
            Assert.AreEqual("0", HudText("Joy/Value"));

            ElfHelper elf = FindWorkingElf(out int working);
            Assert.AreEqual(1, working);
            Assert.AreEqual(ElfState.Arriving, elf.State);
            Assert.Greater(elf.transform.position.z, 12f, "It comes from the door");
            yield return new WaitForSeconds(0.1f);
            Assert.IsTrue(Visual(elf).activeInHierarchy);

            Time.timeScale = 4f;
            try
            {
                for (float time = 0f; _opened < 3 && time < 80f; time += Time.deltaTime)
                    yield return null;
                yield return new WaitForSeconds(25f);
            }
            finally
            {
                Time.timeScale = 1f;
            }

            Assert.AreEqual(3, _opened, "The star box is left to the player");
            Assert.IsTrue(FindCell("star").IsValid);
            Assert.AreEqual(3, Object.FindAnyObjectByType<ToyGrinder>().Loaded);
            Assert.AreEqual(0, _comboCount);
            Assert.AreEqual("0 / 20", HudText("Bag/Value"), "The bag belongs to the player");
        }

        private static ElfHelper FindWorkingElf(out int working)
        {
            ElfHelper found = null;
            working = 0;
            foreach (ElfHelper elf in Object.FindObjectsByType<ElfHelper>())
            {
                if (elf.State == ElfState.Away)
                    continue;

                found = elf;
                working++;
            }

            return found;
        }

        private void OnGiftOpened(GiftBox box, ToyType toy, double value) => _opened++;

        private void OnComboChanged(int count, float multiplier) => _comboCount = Mathf.Max(_comboCount, count);

        private static GameObject Visual(ElfHelper elf) => elf.transform.Find("Visual").gameObject;
    }
}
