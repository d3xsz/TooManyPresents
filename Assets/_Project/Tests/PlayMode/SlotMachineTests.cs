using System;
using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Noel.Tests.PlayMode
{
    /// <summary>The machine in the corner: bought in the tree, played with Joy.</summary>
    public sealed class SlotMachineTests : FactorySceneTest
    {
        protected override SaveData CreateInitialSave() => CreateSave(1000d, 1);

        private static SaveData CreateSave(double joy, int level)
        {
            SaveData save = CreateSave("small", "ribboned", "star");
            save.joy = joy;
            save.upgrades = new[]
            {
                new UpgradeSave { id = "tool", level = 1 }, new UpgradeSave { id = "grinder_power", level = 4 },
                new UpgradeSave { id = "grinder_speed", level = 1 }, new UpgradeSave { id = "slot", level = level }
            };
            return save;
        }

        private static SlotMachine Slot => Object.FindAnyObjectByType<SlotMachine>();

        private static GameObject Model => Slot.transform.Find("Model").gameObject;

        [UnityTest, Timeout(60000)]
        public IEnumerator Machine_IsHidden_UntilItIsBought()
        {
            yield return Reload(CreateSave(50000d, 0));
            Assert.IsFalse(Model.activeSelf);
            Assert.IsFalse(Slot.GetComponent<Collider>().enabled);
            Assert.IsFalse(Slot.CanOpen);

            yield return Buy("slot");
            Assert.IsTrue(Model.activeSelf);
            Assert.IsTrue(Slot.GetComponent<Collider>().enabled);
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(Vector3.one, Model.transform.localScale);
            yield return LookAtSlot();
            StringAssert.Contains("kolu", HudText("HandsHint"));
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator Pull_CostsTheBet_AndShowsTheResult()
        {
            SlotSpin result = null;
            void OnFinished(SlotSpin spin) => result = spin;
            GameEvents.SlotFinished += OnFinished;
            yield return LookAtSlot();
            yield return Press(GamepadButton.South);
            Assert.IsTrue(Slot.IsSpinning);
            Assert.AreEqual("950", HudText("Joy/Value"));

            // No second bet while it turns.
            yield return Press(GamepadButton.South);
            yield return WaitForReels();
            GameEvents.SlotFinished -= OnFinished;
            Assert.IsNotNull(result);
            Assert.AreEqual(50d, result.Bet);
            Assert.AreEqual(NumberFormatter.Short(950d + result.Win), HudText("Joy/Value"));
            AssertReelsShow(result);
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator EveryBet_CanBeChosenByLookingAtIt()
        {
            string[] joyLeft = { "990", "950", "900", "750", "500", "0" };
            for (int i = joyLeft.Length - 1; i >= 0; i--)
            {
                yield return Reload(CreateSave(1000d, 1));
                yield return LookAtSlot();
                Player.GetComponentInChildren<Camera>().transform.LookAt(Model.transform.Find("Bets/Bet_" + i).position);
                yield return null;
                yield return null;
                StringAssert.Contains("bahsi", HudText("HandsHint"));
                yield return Press(GamepadButton.South);
                Assert.AreEqual(i, Slot.BetChoice);
                Assert.IsFalse(Slot.IsSpinning);

                // The choice is still there after a reload.
                yield return Reload();
                Assert.AreEqual(i, Slot.BetChoice);
                yield return LookAtSlot();
                yield return Press(GamepadButton.South);
                Assert.AreEqual(joyLeft[i], HudText("Joy/Value"));
            }
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator Results_MatchTheReels()
        {
            foreach (SlotPrize prize in Slot.Config.Prizes)
            {
                yield return Reload(CreateSave(1000d, 1));
                SlotSpin spin = Pull(p => p != null && p.Toy == prize.Toy);
                for (int i = 0; i < spin.Stops.Length; i++)
                    Assert.AreEqual(prize.Toy, Slot.Config.Reels[i].Toys[spin.Stops[i]]);
                yield return WaitForReels();
                AssertReelsShow(spin);
                Assert.AreEqual(950d + 50d * prize.Payout, Joy(), 0.1d, prize.Toy.Id);
                Assert.AreEqual(prize.StartsSnowstorm, Object.FindAnyObjectByType<EconomySystem>().Snowstorm.IsActive, prize.Toy.Id);
            }
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator LostPull_NeverShowsThreeAlike()
        {
            for (int i = 0; i < 4; i++)
            {
                SlotSpin spin = Pull(p => p == null, i * 1000);
                ToyType first = Slot.Config.Reels[0].Toys[spin.Stops[0]];
                Assert.IsFalse(Slot.Config.Reels[1].Toys[spin.Stops[1]] == first && Slot.Config.Reels[2].Toys[spin.Stops[2]] == first);
                yield return WaitForReels();
            }
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator LeavingWhileItTurns_KeepsTheWin()
        {
            SlotSpin spin = Pull(p => p != null && p.Payout == 5d);
            Assert.AreEqual(250d, spin.Win);
            yield return Reload();
            Assert.AreEqual("1.200", HudText("Joy/Value"));
            Assert.IsFalse(Slot.IsSpinning);
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator TooLittleJoy_IsRefused()
        {
            yield return Reload(CreateSave(9d, 1));
            int refused = 0;
            void OnRefused() => refused++;
            GameEvents.SlotRefused += OnRefused;
            yield return LookAtSlot();
            yield return Press(GamepadButton.South);
            GameEvents.SlotRefused -= OnRefused;
            Assert.AreEqual(1, refused);
            Assert.IsFalse(Slot.IsSpinning);
            Assert.AreEqual("9", HudText("Joy/Value"));
        }

        private static double Joy() => Object.FindAnyObjectByType<EconomySystem>().Wallet.Get(CurrencyId.Joy);

        /// <summary>Pulls the lever with a random seed that gives such a result.</summary>
        private static SlotSpin Pull(Predicate<SlotPrize> wanted, int firstSeed = 0)
        {
            int seed = firstSeed;
            do
                Random.InitState(++seed);
            while (!wanted(Slot.Config.Pick(Random.value)));

            SlotSpin result = null;
            void OnSpun(SlotSpin spin) => result = spin;
            GameEvents.SlotSpun += OnSpun;
            Random.InitState(seed);
            Slot.Open();
            GameEvents.SlotSpun -= OnSpun;
            return result;
        }

        private static IEnumerator WaitForReels()
        {
            for (float time = 0f; Slot.IsSpinning && time < 6f; time += Time.deltaTime)
                yield return null;
            Assert.IsFalse(Slot.IsSpinning);

            // The bounce of the last reel.
            yield return new WaitForSeconds(0.5f);
        }

        /// <summary>The toy of the result is the one nearest to the player on every reel.</summary>
        private static void AssertReelsShow(SlotSpin spin)
        {
            for (int i = 0; i < spin.Stops.Length; i++)
            {
                Transform reel = Model.transform.Find("Reel_" + i);
                Vector3 toy = Slot.transform.InverseTransformDirection(reel.GetChild(spin.Stops[i]).position - reel.position);
                Assert.Greater(toy.z, 0.27f, $"Reel {i}");
                Assert.AreEqual(0f, toy.y, 0.005f, $"Reel {i}");
            }
        }

        private IEnumerator LookAtSlot()
        {
            Transform slot = Slot.transform;
            Player.GetComponent<PlayerController>().Teleport(slot.position + slot.forward * 2f, 0f);
            yield return new WaitForSeconds(0.1f);
            Player.GetComponentInChildren<Camera>().transform.LookAt(slot.position + Vector3.up * 1.3f);
            yield return null;
            yield return null;
            Assert.IsTrue(Slot.CanOpen);
        }
    }
}
