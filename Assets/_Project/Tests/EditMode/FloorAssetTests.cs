using System.Collections.Generic;
using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEditor;

namespace Noel.Tests.EditMode
{
    public sealed class FloorAssetTests
    {
        private FactoryConfig _factory;

        [SetUp]
        public void SetUp() =>
            _factory = AssetDatabase.LoadAssetAtPath<FactoryConfig>("Assets/_Project/Data/Floors/FactoryConfig.asset");

        [Test]
        public void EveryFloor_HasANameAndIsHarderAndRicherThanTheOneAbove()
        {
            var texts = AssetDatabase.LoadAssetAtPath<TextTable>("Assets/_Project/Data/Text/TextTable.asset");
            Assert.AreEqual(5, _factory.Floors.Count);
            for (int i = 0; i < _factory.Floors.Count; i++)
            {
                FloorConfig floor = _factory.Floors[i];
                Assert.AreNotEqual(floor.NameKey, texts.Get(floor.NameKey));
                if (i == 0)
                    continue;

                FloorConfig above = _factory.Floors[i - 1];
                Assert.Greater(floor.ToyValue, above.ToyValue);
                Assert.Greater(floor.Toughness, above.Toughness);
                Assert.Greater(floor.Pile.TotalGifts, above.Pile.TotalGifts);
            }
        }

        /// <summary>The balance of a floor is its factor alone; its toys only look different.</summary>
        [Test]
        public void EveryFloor_HasTheSameBoxes_WithTheSameAverageValue()
        {
            PileConfig first = _factory.Floors[0].Pile;
            foreach (FloorConfig floor in _factory.Floors)
            {
                foreach (GiftBoxType expected in first.Types)
                {
                    int index = floor.Pile.IndexOfType(expected.Id);
                    Assert.GreaterOrEqual(index, 0, $"{floor.name} {expected.Id}");
                    GiftBoxType type = floor.Pile.Types[index];
                    Assert.AreEqual(expected.Weight, type.Weight, type.name);
                    Assert.AreEqual(expected.StrokeCount, type.StrokeCount, type.name);
                    Assert.AreEqual(expected.BlastCount, type.BlastCount, type.name);
                    Assert.AreEqual(AverageValue(expected), AverageValue(type), 1e-6, type.name);
                }
            }
        }

        [Test]
        public void EveryFloor_BringsNewPaperAndNewToys()
        {
            var known = new HashSet<ToyType>();
            foreach (FloorConfig floor in _factory.Floors)
            {
                int before = known.Count;
                foreach (GiftBoxType type in floor.Pile.Types)
                {
                    foreach (GiftLook look in type.Looks)
                        Assert.IsTrue(look.Wrap.enableInstancing && look.Ribbon.enableInstancing, type.name);
                    foreach (ToyDrop drop in type.Toys)
                        known.Add(drop.Toy);
                }

                Assert.GreaterOrEqual(known.Count - before, 5, floor.name);
            }
        }

        private static double AverageValue(GiftBoxType type)
        {
            double value = 0d;
            double weight = 0d;
            foreach (ToyDrop drop in type.Toys)
            {
                value += drop.Toy.Value * drop.Weight;
                weight += drop.Weight;
            }

            return value / weight;
        }
    }
}
