using System;
using Noel.Core;
using NUnit.Framework;

namespace Noel.Tests.EditMode
{
    public sealed class ObjectPoolTests
    {
        private sealed class Item
        {
            public bool Active;
        }

        [Test]
        public void Get_ReusesReleasedItem()
        {
            var pool = new ObjectPool<Item>(() => new Item(), i => i.Active = true, i => i.Active = false);

            Item first = pool.Get();
            Assert.IsTrue(first.Active);

            pool.Release(first);
            Assert.IsFalse(first.Active);
            Assert.AreSame(first, pool.Get());
        }

        [Test]
        public void Prewarm_CreatesItemsUpFront()
        {
            int created = 0;
            var pool = new ObjectPool<Item>(() => { created++; return new Item(); }, prewarm: 3);

            for (int i = 0; i < 3; i++)
                pool.Get();

            Assert.AreEqual(3, created);
            Assert.AreEqual(0, pool.InactiveCount);
        }

        [Test]
        public void Release_Throws_WhenItemIsAlreadyInPool()
        {
            var pool = new ObjectPool<Item>(() => new Item());
            Item item = pool.Get();
            pool.Release(item);

            Assert.Throws<InvalidOperationException>(() => pool.Release(item));
        }
    }
}
