using System.Collections.Generic;
using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEditor;

namespace Noel.Tests.EditMode
{
    public sealed class ExtrasAssetTests
    {
        private const string Data = "Assets/_Project/Data/";

        private TextTable _texts;
        private FactoryConfig _factory;

        [SetUp]
        public void SetUp()
        {
            _texts = AssetDatabase.LoadAssetAtPath<TextTable>(Data + "Text/TextTable.asset");
            _factory = AssetDatabase.LoadAssetAtPath<FactoryConfig>(Data + "Floors/FactoryConfig.asset");
        }

        [Test]
        public void Keys_ComeOnlyOutOfGifts()
        {
            Assert.IsNull(AssetDatabase.LoadAssetAtPath<UnityEngine.Object>("Assets/_Project/Prefabs/KeyChest.prefab"), "The chest is gone");
            Assert.AreEqual(0f, AssetDatabase.LoadAssetAtPath<RequestConfig>(Data + "RequestConfig.asset").KeyShare);
            Assert.AreEqual(0, AssetDatabase.LoadAssetAtPath<GiantGiftConfig>(Data + "GiantGiftConfig.asset").Keys);
            foreach (string guid in AssetDatabase.FindAssets("t:FloorEventDefinition", new[] { Data + "Events" }))
            {
                var happening = AssetDatabase.LoadAssetAtPath<FloorEventDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                Assert.AreEqual(0, happening.KeysForAll, happening.name);
            }
        }

        [Test]
        public void EveryWish_HasAText_AndThereAreEnoughForANewGame()
        {
            var config = AssetDatabase.LoadAssetAtPath<RequestConfig>(Data + "RequestConfig.asset");
            int always = 0;
            foreach (RequestDefinition request in config.Requests)
            {
                AssertText(request.TextKey);
                Assert.Greater(request.ToysWorth, 0f, request.Id);
                if (request.IsPossible(new GameStats(), 0))
                    always++;
            }

            // One more than places, so that a new wish is never the only one left.
            Assert.Greater(always, RequestBoard.Size);
        }

        [Test]
        public void TheShelf_HasAPlaceForEveryToyOfTheGame()
        {
            var shelf = AssetDatabase.LoadAssetAtPath<ShelfConfig>(Data + "ShelfConfig.asset");
            var inGifts = new HashSet<ToyType>();
            foreach (FloorConfig floor in _factory.Floors)
            {
                foreach (GiftBoxType type in floor.Pile.Types)
                {
                    foreach (ToyDrop drop in type.Toys)
                        inGifts.Add(drop.Toy);
                }
            }

            CollectionAssert.AreEquivalent(inGifts, shelf.Toys);
            Assert.AreEqual(shelf.Toys.Count, shelf.Sets.Count * shelf.SetSize, "Every row is a whole set");
            foreach (ShelfSet set in shelf.Sets)
            {
                AssertText(set.NameKey);
                AssertText(set.TextKey);
                Assert.Greater(set.Changes.Length, 0, set.Id);
            }
        }

        [Test]
        public void EveryFloor_HasAnEventOfItsOwn()
        {
            var events = new HashSet<FloorEventDefinition>();
            foreach (FloorConfig floor in _factory.Floors)
            {
                Assert.IsNotNull(floor.Event, floor.name);
                Assert.IsTrue(events.Add(floor.Event), floor.name);
                AssertText(floor.Event.NameKey);
                AssertText(floor.Event.StartKey);
                Assert.IsTrue(floor.Event.Count > 0 || floor.Event.Boost != null, floor.name);
            }
        }

        [Test]
        public void Boosts_SurviveNewUpgrades_AndGoAway()
        {
            var stats = new GameStats();
            stats.Set(StatId.StrokePower, 3f);
            stats.Boost(StatId.StrokePower, StatChange.Add, 1f);
            stats.Boost(StatId.StrokePower, StatChange.Multiply, 2f);
            Assert.AreEqual(8f, stats.Get(StatId.StrokePower));
            stats.Reset();
            stats.Set(StatId.StrokePower, 5f);
            Assert.AreEqual(12f, stats.Get(StatId.StrokePower));
            stats.ResetBoosts();
            Assert.AreEqual(5f, stats.Get(StatId.StrokePower));
        }

        [Test]
        public void TheMeanToy_IsTheSameOnEveryFloor_AsTheGameIsBalancedFor()
        {
            double first = _factory.Floors[0].Pile.MeanToyValue();
            Assert.That(first, Is.InRange(3d, 5d));
            foreach (FloorConfig floor in _factory.Floors)
                Assert.That(floor.Pile.MeanToyValue(), Is.InRange(first * 0.99d, first * 1.5d), floor.name);
        }

        [Test]
        public void Trash_HasItsTexts_AndSlowsWalkingOnlyWhenMessy()
        {
            var config = AssetDatabase.LoadAssetAtPath<TrashConfig>(Data + "TrashConfig.asset");
            Assert.IsNotNull(config.Heat);
            AssertText(config.Heat.NameKey);
            AssertText(config.Heat.TextKey);
            foreach (string key in new[] { "hud.sack", "hint.trash", "hint.sack_full", "hint.stove", "hint.stove_empty", "trash.messy", "trash.sack_full", "trash.sack_empty" })
                AssertText(key);

            Assert.AreEqual(1f, config.WalkFactor(0));
            Assert.AreEqual(1f, config.WalkFactor(30));
            Assert.Less(config.WalkFactor(100), 1f);
            Assert.AreEqual(0.75f, config.WalkFactor(1000), 1e-5f);
            Assert.IsFalse(config.IsMessy(39));
            Assert.IsTrue(config.IsMessy(40));
        }

        private void AssertText(string key) => Assert.AreNotEqual(key, _texts.Get(key));
    }
}
