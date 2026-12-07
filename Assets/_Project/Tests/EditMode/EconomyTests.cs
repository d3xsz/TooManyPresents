using System;
using Noel.Gameplay;
using NUnit.Framework;

namespace Noel.Tests.EditMode
{
    public sealed class EconomyTests
    {
        private static readonly ComboTier[] Tiers =
        {
            new ComboTier(5, 2f), new ComboTier(15, 5f), new ComboTier(30, 10f)
        };

        [TestCase(3d, 1f, 1f, 3d)]
        [TestCase(3d, 5f, 1f, 15d)]
        [TestCase(3d, 1f, 2f, 6d)]
        [TestCase(15d, 10f, 2f, 300d)]
        public void Toy_IsWorthBaseTimesComboTimesStorm(double value, float combo, float storm, double expected)
        {
            Assert.AreEqual(expected, RewardCalculator.Toy(value, combo, storm), 1e-9);
        }

        [TestCase(40d, 1f, 1f, 40d)]
        [TestCase(40d, 1.3f, 1f, 52d)]
        [TestCase(100d, 2f, 1.5f, 300d)]
        [TestCase(0.2d, 1f, 1f, 1d)]
        public void Grinder_PaysWholeJoy(double value, float power, float bonus, double expected)
        {
            Assert.AreEqual(expected, RewardCalculator.Grind(value, power, bonus));
        }

        [Test]
        public void BiggerLoads_PayMorePerToy()
        {
            var config = UnityEditor.AssetDatabase.LoadAssetAtPath<GrinderConfig>("Assets/_Project/Data/GrinderConfig.asset");
            Assert.AreEqual(20, config.MinToys);
            Assert.AreEqual(1f, config.LoadBonus(20));
            Assert.Greater(config.LoadBonus(40), 1f);
            Assert.That(config.LoadBonus(640), Is.InRange(2f, 5f));
        }

        [TestCase(0, 1f)]
        [TestCase(4, 1f)]
        [TestCase(5, 2f)]
        [TestCase(14, 2f)]
        [TestCase(15, 5f)]
        [TestCase(30, 10f)]
        [TestCase(500, 10f)]
        public void Combo_MultiplierFollowsTiers(int openings, float expected)
        {
            ComboTracker combo = CreateCombo(openings);

            Assert.AreEqual(openings, combo.Count);
            Assert.AreEqual(expected, combo.Multiplier);
        }

        [Test]
        public void Combo_HoldsThenFadesToZero()
        {
            ComboTracker combo = CreateCombo(20);

            combo.Tick(2.9f);
            Assert.AreEqual(20, combo.Count, "Nothing fades during the hold time");

            combo.Tick(1.1f);
            Assert.AreEqual(10, combo.Count, 1, "Half of the two second fade has passed");

            combo.Tick(1.1f);
            Assert.AreEqual(0, combo.Count);
            Assert.AreEqual(1f, combo.Multiplier);
        }

        [Test]
        public void Combo_OpeningDuringFade_ContinuesFromWhatIsLeft()
        {
            ComboTracker combo = CreateCombo(20);
            combo.Tick(4f);
            int left = combo.Count;

            combo.RegisterOpening();
            combo.Tick(2.9f);

            Assert.AreEqual(left + 1, combo.Count);
        }

        [Test]
        public void Snowstorm_DoublesUntilItEnds()
        {
            var storm = new SnowstormController(10f, 2f);
            Assert.AreEqual(1f, storm.Multiplier);

            storm.Begin();
            storm.Tick(9f);
            Assert.AreEqual(2f, storm.Multiplier);

            storm.Tick(1.1f);
            Assert.IsFalse(storm.IsActive);
            Assert.AreEqual(1f, storm.Multiplier);
        }

        [Test]
        public void Snowstorm_StartingAgain_RefillsInsteadOfAdding()
        {
            var storm = new SnowstormController(10f, 2f);
            storm.Begin();
            storm.Tick(5f);
            storm.Begin();

            storm.Tick(9f);
            Assert.IsTrue(storm.IsActive);
            storm.Tick(1.1f);
            Assert.IsFalse(storm.IsActive);
        }

        [Test]
        public void Wallet_AddsAndSpends()
        {
            var wallet = new Wallet();
            wallet.Add(CurrencyId.Joy, 10d);

            Assert.IsFalse(wallet.TrySpend(CurrencyId.Joy, 10.5d));
            Assert.AreEqual(10d, wallet.Get(CurrencyId.Joy));

            Assert.IsTrue(wallet.TrySpend(CurrencyId.Joy, 10d));
            Assert.AreEqual(0d, wallet.Get(CurrencyId.Joy));
            Assert.AreEqual(0d, wallet.Get(CurrencyId.GoldenOrnament));
        }

        [TestCase(-1d)]
        [TestCase(double.NaN)]
        public void Wallet_RejectsInvalidAmounts(double amount)
        {
            var wallet = new Wallet();

            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.Add(CurrencyId.Joy, amount));
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.TrySpend(CurrencyId.Joy, amount));
        }

        private static ComboTracker CreateCombo(int openings)
        {
            var combo = new ComboTracker(Tiers, 3f, 2f);
            for (int i = 0; i < openings; i++)
                combo.RegisterOpening();
            return combo;
        }
    }
}
