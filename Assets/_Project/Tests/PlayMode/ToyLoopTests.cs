using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>The whole loop: the last toy fills the bag, the grinder turns the toys into Joy.</summary>
    public sealed class ToyLoopTests : FactorySceneTest
    {
        // One toy is missing. The wait for nineteen more clicks is not what is tested here.
        protected override SaveData CreateInitialSave()
        {
            SaveData save = base.CreateInitialSave();
            save.bag = new[]
            {
                new ToySave { id = "cookie", count = 15, value = 15d }, new ToySave { id = "bell", count = 4, value = 8d }
            };
            return save;
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator FullBag_RefusesBoxes_AndTheGrinderPays()
        {
            Assert.AreEqual("19 / 20", HudText("Bag/Value"));
            yield return OpenBox("small");
            double value = 23d + LastToyValue;
            Assert.AreEqual("20 / 20", HudText("Bag/Value"));

            int refused = 0;
            void OnRefused() => refused++;
            GameEvents.BagRefused += OnRefused;
            yield return LookAt(FindCell("small"));
            yield return Press(GamepadButton.South);
            GameEvents.BagRefused -= OnRefused;
            Assert.AreEqual(1, refused);
            Assert.AreEqual(HandsState.Empty, Hands.State);
            StringAssert.Contains("doldu", HudText("HandsHint"));

            var grinder = Object.FindAnyObjectByType<ToyGrinder>();
            yield return LookAtGrinder(grinder);
            yield return Press(GamepadButton.South);
            for (float time = 0f; !grinder.IsGrinding && time < 10f; time += Time.deltaTime)
                yield return null;
            Assert.IsTrue(grinder.IsGrinding);
            Assert.AreEqual("0 / 20", HudText("Bag/Value"));
            Assert.AreEqual("0", HudText("Joy/Value"), "It pays when it is done");

            yield return new WaitForSeconds(6.3f);
            Assert.IsFalse(grinder.IsGrinding);
            Assert.AreEqual(value.ToString(), HudText("Joy/Value"));
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator TooFewToys_Wait_AndSurviveAReload()
        {
            var grinder = Object.FindAnyObjectByType<ToyGrinder>();
            yield return LookAtGrinder(grinder);
            yield return Press(GamepadButton.South);
            yield return new WaitForSeconds(4f);

            Assert.IsFalse(grinder.IsGrinding);
            Assert.AreEqual(19, grinder.Loaded);

            yield return Reload();
            grinder = Object.FindAnyObjectByType<ToyGrinder>();
            Assert.AreEqual(19, grinder.Loaded);
            Assert.AreEqual("0 / 20", HudText("Bag/Value"));
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator WalkingAway_StopsTheEmptying_AndKeepsTheRest()
        {
            var grinder = Object.FindAnyObjectByType<ToyGrinder>();
            yield return LookAtGrinder(grinder);
            yield return Press(GamepadButton.South);
            while (grinder.Loaded < 3)
                yield return null;

            yield return LookAt(FindCell("small"));
            Assert.IsFalse(grinder.IsFeeding, "The pile is too far away");
            int loaded = grinder.Loaded;
            Assert.Less(loaded, 19);
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(loaded, grinder.Loaded);
            Assert.AreEqual($"{19 - loaded} / 20", HudText("Bag/Value"));

            yield return LookAtGrinder(grinder);
            yield return Press(GamepadButton.South);
            yield return new WaitForSeconds(3f);
            Assert.AreEqual(19, grinder.Loaded);
            Assert.AreEqual("0 / 20", HudText("Bag/Value"));
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator EmptyingTheBag_LeavesNoHandForABox()
        {
            var grinder = Object.FindAnyObjectByType<ToyGrinder>();
            yield return LookAt(FindCell("small"));

            // The pile is in reach, and so is the machine: it stands right behind the player.
            grinder.transform.position = Player.transform.position - Player.transform.forward * 2f;
            grinder.Open();
            yield return Press(GamepadButton.South);
            Assert.IsTrue(grinder.IsFeeding);
            Assert.AreEqual(HandsState.Empty, Hands.State);

            yield return new WaitForSeconds(3f);
            Assert.IsFalse(grinder.IsFeeding);
            yield return Press(GamepadButton.South);
            Assert.AreNotEqual(HandsState.Empty, Hands.State);
        }

        private IEnumerator LookAtGrinder(ToyGrinder grinder)
        {
            Vector3 position = grinder.transform.position + grinder.transform.forward * 2f;
            Player.GetComponent<PlayerController>().Teleport(position, 0f);
            yield return new WaitForSeconds(0.1f);
            Player.GetComponentInChildren<Camera>().transform.LookAt(grinder.transform.position + Vector3.up);
            yield return null;
            yield return null;
            Assert.IsTrue(grinder.CanOpen);
        }
    }
}
