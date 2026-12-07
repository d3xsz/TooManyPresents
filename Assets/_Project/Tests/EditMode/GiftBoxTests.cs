using System.Collections.Generic;
using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using NUnit.Framework;
using UnityEditor;

namespace Noel.Tests.EditMode
{
    public sealed class GiftBoxTests
    {
        private static readonly string[] TypeNames = { "Small", "Ribboned", "Giant", "Star", "Blast", "Matryoshka", "Locked", "Runner" };

        [TestCase(0, 6, GiftBoxState.Closed)]
        [TestCase(1, 6, GiftBoxState.RibbonCut)]
        [TestCase(2, 6, GiftBoxState.Torn)]
        [TestCase(5, 6, GiftBoxState.Torn)]
        [TestCase(6, 6, GiftBoxState.Opened)]
        [TestCase(1, 2, GiftBoxState.RibbonCut)]
        [TestCase(2, 2, GiftBoxState.Opened)]
        [TestCase(1, 1, GiftBoxState.Opened)]
        public void StateAfter_GoesFromRibbonToLid(int step, int totalSteps, GiftBoxState expected)
        {
            Assert.AreEqual(expected, GiftBox.StateAfter(step, totalSteps));
        }

        [TestCase(1f, 6, 14)]
        [TestCase(1.5f, 4, 10)]
        [TestCase(2f, 3, 7)]
        [TestCase(3f, 2, 5)]
        [TestCase(14f, 1, 1)]
        [TestCase(100f, 1, 1)]
        public void BetterTools_NeedFewerStrokes(float power, int smallSteps, int giantSteps)
        {
            Assert.AreEqual(smallSteps, GiftBox.StepsFor(LoadType("Small"), power));
            Assert.AreEqual(giantSteps, GiftBox.StepsFor(LoadType("Giant"), power));
        }

        [Test]
        public void Paper_ComesOffLittleByLittle_AndIsGoneAtTheEnd([Values(1, 2, 3, 6, 14)] int totalSteps)
        {
            int previous = 0;
            for (int step = 1; step <= totalSteps; step++)
            {
                int ripped = GiftBoxView.RippedAfter(step, totalSteps, 10);
                Assert.GreaterOrEqual(ripped, previous);
                if (step == 1 && totalSteps > 1)
                    Assert.AreEqual(0, ripped, "The first stroke is for the ribbon");
                previous = ripped;
            }

            Assert.AreEqual(10, previous);
        }

        [Test]
        public void Flaps_OpenAfterThePaper_AndAreOpenAtTheEnd([Values(1, 2, 3, 6, 14)] int totalSteps)
        {
            float previous = 0f;
            for (int step = 1; step <= totalSteps; step++)
            {
                float openness = GiftBoxView.OpennessAfter(step, totalSteps, 0.4f);
                Assert.GreaterOrEqual(openness, previous);
                if (openness > 0f)
                    Assert.AreEqual(10, GiftBoxView.RippedAfter(step, totalSteps, 10), "The paper is off first");
                if (step < totalSteps)
                    Assert.LessOrEqual(openness, 0.4f);
                previous = openness;
            }

            Assert.AreEqual(1f, previous);
        }

        [Test]
        public void TypeAssets_AreComplete([ValueSource(nameof(TypeNames))] string name)
        {
            GiftBoxType type = LoadType(name);
            Assert.IsNotEmpty(type.Id);
            Assert.IsNotNull(type.Prefab);
            Assert.Greater(type.Shapes.Length, 0);
            foreach (GiftShape shape in type.Shapes)
            {
                Assert.AreEqual(3, shape.Mesh.subMeshCount, shape.name);
                Assert.AreEqual(2, shape.RibbonMesh.subMeshCount, shape.name);
                UnityEngine.Bounds paper = shape.Mesh.GetSubMesh(0).bounds;
                Assert.AreEqual(0f, paper.min.y, 0.01f, shape.name);
                Assert.AreEqual(shape.Size.y, paper.max.y, 0.01f, shape.name);
                Assert.That(paper.size.x - shape.Size.x, Is.InRange(-0.01f, 0.2f), shape.name);
                Assert.That(paper.size.z - shape.Size.z, Is.InRange(-0.01f, 0.2f), shape.name);

                float cell = AssetDatabase.LoadAssetAtPath<PileConfig>("Assets/_Project/Data/Floors/5_GroundFloor_Pile.asset").CellSize;
                Assert.LessOrEqual(UnityEngine.Mathf.Max(shape.Size.x, shape.Size.z) * type.Size, cell * 1.04f, shape.name);
            }

            Assert.Greater(type.StrokeCount, 0);
            Assert.Greater(type.Weight, 0f);
            Assert.Greater(type.Looks.Length, 0);
            foreach (GiftLook look in type.Looks)
            {
                Assert.IsTrue(look.Wrap.enableInstancing, look.Wrap.name);
                Assert.IsTrue(look.Ribbon.enableInstancing, look.Ribbon.name);
            }

            Assert.Greater(type.Toys.Count, 0);
            foreach (ToyDrop drop in type.Toys)
                Assert.Greater(drop.Weight, 0f);
        }

        [Test]
        public void Toys_AreComplete_AndHaveNames()
        {
            var texts = AssetDatabase.LoadAssetAtPath<TextTable>("Assets/_Project/Data/Text/TextTable.asset");
            var ids = new HashSet<string>();
            foreach (string guid in AssetDatabase.FindAssets("t:ToyType"))
            {
                var toy = AssetDatabase.LoadAssetAtPath<ToyType>(AssetDatabase.GUIDToAssetPath(guid));
                Assert.IsTrue(ids.Add(toy.Id), toy.Id);
                Assert.Greater(toy.Value, 0d, toy.Id);
                Assert.AreNotEqual(toy.NameKey, texts.Get(toy.NameKey));
                Assert.AreEqual(toy.Mesh.subMeshCount, toy.Materials.Length, toy.Id);
                foreach (UnityEngine.Material material in toy.Materials)
                    Assert.IsNotNull(material, toy.Id);

                UnityEngine.Bounds bounds = toy.Mesh.bounds;
                Assert.AreEqual(0f, bounds.center.magnitude, 0.01f, toy.Id);
                Assert.AreEqual(1f, UnityEngine.Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z), 0.01f, toy.Id);
            }

            Assert.GreaterOrEqual(ids.Count, 13);
        }

        [Test]
        public void PickToy_FollowsWeights_AndAcceptsEveryRoll()
        {
            GiftBoxType type = LoadType("Small");
            const int rolls = 20000;
            var counts = new Dictionary<ToyType, int>();
            for (int i = 0; i < rolls; i++)
            {
                ToyType toy = type.PickToy((i + 0.5f) / rolls);
                counts[toy] = counts.TryGetValue(toy, out int count) ? count + 1 : 1;
            }

            float total = 0f;
            foreach (ToyDrop drop in type.Toys)
                total += drop.Weight;
            foreach (ToyDrop drop in type.Toys)
                Assert.AreEqual(drop.Weight / total, counts[drop.Toy] / (float)rolls, 0.001f, drop.Toy.Id);
            Assert.IsNotNull(type.PickToy(1f));
        }

        [Test]
        public void BiggerBoxes_HoldBetterToys()
        {
            Assert.That(AverageValue("Small"), Is.InRange(1.5d, 2.5d));
            Assert.That(AverageValue("Ribboned"), Is.InRange(4d, 6.5d));
            Assert.That(AverageValue("Giant"), Is.InRange(18d, 30d));
            Assert.That(AverageValue("Star"), Is.InRange(12d, 18d));
        }

        private static double AverageValue(string name)
        {
            double value = 0d;
            double weight = 0d;
            foreach (ToyDrop drop in LoadType(name).Toys)
            {
                value += drop.Toy.Value * drop.Weight;
                weight += drop.Weight;
            }

            return value / weight;
        }

        private static GiftBoxType LoadType(string name)
        {
            var type = AssetDatabase.LoadAssetAtPath<GiftBoxType>($"Assets/_Project/Data/GiftBoxTypes/{name}.asset");
            Assert.IsNotNull(type, name);
            return type;
        }
    }
}
