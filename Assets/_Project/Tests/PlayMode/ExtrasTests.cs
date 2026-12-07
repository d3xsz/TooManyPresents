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
    /// <summary>The giant gift, the wishes of the elves, the toy shelf and the floor events.</summary>
    public sealed class ExtrasTests : FactorySceneTest
    {
        private static KeyRing Keys => Object.FindAnyObjectByType<KeyRing>();
        private static BoostSystem Boosts => Object.FindAnyObjectByType<BoostSystem>();
        private static RequestBoard Board => Object.FindAnyObjectByType<RequestBoard>();
        private static ToyShelf Shelf => Object.FindAnyObjectByType<ToyShelf>();
        private static ToyGrinder Grinder => Object.FindAnyObjectByType<ToyGrinder>();
        private static FloorEventSystem Events => Object.FindAnyObjectByType<FloorEventSystem>();

        [UnityTest, Timeout(60000)]
        public IEnumerator GiantGift_FallsOntoTheHatch_AndGivesToys()
        {
            yield return Reload(new SaveData { giftsLeft = 0, upgrades = StrongHands(("hold", 4)) });
            var gift = Object.FindAnyObjectByType<GiantGift>();
            var hatch = Object.FindAnyObjectByType<ChimneyHatch>();
            yield return new WaitForSeconds(2f);
            Assert.AreEqual(GiantGiftState.Standing, gift.State);
            Assert.IsFalse(hatch.IsFree);

            yield return LookAt(new Vector3(0f, 1.2f, 0f), Vector3.back * 3f);
            StringAssert.Contains("Dev Hediye", HudText("HandsHint"));
            int strokes = 0;
            void OnStepped(float progress) => strokes++;
            GameEvents.GiantGiftStepped += OnStepped;
            yield return Hold(new GamepadState(GamepadButton.South), 6f);
            GameEvents.GiantGiftStepped -= OnStepped;
            Assert.Greater(strokes, 15, "Even the best hands need a while");
            yield return new WaitForSeconds(2f);
            Assert.IsTrue(gift.IsGone);
            Assert.IsTrue(hatch.IsFree);
            Assert.AreEqual(0, Keys.Count, "Keys come only out of gifts");

            yield return Reload();
            yield return new WaitForSeconds(1.5f);
            Assert.IsTrue(Object.FindAnyObjectByType<GiantGift>().IsGone, "It does not come back");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator Wish_CountsGifts_AndPaysAtTheBoard()
        {
            SaveData save = CreateInitialSave();
            save.requests = new[] { new RequestSave { id = "hand", amount = 2, progress = 1, joy = 500 } };
            yield return Reload(save);
            Assert.AreEqual("1 / 2", HudText("Requests/Progress_0"));
            Assert.AreEqual("Elinle 2 hediye aç", HudText("Requests/Line_0"));
            for (int i = 0; i < RequestBoard.Size; i++)
                Assert.IsTrue(Board[i].Exists, "Empty places are filled");

            yield return OpenBox("small");
            Assert.IsTrue(Board[0].IsDone);
            Assert.AreEqual("Ödülün panoda", HudText("Requests/Line_0"));
            yield return LookAt(Board.transform.Find("Note_0").position + Vector3.down * 0.5f, Vector3.right * 2f);
            double joy = Object.FindAnyObjectByType<EconomySystem>().Wallet.Get(CurrencyId.Joy);
            yield return Press(GamepadButton.South);
            Assert.AreEqual(joy + 500, Object.FindAnyObjectByType<EconomySystem>().Wallet.Get(CurrencyId.Joy), 1e-6);
            Assert.AreEqual(0, Keys.Count);
            Assert.IsFalse(Board[0].Exists);

            yield return Reload();
            Assert.IsTrue(Board[0].Exists, "The next wish");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator NewToy_WaitsUntilThePlayerPutsItOnTheShelf()
        {
            Assert.AreEqual(0, Shelf.Found);
            yield return OpenBox("small");
            int place = Shelf.Config.IndexOf(LastToy);
            Assert.AreEqual(0, Shelf.Found);
            Assert.AreEqual(1, Shelf.Waiting);
            Assert.IsTrue(Shelf.IsWaiting(place));
            Assert.AreEqual(0f, Shelf.Bonus);

            // Still waiting after a break.
            yield return Reload();
            Assert.IsTrue(Shelf.IsWaiting(place));

            Transform slot = Shelf.transform.Find("Toy_" + place);
            yield return LookAt(slot.position + Vector3.up * 0.05f, Shelf.transform.forward * 1.6f);
            StringAssert.Contains("rafa koy", HudText("HandsHint"));
            yield return Press(GamepadButton.South);
            Assert.AreEqual(1, Shelf.Found);
            Assert.AreEqual(0, Shelf.Waiting);
            Assert.AreEqual(Shelf.Config.ToyBonus, Shelf.Bonus, 1e-5f);
            yield return new WaitForSeconds(1.5f);
            Assert.AreSame(LastToy.Materials[0], slot.GetComponent<MeshRenderer>().sharedMaterials[0], "It has arrived");

            yield return Reload();
            Assert.AreEqual(1, Shelf.Found);
            Assert.IsTrue(Shelf.IsFound(place));
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator FullRow_CompletesItsSet_AndBringsItsBonus()
        {
            SaveData save = CreateInitialSave();
            var config = Shelf.Config;
            save.shelf = new[] { config.Toys[0].Id, config.Toys[1].Id, config.Toys[2].Id, config.Toys[3].Id };
            save.shelfWaiting = new[] { config.Toys[4].Id };
            yield return Reload(save);
            Assert.AreEqual("0 / 20", HudText("Bag/Value"));
            int done = -1;
            void OnDone(int set) => done = set;
            GameEvents.ShelfSetCompleted += OnDone;
            Shelf.transform.Find("Toy_4").GetComponent<ShelfPlace>().Open();
            GameEvents.ShelfSetCompleted -= OnDone;
            Assert.AreEqual(0, done);
            Assert.AreEqual(1, Shelf.SetsDone);
            yield return null;
            Assert.AreEqual("0 / 24", HudText("Bag/Value"));
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator EveryFloor_HasAnEvent_WhoseTargetsCanBeCaught([Values(0, 1, 2, 3, 4)] int floor)
        {
            yield return Reload(CreateSave(floor, "small", "small"));
            Events.Begin();
            yield return new WaitForSeconds(0.5f);
            Assert.IsTrue(Events.IsRunning);
            Assert.IsTrue(HudElement("Boosts/Row_0").gameObject.activeSelf);
            if (Events.Count == 0)
            {
                Assert.AreEqual(1, Boosts.Active.Count);
                yield break;
            }

            EventTarget[] targets = Object.FindObjectsByType<EventTarget>();
            Assert.AreEqual(Events.Count, targets.Length);

            // Stars have to come down first.
            yield return new WaitForSeconds(Events.Event.Path == TargetPath.Fall ? 8f : 0f);
            Wallet wallet = Object.FindAnyObjectByType<EconomySystem>().Wallet;
            double joy = wallet.Get(CurrencyId.Joy);
            Transform eye = Player.GetComponentInChildren<Camera>().transform;
            float deadline = Time.time + 8f;
            while (Events.Caught == 0 && Time.time < deadline)
            {
                EventTarget target = targets[0];
                Vector3 outwards = new Vector3(target.Center.x, 0f, target.Center.z);
                Player.GetComponent<PlayerController>().Teleport(outwards - outwards.normalized * 2f, 0f);
                yield return null;
                eye.LookAt(target.Center);
                Physics.SyncTransforms();
                yield return Press(GamepadButton.South);
            }

            Assert.AreEqual(1, Events.Caught);
            Assert.Greater(wallet.Get(CurrencyId.Joy), joy, "A catch pays Joy at once");
            int left = Object.FindAnyObjectByType<GiftPile>().Remaining;
            yield return new WaitForSeconds(Events.Event.DiveSeconds + 1.5f);
            Assert.Less(Object.FindAnyObjectByType<GiftPile>().Remaining, left, "The caught one dives into the pile and blasts it open");
            foreach (EventTarget target in targets)
            {
                while (target.CanOpen)
                    target.Open();
            }

            Assert.IsFalse(Events.IsRunning, "All are caught");
            Assert.AreEqual(0, Keys.Count, "Keys come only out of gifts");
        }

        [UnityTest]
        public IEnumerator CollectionBook_TurnsPagesWithPictures_AndCloses()
        {
            yield return Reload(CreateSave(0, "small", "small"));
            var book = Object.FindAnyObjectByType<CollectionBook>();
            book.Open();
            yield return null;
            Assert.IsTrue(HudElement("Book/Panel").gameObject.activeSelf);
            Assert.IsTrue(HudElement("Book/Panel/Cover/LeftPage/Intro").gameObject.activeSelf);
            Assert.IsFalse(HudElement("Book/Panel/Cover/LeftPage/Set").gameObject.activeSelf);
            Assert.IsNotNull(HudElement("Book/Panel/Cover/RightPage/Set/Toy_0/Frame/Picture").GetComponent<UnityEngine.UI.Image>().sprite);

            yield return Press(GamepadButton.DpadRight);
            Assert.AreEqual(1, book.Spread, "The pad turns a page");
            Assert.IsFalse(HudElement("Book/Panel/Cover/LeftPage/Intro").gameObject.activeSelf);
            Assert.IsTrue(HudElement("Book/Panel/Cover/LeftPage/Set").gameObject.activeSelf);
            Vector3 start = Player.transform.position;
            yield return Press(GamepadButton.DpadRight);
            yield return Press(GamepadButton.DpadRight);
            yield return Press(GamepadButton.DpadRight);
            Assert.AreEqual(book.Spreads - 1, book.Spread, "It stops at the last page");
            Assert.AreEqual(start, Player.transform.position, "The player stands while reading");

            yield return Press(GamepadButton.East);
            Assert.IsFalse(book.IsOpen);
            Assert.IsFalse(HudElement("Book/Panel").gameObject.activeSelf);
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
