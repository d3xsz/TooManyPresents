using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>The paper of the opened gifts, the sack and the stove.</summary>
    public sealed class TrashTests : FactorySceneTest
    {
        private static PaperTrash Trash => Object.FindAnyObjectByType<PaperTrash>();
        private static Stove TheStove => Object.FindAnyObjectByType<Stove>();
        private static BoostSystem Boosts => Object.FindAnyObjectByType<BoostSystem>();

        [UnityTest, Timeout(60000)]
        public IEnumerator Paper_GoesIntoTheSack_AndHeatsTheStove()
        {
            Assert.AreEqual(0, Trash.OnFloor);
            yield return OpenBox("small");
            Assert.AreEqual(1, Trash.OnFloor);
            TrashHeap heap = FirstHeap();
            Assert.IsNotNull(heap);

            yield return LookAt(heap.transform.position + Vector3.up * 0.1f, Vector3.back * 1.4f);
            StringAssert.Contains("çuvala", HudText("HandsHint"));
            yield return Press(GamepadButton.South);
            Assert.AreEqual(0, Trash.OnFloor);
            Assert.AreEqual(1, Trash.InSack);
            Assert.IsFalse(heap.gameObject.activeSelf);
            Assert.AreEqual("1 / 60", HudText("Sack/Value"));

            yield return LookAt(TheStove.transform.position + TheStove.transform.forward * 0.8f + Vector3.up * 0.7f, TheStove.transform.forward * 2f);
            StringAssert.Contains("şömineye", HudText("HandsHint"));
            yield return Press(GamepadButton.South);
            Assert.AreEqual(0, Trash.InSack);
            Assert.AreEqual(1, Boosts.Active.Count);
            Assert.AreSame(Trash.Config.Heat, Boosts.Active[0].Definition);
            Assert.AreEqual(Trash.Config.SecondsPerPaper, Boosts.Active[0].SecondsLeft, 0.1f);

            // A second sack makes it burn longer, not twice.
            yield return Press(GamepadButton.South);
            Assert.AreEqual(1, Boosts.Active.Count);
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator Magnet_BringsTheBallsAround_AndTheBigSackHoldsMore()
        {
            SaveData save = CreateInitialSave();
            save.upgrades = new[] { new UpgradeSave { id = "sack", level = 1 }, new UpgradeSave { id = "magnet", level = 1 } };
            save.trash = new[]
            {
                new TrashSave { x = 3f, z = -9f, paper = 1 }, new TrashSave { x = 3.6f, z = -9f, paper = 1 },
                new TrashSave { x = 3f, z = -8.3f, paper = 1 }, new TrashSave { x = 6f, z = -9f, paper = 1 }
            };
            yield return Reload(save);
            yield return LookAt(new Vector3(3f, 0.1f, -9f), Vector3.back * 1.4f);
            yield return Press(GamepadButton.South);
            Assert.AreEqual(3, Trash.InSack, "The balls within a metre come along");
            Assert.AreEqual(1, Trash.OnFloor);
            Assert.AreEqual("3 / 90", HudText("Sack/Value"));
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator FullSack_TakesNoMore_AndEverythingIsSaved()
        {
            SaveData save = CreateInitialSave();
            save.sack = 58;
            save.trash = new[]
            {
                new TrashSave { x = 3f, z = -9f, paper = 5 },
                new TrashSave { x = -3f, z = -9f, paper = 2 }
            };
            yield return Reload(save);
            Assert.AreEqual(7, Trash.OnFloor);
            Assert.AreEqual(58, Trash.InSack);

            yield return LookAt(new Vector3(3f, 0.1f, -9f), Vector3.back * 1.4f);
            yield return Press(GamepadButton.South);
            Assert.AreEqual(60, Trash.InSack);
            Assert.AreEqual(5, Trash.OnFloor);
            yield return Press(GamepadButton.South);
            StringAssert.Contains("dolu", HudText("HandsHint"));
            Assert.AreEqual(5, Trash.OnFloor);

            yield return Reload();
            Assert.AreEqual(60, Trash.InSack);
            Assert.AreEqual(5, Trash.OnFloor);
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator MuchPaper_SlowsWalking()
        {
            float before = WalkedIn(0.5f);
            yield return Walk();
            float normal = Player.transform.position.z - before;

            SaveData save = CreateInitialSave();
            var trash = new TrashSave[30];
            for (int i = 0; i < trash.Length; i++)
                trash[i] = new TrashSave { x = 8f, z = -12f + i * 0.01f, paper = 6 };
            save.trash = trash;
            yield return Reload(save);
            before = WalkedIn(0.5f);
            yield return Walk();
            float slow = Player.transform.position.z - before;
            Assert.Less(slow, normal * 0.85f);
            Assert.Greater(slow, normal * 0.6f);
        }

        private float WalkedIn(float seconds)
        {
            Player.GetComponent<PlayerController>().Teleport(new Vector3(-6f, 0f, -11f), 0f);
            Physics.SyncTransforms();
            return Player.transform.position.z;
        }

        private IEnumerator Walk() => Hold(new GamepadState { leftStick = Vector2.up }, 1f);

        private static TrashHeap FirstHeap()
        {
            foreach (TrashHeap heap in Trash.Heaps)
            {
                if (heap.Paper > 0)
                    return heap;
            }

            return null;
        }

        private IEnumerator LookAt(Vector3 target, Vector3 offset)
        {
            Player.GetComponent<PlayerController>().Teleport(new Vector3(target.x, 0f, target.z) + offset, 0f);
            yield return new WaitForSeconds(0.1f);
            Player.GetComponentInChildren<Camera>().transform.LookAt(target);
            Physics.SyncTransforms();
            yield return null;
            yield return null;
        }
    }
}
