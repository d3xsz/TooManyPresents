using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>The last ten gifts: the Golden Gift lies open and leads to the ending.</summary>
    public sealed class EndingTests : FactorySceneTest
    {
        protected override SaveData CreateInitialSave()
        {
            SaveData save = CreateSave(LastFloor,
                "small", "ribboned", "small", "star", "small", "giant", "ribboned", "small", "star", "ribboned");
            save.upgrades = StrongHands();
            save.openedBefore = 500;
            save.goldenSeed = 77;
            save.playSeconds = 3725d;
            return save;
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator GoldenGift_OpensTheDoor_ShowsTheEnding_AndLetsThePlayerGoOn()
        {
            var golden = Object.FindAnyObjectByType<GoldenGiftController>();
            Assert.IsTrue(golden.HasAppeared);
            Assert.IsFalse(Outside.activeInHierarchy);

            yield return OpenBox("small");
            yield return OpenGoldenGift();

            var gate = Object.FindAnyObjectByType<PlayerInputGate>();
            Transform panel = Object.FindAnyObjectByType<EndingSequence>().transform.Find("Panel");
            Vector3 position = Player.position;
            yield return Hold(new GamepadState { leftStick = Vector2.left }, 0.5f);
            Assert.Less(Vector3.Distance(position, Player.position), 0.2f, "The ending holds the player");
            yield return Press(GamepadButton.Start);
            Assert.IsFalse(gate.IsPaused);

            for (float time = 0f; !panel.gameObject.activeInHierarchy && time < 40f; time += Time.deltaTime)
                yield return null;
            Assert.IsTrue(panel.gameObject.activeInHierarchy);
            Assert.IsTrue(Outside.activeInHierarchy);
            Assert.Greater(Player.position.z, 16f, "Santa is outside");
            Assert.AreEqual("Açılan hediye: 10491", Text(panel, "Gifts"));
            StringAssert.StartsWith("Süre: 1:02:", Text(panel, "Time"));
            Assert.IsTrue(golden.IsFinished);

            yield return Press(GamepadButton.South);
            yield return new WaitForSeconds(2f);
            Assert.IsFalse(panel.gameObject.activeInHierarchy);
            Assert.Less(Player.position.z, 14f, "Back inside");

            // The player can walk and open again, but not leave through the open door.
            yield return OpenBox("small");
            Player.GetComponent<PlayerController>().Teleport(new Vector3(0f, 0f, 11f), 0f);
            yield return Hold(new GamepadState { leftStick = Vector2.up }, 2.5f);
            Assert.That(Player.position.z, Is.InRange(13f, 15.5f));

            yield return Reload();
            golden = Object.FindAnyObjectByType<GoldenGiftController>();
            Assert.IsTrue(golden.IsFinished);
            Assert.IsFalse(golden.HasAppeared);
            Assert.IsTrue(Outside.activeInHierarchy, "The door stays open");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator LeavingDuringTheEnding_BringsTheGoldenGiftBack()
        {
            yield return OpenGoldenGift();
            yield return new WaitForSeconds(1f);

            yield return Reload();

            var golden = Object.FindAnyObjectByType<GoldenGiftController>();
            Assert.IsFalse(golden.IsFinished);
            Assert.IsTrue(golden.HasAppeared);
        }

        private IEnumerator OpenGoldenGift()
        {
            var gift = Object.FindAnyObjectByType<GoldenGift>();
            Vector3 target = gift.transform.position;
            Player.GetComponent<PlayerController>().Teleport(new Vector3(target.x, 0f, target.z - 1.8f), 0f);
            yield return new WaitForSeconds(0.1f);
            Player.GetComponentInChildren<Camera>().transform.LookAt(target + Vector3.up * 0.3f);
            yield return null;
            yield return null;

            for (int step = 1; step <= 7; step++)
            {
                Assert.IsTrue(gift.CanOpen, $"Step {step}");
                yield return Press(GamepadButton.South);
                yield return new WaitForSeconds(0.4f);
            }

            Assert.IsFalse(gift.CanOpen);
        }

        private static GameObject Outside =>
            Object.FindAnyObjectByType<FactoryDoor>().transform.Find("Outside").gameObject;

        private static string Text(Transform parent, string name) => parent.Find(name).GetComponent<TMP_Text>().text;
    }
}
