using System.Collections;
using System.Collections.Generic;
using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>Takes boxes out of the pile and opens them in the hands with the real Open command.</summary>
    public sealed class GiftOpeningTests : FactorySceneTest
    {
        private readonly List<string> _log = new List<string>();
        private PileCell _focused;

        [SetUp]
        public void Listen()
        {
            _log.Clear();
            _focused = PileCell.None;
            GameEvents.PileFocused += OnFocused;
            GameEvents.GiftOpenStepped += OnStepped;
            GameEvents.GiftOpened += OnOpened;
        }

        [TearDown]
        public void StopListening()
        {
            GameEvents.PileFocused -= OnFocused;
            GameEvents.GiftOpenStepped -= OnStepped;
            GameEvents.GiftOpened -= OnOpened;
        }

        [UnityTest]
        public IEnumerator Box_ComesToTheHands_AndOpensStrokeByStroke(
            [Values("small", "ribboned", "giant", "star")] string typeId)
        {
            PileCell cell = FindCell(typeId);
            yield return LookAt(cell);
            Assert.IsTrue(_focused.Equals(cell));

            yield return Press(GamepadButton.South);
            Assert.AreNotEqual(HandsState.Empty, Hands.State);
            Assert.AreEqual(0, Pile.Grid.HeightOf(cell.Column), "The box has left the pile");
            Assert.AreEqual(10, Pile.Remaining, "It still counts until it is open");
            Assert.IsFalse(_focused.IsValid);

            yield return WaitForHands(HandsState.Opening);
            Transform head = Player.GetComponentInChildren<Camera>().transform;
            Assert.Less(Vector3.Distance(head.position, Hands.Box.Center), 0.6f, "Right in front of the eyes");
            Assert.Greater(Vector3.Dot(head.forward, (Hands.Box.Center - head.position).normalized), 0.9f);

            int total = Hands.Box.Type.StrokeCount;
            var expected = new List<string>();
            for (int step = 1; step <= total; step++)
            {
                expected.Add($"step {step}/{total} {GiftBox.StateAfter(step, total)}");
                yield return Press(GamepadButton.South);
                yield return new WaitForSeconds(0.1f);
            }

            expected.Add($"opened {typeId}");
            CollectionAssert.AreEqual(expected, _log);
            Assert.AreEqual(HandsState.ShowingToy, Hands.State);
            Assert.IsNotNull(Hands.Toy);
            Assert.AreEqual(9, Pile.Remaining);

            yield return new WaitForSeconds(1f);
            Assert.AreEqual(HandsState.ShowingToy, Hands.State, "The toy waits for a click");
            Assert.AreEqual(1, Pile.OutCount, "The open box waits with it");
            yield return Press(GamepadButton.South);
            yield return WaitForHands(HandsState.Empty);
            yield return new WaitForSeconds(Pile.Config.LingerSeconds + 0.1f);
            Assert.AreEqual(0, Pile.OutCount);
            Assert.AreEqual("1 / 20", HudText("Bag/Value"));
        }

        [UnityTest]
        public IEnumerator NothingRefillsThePile()
        {
            yield return OpenBox("small");
            yield return new WaitForSeconds(2f);

            Assert.AreEqual(9, Pile.Grid.BoxCount);
            Assert.AreEqual(9, Pile.Remaining);
        }

        [UnityTest]
        public IEnumerator Open_DoesNothing_WhilePaused()
        {
            yield return LookAt(FindCell("small"));

            yield return Press(GamepadButton.Start);
            yield return Press(GamepadButton.South);

            Assert.AreEqual(HandsState.Empty, Hands.State);
            Assert.AreEqual(10, Pile.Grid.BoxCount);
        }

        [UnityTest]
        public IEnumerator Holding_DoesNothing_WithoutTheUpgrade()
        {
            yield return LookAt(FindCell("small"));
            yield return Hold(new GamepadState(GamepadButton.South), 2f);

            Assert.AreEqual(HandsState.Opening, Hands.State);
            Assert.AreEqual(0, Hands.Box.Step);
        }

        [UnityTest]
        public IEnumerator Leaving_WithABoxOrAToyInTheHands_LosesNothing()
        {
            yield return LookAt(FindCell("small"));
            yield return Press(GamepadButton.South);
            yield return WaitForHands(HandsState.Opening);
            yield return Reload();
            Assert.AreEqual(10, Pile.Remaining);
            Assert.AreEqual(10, Pile.Grid.BoxCount);

            yield return LookAt(FindCell("small"));
            yield return Press(GamepadButton.South);
            yield return TearOpen();
            yield return Reload();
            Assert.AreEqual(9, Pile.Remaining);
            Assert.AreEqual("1 / 20", HudText("Bag/Value"));
        }

        private void OnFocused(PileCell cell) => _focused = cell;

        private void OnStepped(GiftBox box, int step, int totalSteps) => _log.Add($"step {step}/{totalSteps} {box.State}");

        private void OnOpened(GiftBox box, ToyType toy, double value) => _log.Add($"opened {box.Type.Id}");
    }

    /// <summary>The same with the best upgrades.</summary>
    public sealed class FastOpeningTests : FactorySceneTest
    {
        protected override SaveData CreateInitialSave()
        {
            SaveData save = base.CreateInitialSave();
            save.upgrades = new[]
            {
                new UpgradeSave { id = "tool", level = 5 }, new UpgradeSave { id = "hold", level = 4 },
                new UpgradeSave { id = "quick_hands", level = 4 }
            };
            return save;
        }

        [UnityTest]
        public IEnumerator Holding_TakesOpensAndCollects()
        {
            yield return LookAt(FindCell("giant"));
            yield return Hold(new GamepadState(GamepadButton.South), 1f);

            Assert.AreEqual(HandsState.Empty, Hands.State);
            Assert.AreEqual(9, Pile.Remaining);
            Assert.AreEqual("1 / 20", HudText("Bag/Value"));
        }
    }
}
