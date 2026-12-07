using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>The way from floor to floor through the chimney.</summary>
    public sealed class FloorTests : FactorySceneTest
    {
        protected override SaveData CreateInitialSave()
        {
            SaveData save = base.CreateInitialSave();
            save.joy = 110d;
            save.giantOpened = true;

            // The hatch opens only once every gift of the room is open.
            save.giftsLeft = 0;
            save.pile = null;
            save.pileTypes = null;
            save.bag = new[] { new ToySave { id = "cookie", count = 7, value = 7d } };
            save.upgrades = new[] { new UpgradeSave { id = "tool", level = 1 } };
            return save;
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator Hatch_LeadsToTheNextFloor_AndEverythingComesAlong()
        {
            Assert.AreEqual("Çatı Katı", FloorLabelEnd());
            Assert.AreEqual("Attic", ShownDecor());
            yield return JumpIntoTheHatch();
            Assert.IsFalse(HudCanvas.enabled);

            yield return WaitForFloor(1);
            Assert.AreEqual(3000, Pile.Total);
            Assert.AreEqual(3000, Pile.Remaining);
            Assert.AreEqual(1200, Floors.GiftsOpened);
            Assert.IsTrue(Floors.IsArriving);
            Assert.IsFalse(HudCanvas.enabled, "Santa is still falling");

            Player = GameObject.FindWithTag("Player").transform;
            for (float time = 0f; Floors.IsArriving && time < 5f; time += Time.deltaTime)
                yield return null;
            Assert.IsFalse(Floors.IsArriving);
            Assert.AreEqual(0f, Player.position.y, 0.15f);
            Assert.AreEqual("110", HudText("Joy/Value"));
            Assert.AreEqual("7 / 20", HudText("Bag/Value"));
            Assert.AreEqual("Oyuncak Atölyesi", FloorLabelEnd());
            Assert.AreEqual("Workshop", ShownDecor());

            Vector3 position = Player.position;
            yield return Hold(new GamepadState { leftStick = Vector2.up }, 1f);
            Assert.Greater(Player.position.z, position.z + 1f, "The player has the controls again");

            yield return Reload();
            Assert.AreEqual(1, Floors.Index);
            Assert.IsFalse(Floors.IsArriving, "The landing is not repeated");
        }

        /// <summary>The names of all sets that can be seen; every floor has only its own.</summary>
        private static string ShownDecor()
        {
            string names = string.Empty;
            foreach (Transform set in Object.FindAnyObjectByType<FloorDecor>().transform.Find("Floors"))
            {
                if (set.gameObject.activeSelf)
                    names += set.name;
            }

            return names;
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator QuittingDuringTheFall_GoesOnBelow()
        {
            yield return JumpIntoTheHatch();
            yield return new WaitForSeconds(3f);

            yield return Reload();
            Assert.AreEqual(1, Floors.Index);
            Assert.AreEqual(3000, Pile.Remaining);
        }

        [UnityTest]
        public IEnumerator FullPile_KeepsTheHatchShut()
        {
            yield return Reload(new SaveData { giftsLeft = 1200 });
            var hatch = Object.FindAnyObjectByType<ChimneyHatch>();
            Assert.IsFalse(hatch.IsUnlocked);

            int missing = 0;
            void OnRefused(int gifts) => missing = gifts;
            GameEvents.HatchRefused += OnRefused;
            hatch.Open();
            GameEvents.HatchRefused -= OnRefused;

            Assert.AreEqual(1200, missing);
            Assert.IsFalse(hatch.IsOpened);
        }

        /// <summary>The last gifts lie on the hatch. Taking them with the real controls has to free it.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator LastGifts_CanBeClearedFromTheHatch()
        {
            SaveData save = new SaveData { giftsLeft = 48, giantOpened = true, upgrades = StrongHands(("hold", 4), ("quick_hands", 4), ("bag", 6)) };
            yield return Reload(save);
            var hatch = Object.FindAnyObjectByType<ChimneyHatch>();
            Assert.IsFalse(hatch.IsUnlocked, "Gifts are left in the room");
            Time.timeScale = 3f;
            try
            {
                float deadline = Time.time + 150f;
                while (!hatch.IsOpened && Time.time < deadline)
                {
                    if (Pile.Grid.BoxCount > 0)
                    {
                        yield return LookAt(Pile.FindNearestTop(Vector3.zero));
                        yield return Hold(new GamepadState(GamepadButton.South), 0.7f);
                    }

                    yield return LookAtHatch();
                    yield return Press(GamepadButton.South);
                    yield return new WaitForSeconds(0.2f);
                }
            }
            finally
            {
                Time.timeScale = 1f;
            }

            Assert.IsTrue(hatch.IsOpened);
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator EveryFloor_Loads_WithItsOwnPileAndLooks([Values(0, 1, 2, 3, 4)] int floor)
        {
            int gifts = LoadPileConfig(floor).TotalGifts;
            yield return Reload(new SaveData { floor = floor, giftsLeft = gifts });
            yield return new WaitForSeconds(0.5f);

            Assert.AreEqual(floor, Floors.Index);
            Assert.AreEqual(gifts, Pile.Remaining);
            Assert.Greater(Object.FindAnyObjectByType<PileView>().DrawnCount, 300);
            bool isLast = floor == LastFloor;
            Assert.AreEqual(isLast, Object.FindAnyObjectByType<ChimneyHatch>() == null, "Only the last floor has no hatch");
            Assert.AreEqual(isLast, GameObject.Find("Barricade") == null, "Only the last door can be used");
            Assert.AreEqual(isLast, Object.FindAnyObjectByType<GoldenGiftController>().HasSecret);
            Transform head = Player.GetComponentInChildren<Camera>().transform;
            Assert.IsFalse(Physics.CheckSphere(head.position, 0.3f), "The player starts outside the pile");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator BlastingBox_OpensItsNeighbours_AndFeedsTheGrinder()
        {
            yield return Reload(CreateSave("blast", "small", "small", "small", "small", "small", "small", "small", "small", "small"));
            int blasted = 0;
            void OnBlasted(Vector3 origin, int count) => blasted += count;
            GameEvents.GiftBlasted += OnBlasted;
            yield return OpenBox("blast");
            GameEvents.GiftBlasted -= OnBlasted;
            yield return new WaitForSeconds(3f);

            Assert.AreEqual(6, blasted);
            Assert.AreEqual(3, Pile.Remaining);
            Assert.AreEqual(6, Object.FindAnyObjectByType<ToyGrinder>().Loaded);
            Assert.AreEqual("1 / 20", HudText("Bag/Value"), "Only the toy from the hands goes into the bag");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator GoldenToy_IsWorthTenTimesAsMuch()
        {
            SaveData save = base.CreateInitialSave();
            save.upgrades = new[] { new UpgradeSave { id = "gold_chance", level = 8 } };
            yield return Reload(save);

            bool isGolden = false;
            void OnFound(GiftBox box) => isGolden = true;
            GameEvents.GoldenToyFound += OnFound;
            try
            {
                // Half of the toys are golden. The star boxes stay shut, because a storm changes the values.
                string[] types = { "small", "small", "small", "small", "ribboned", "ribboned", "ribboned", "giant" };
                for (int i = 0; i < types.Length && !isGolden; i++)
                    yield return OpenBox(types[i]);
            }
            finally
            {
                GameEvents.GoldenToyFound -= OnFound;
            }

            Assert.IsTrue(isGolden);
            // Every box was a first, so the shelf may have raised the value by a few percent.
            Assert.That(LastToyValue / LastToy.Value, Is.InRange(10d, 11.5d));
        }

        private IEnumerator JumpIntoTheHatch()
        {
            var hatch = Object.FindAnyObjectByType<ChimneyHatch>();
            Assert.IsTrue(hatch.IsUnlocked);
            yield return LookAtHatch();
            Assert.AreEqual("Tıkla, bacadan aşağı atla!", HudText("HandsHint"));
            yield return Press(GamepadButton.South);
            Assert.IsTrue(hatch.IsOpened);
        }

        private IEnumerator LookAtHatch()
        {
            Player.GetComponent<PlayerController>().Teleport(new Vector3(0f, 0f, -2.4f), 0f);
            yield return new WaitForSeconds(0.1f);
            Player.GetComponentInChildren<Camera>().transform.LookAt(Vector3.zero);
            yield return null;
            yield return null;
        }

        private static IEnumerator WaitForFloor(int index)
        {
            for (float time = 0f; time < 15f; time += Time.deltaTime)
            {
                FloorSystem floors = Floors;
                if (floors != null && floors.Index == index)
                    yield break;
                yield return null;
            }

            Assert.Fail($"Floor {index} was not reached");
        }

        private static FloorSystem Floors => Object.FindAnyObjectByType<FloorSystem>();

        private static Canvas HudCanvas => GameObject.Find("Hud").GetComponent<Canvas>();

        private static string FloorLabelEnd()
        {
            string text = Object.FindAnyObjectByType<FloorHud>().transform.Find("Floor/Label").GetComponent<TMPro.TMP_Text>().text;
            return text.Substring(text.IndexOf(": ", System.StringComparison.Ordinal) + 2);
        }
    }
}
