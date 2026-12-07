using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    public sealed class GiftPileTests : FactorySceneTest
    {
        // A new game on the first floor.
        protected override SaveData CreateInitialSave() => null;

        [UnityTest]
        public IEnumerator NewGame_HasEveryGiftFromTheStart()
        {
            Assert.AreEqual(1200, Pile.Remaining);
            Assert.AreEqual(1200, Pile.Grid.BoxCount);
            Assert.AreEqual("1200", HudText("GiftsLeft/Panel/Value"));
            Assert.AreEqual(0, Object.FindObjectsByType<GiftBox>().Length, "Boxes in the pile are only data");

            int drawn = Object.FindAnyObjectByType<PileView>().DrawnCount;
            Assert.That(drawn, Is.InRange(300, 1100), "Only the skin of the pile is drawn");

            yield return new WaitForSeconds(1.5f);
            Assert.AreEqual(1f, GiftsLeftBar(), 0.01f, "The bar starts full and shrinks");
        }

        [UnityTest]
        public IEnumerator PlayerStartsOutsideThePile_AndCanReachIt()
        {
            yield return Hold(new UnityEngine.InputSystem.LowLevel.GamepadState { leftStick = Vector2.up }, 4.5f);

            Transform head = Player.GetComponentInChildren<Camera>().transform;
            Assert.IsTrue(Physics.Raycast(head.position, head.forward, out RaycastHit hit, 3.5f));
            Assert.IsTrue(Pile.TryGetCell(hit, out PileCell cell));
            Assert.Less(cell.Layer, Pile.Grid.HeightOf(cell.Column));
            Assert.AreEqual("Bir hediyeye tıkla ve al", HudText("HandsHint"));
        }

        [UnityTest]
        public IEnumerator TakingFromTheMiddle_LetsTheBoxesAboveFall()
        {
            yield return Hold(new UnityEngine.InputSystem.LowLevel.GamepadState { leftStick = Vector2.up }, 4.5f);
            Transform head = Player.GetComponentInChildren<Camera>().transform;
            Assert.IsTrue(Physics.Raycast(head.position, head.forward, out RaycastHit hit, 3.5f));
            Assert.IsTrue(Pile.TryGetCell(hit, out PileCell cell));
            int height = Pile.Grid.HeightOf(cell.Column);

            yield return Press(UnityEngine.InputSystem.LowLevel.GamepadButton.South);
            yield return new WaitForSeconds(1f);

            Assert.AreEqual(1199, Pile.Grid.BoxCount);
            Assert.LessOrEqual(Pile.Grid.HeightOf(cell.Column), height + 1);
        }

        [UnityTest]
        public IEnumerator Reload_KeepsEveryBox()
        {
            yield return new WaitForSeconds(0.5f);
            string before = Pile.Grid.Encode();

            yield return Reload();

            Assert.AreEqual(before, Pile.Grid.Encode());
        }

        /// <summary>Empties the whole pile in fast forward, box by box like a helper does it.</summary>
        [UnityTest, Timeout(180000)]
        public IEnumerator WholePile_CanBeOpened()
        {
            yield return Reload(new SaveData { floor = LastFloor, giftsLeft = 10000 });
            int created = Object.FindObjectsByType<GiftBox>(FindObjectsInactive.Include).Length;
            int opened = 0;
            void Count(GiftBox box, ToyType toy, double value) => opened++;

            GameEvents.GiftOpened += Count;
            Time.timeScale = 20f;
            try
            {
                float deadline = Time.realtimeSinceStartup + 150f;
                float next = 0f;
                int column = 0;
                while (Pile.Grid.BoxCount > 0 && Time.realtimeSinceStartup < deadline)
                {
                    // As many as the pool has room for while the opened ones are still falling apart.
                    for (int i = 0; i < 12 && Time.time >= next && Pile.Grid.BoxCount > 0; i++)
                    {
                        do
                            column = (column + 7) % Pile.Grid.ColumnCount;
                        while (Pile.Grid.HeightOf(column) == 0);

                        GiftBox box = Pile.Take(new PileCell(column, Pile.Grid.HeightOf(column) - 1));
                        box.Prepare(20f, false);
                        box.Stroke();
                    }

                    if (Time.time >= next)
                        next = Time.time + 0.65f;
                    yield return null;
                }

                yield return new WaitForSeconds(2f);
            }
            finally
            {
                Time.timeScale = 1f;
                GameEvents.GiftOpened -= Count;
            }

            Assert.AreEqual(0, Pile.Remaining);
            Assert.AreEqual(10000, opened);
            Assert.AreEqual(0, Object.FindObjectsByType<GiftBox>().Length, "No box may be left over");
            Assert.AreEqual(created, Object.FindObjectsByType<GiftBox>(FindObjectsInactive.Include).Length,
                "Playing must not create boxes");
            Assert.AreEqual(0, Object.FindAnyObjectByType<PileView>().DrawnCount);
            Assert.AreEqual("0", HudText("GiftsLeft/Panel/Value"));
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(0f, GiftsLeftBar(), 0.01f);
        }

        private static float GiftsLeftBar() =>
            ((RectTransform)HudElement("GiftsLeft/Panel/BarTrack/Inside/Bar")).anchorMax.x;
    }
}
