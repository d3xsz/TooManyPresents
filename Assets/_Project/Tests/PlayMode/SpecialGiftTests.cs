using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>Boxes in boxes, locked boxes and boxes that run away, with the real Open command.</summary>
    public sealed class SpecialGiftTests : FactorySceneTest
    {
        private const int Floor = 3;

        private int _keysFound;
        private int _hops;

        private static KeyRing Keys => Object.FindAnyObjectByType<KeyRing>();

        protected override SaveData CreateInitialSave() => Create("small", "matryoshka", "small", "locked", "small", "runner");

        [SetUp]
        public void Listen()
        {
            _keysFound = 0;
            _hops = 0;
            GameEvents.KeyFound += OnKeyFound;
            GameEvents.GiftRanAway += OnGiftRanAway;
        }

        [TearDown]
        public void StopListening()
        {
            GameEvents.KeyFound -= OnKeyFound;
            GameEvents.GiftRanAway -= OnGiftRanAway;
        }

        [UnityTest]
        public IEnumerator Matryoshka_IsOneGift_WithSmallerBoxesInside()
        {
            yield return LookAt(FindCell("matryoshka"));
            yield return Press(GamepadButton.South);
            float size = float.MaxValue;
            for (int layer = 0; layer < 3; layer++)
            {
                yield return WaitForHands(HandsState.Opening);
                Assert.AreEqual(layer, Hands.Box.Layer);
                Assert.Less(Hands.Box.transform.localScale.x, size);
                size = Hands.Box.transform.localScale.x;
                Assert.AreEqual(6, Pile.Remaining);
                GiftBox box = Hands.Box;
                for (int i = 0; i < 10 && Hands.Box == box && Hands.State == HandsState.Opening; i++)
                {
                    yield return Press(GamepadButton.South);
                    yield return new WaitForSeconds(0.1f);
                }
            }

            Assert.AreEqual(HandsState.ShowingToy, Hands.State);
            Assert.AreEqual(5, Pile.Remaining);
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(1, Pile.OutCount, "Only the last box is still there");
        }

        [UnityTest]
        public IEnumerator Matryoshka_IsWholeAgain_AfterQuittingInTheMiddle()
        {
            yield return LookAt(FindCell("matryoshka"));
            yield return Press(GamepadButton.South);
            yield return WaitForHands(HandsState.Opening);
            while (Hands.Box.Layer == 0)
                yield return Press(GamepadButton.South);

            yield return Reload();
            Assert.AreEqual(6, Pile.Remaining);
            Assert.AreEqual(6, Pile.Grid.BoxCount);
            Assert.IsTrue(FindCell("matryoshka").IsValid);
        }

        [UnityTest]
        public IEnumerator LockedBox_NeedsAKey_WhichComesBackWithTheBox()
        {
            yield return LookAt(FindCell("locked"));
            StringAssert.Contains("Kilitli", HudText("HandsHint"));
            yield return Press(GamepadButton.South);
            Assert.AreEqual(HandsState.Empty, Hands.State);
            Assert.AreEqual(6, Pile.Grid.BoxCount);

            SaveData save = CreateInitialSave();
            save.keys = 2;
            yield return Reload(save);
            Assert.AreEqual("2", HudText("Keys/Panel/Value"));
            yield return LookAt(FindCell("locked"));
            yield return Press(GamepadButton.South);
            Assert.AreNotEqual(HandsState.Empty, Hands.State);
            Assert.AreEqual(1, Keys.Count);

            yield return Reload();
            Assert.AreEqual(2, Keys.Count, "The box is closed again");
            yield return OpenBox("locked");
            yield return Reload();
            Assert.AreEqual(1, Keys.Count);
        }

        [UnityTest]
        public IEnumerator Keys_ComeOutOfOtherGifts()
        {
            SaveData save = CreateInitialSave();
            save.giftsUntilKey = 2;
            yield return Reload(save);
            yield return OpenBox("small");
            Assert.AreEqual(0, _keysFound);
            yield return OpenBox("small");
            Assert.AreEqual(1, _keysFound);
            Assert.AreEqual(1, Keys.Count);
        }

        [UnityTest]
        public IEnumerator TheLastLocks_OpenWithoutAKey()
        {
            yield return Reload(Create("locked", "locked"));
            yield return OpenBox("locked");
            yield return OpenBox("locked");
            Assert.AreEqual(0, Pile.Remaining);
        }

        [UnityTest]
        public IEnumerator Runner_JumpsAway_UntilItIsTired()
        {
            int hops = Pile.Config.Types[Pile.Config.IndexOfType("runner")].Hops;
            for (int i = 1; i <= hops; i++)
            {
                PileCell cell = FindCell("runner");
                yield return LookAt(cell);
                yield return new WaitForSeconds(0.7f);
                Assert.AreEqual(i, _hops);
                Assert.IsFalse(FindCell("runner").Equals(cell));
                Assert.AreEqual(6, Pile.Grid.BoxCount);
            }

            yield return LookAt(FindCell("runner"));
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(hops, _hops, "It is tired");
            yield return Press(GamepadButton.South);
            yield return TearOpen();
            Assert.AreEqual(5, Pile.Remaining);
        }

        [UnityTest]
        public IEnumerator Runner_IsCaught_ByAQuickHand()
        {
            yield return LookAt(FindCell("runner"));
            yield return Press(GamepadButton.South);
            Assert.AreNotEqual(HandsState.Empty, Hands.State);
            Assert.AreEqual(0, _hops);
        }

        /// <summary>Strong hands, because the paper of this floor is tough.</summary>
        private static SaveData Create(params string[] types)
        {
            SaveData save = CreateSave(Floor, types);
            save.upgrades = new[]
            {
                new UpgradeSave { id = "tool", level = 3 }, new UpgradeSave { id = "strength", level = 6 }
            };
            return save;
        }

        private void OnKeyFound(GiftBox box) => _keysFound++;

        private void OnGiftRanAway(PileCell from, PileCell to) => _hops++;
    }

    /// <summary>Elves dig around the boxes that belong to the player.</summary>
    public sealed class ElvesAndSpecialGiftsTests : FactorySceneTest
    {
        protected override SaveData CreateInitialSave()
        {
            SaveData save = CreateSave(3, "small", "locked", "small", "runner", "small", "star");
            save.upgrades = new[] { new UpgradeSave { id = "first_elf", level = 3 }, new UpgradeSave { id = "elf_speed", level = 2 } };

            // One box lies below a locked one.
            int locked = System.Array.IndexOf(save.pileTypes, "locked");
            int small = System.Array.IndexOf(save.pileTypes, "small");
            save.pile = save.pile.Replace($"{(char)('a' + locked)}", $"{(char)('a' + small)}{(char)('a' + locked)}");
            save.giftsLeft++;
            return save;
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator Elves_TakeEverythingElse()
        {
            Time.timeScale = 4f;
            for (float time = 0f; time < 120f && Pile.Remaining > 3; time += Time.deltaTime)
                yield return null;
            yield return new WaitForSeconds(15f);
            Time.timeScale = 1f;

            Assert.AreEqual(3, Pile.Remaining);
            Assert.IsTrue(FindCell("locked").IsValid);
            Assert.IsTrue(FindCell("runner").IsValid);
            Assert.IsTrue(FindCell("star").IsValid);
        }
    }
}
