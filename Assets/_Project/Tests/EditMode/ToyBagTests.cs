using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEditor;

namespace Noel.Tests.EditMode
{
    public sealed class ToyBagTests
    {
        private FactoryConfig _config;
        private ToyType _cookie;
        private ToyType _train;
        private ToyBag _bag;

        [SetUp]
        public void SetUp()
        {
            _config = AssetDatabase.LoadAssetAtPath<FactoryConfig>("Assets/_Project/Data/Floors/FactoryConfig.asset");
            _cookie = _config.FindToy("cookie");
            _train = _config.FindToy("train");
            _bag = CreateBag(3);
        }

        [Test]
        public void Bag_FillsUp()
        {
            _bag.Add(_cookie, 1d);
            _bag.Add(_train, 45d);
            Assert.IsFalse(_bag.IsFull);
            _bag.Add(_cookie, 3d);
            Assert.IsTrue(_bag.IsFull);
        }

        [Test]
        public void Emptying_GivesBackTheWholeValue()
        {
            _bag.Add(_cookie, 1d);
            _bag.Add(_train, 45d);
            _bag.Add(_cookie, 3d);

            double total = 0d;
            int count = 0;
            while (_bag.TryTake(out ToyType toy, out double value))
            {
                Assert.IsNotNull(toy);
                total += value;
                count++;
            }

            Assert.AreEqual(3, count);
            Assert.AreEqual(49d, total, 1e-9);
            Assert.AreEqual(0, _bag.Count);
        }

        [Test]
        public void Saving_KeepsToys_AndTheOneInTheHands()
        {
            _bag.Add(_cookie, 2d);
            var save = new SaveData();
            _bag.Capture(save, _train, 15d);

            ToyBag loaded = CreateBag(3);
            loaded.Load(save, _config);
            Assert.AreEqual(2, loaded.Count);
            loaded.TryTake(out _, out double first);
            loaded.TryTake(out _, out double second);
            Assert.AreEqual(17d, first + second, 1e-9);
        }

        [Test]
        public void UnknownToys_AreSkipped()
        {
            _bag.Load(new SaveData { bag = new[] { new ToySave { id = "gone", count = 5, value = 5d } } }, _config);
            Assert.AreEqual(0, _bag.Count);
        }

        private static ToyBag CreateBag(int capacity)
        {
            var stats = new GameStats();
            stats.Set(StatId.BagCapacity, capacity);
            return new ToyBag(stats);
        }
    }
}
