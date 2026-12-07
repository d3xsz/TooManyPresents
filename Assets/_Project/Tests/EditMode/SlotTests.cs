using System.Linq;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEditor;

namespace Noel.Tests.EditMode
{
    public sealed class SlotTests
    {
        private static SlotConfig Config => AssetDatabase.LoadAssetAtPath<SlotConfig>("Assets/_Project/Data/SlotConfig.asset");

        private static UpgradeDefinition Upgrade => AssetDatabase.LoadAssetAtPath<UpgradeDefinition>("Assets/_Project/Data/Upgrades/Slot.asset");

        [TestCase(0d, 1, 10d)]
        [TestCase(150d, 1, 10d)]
        [TestCase(1000d, 1, 50d)]
        [TestCase(24690d, 1, 1200d)]
        [TestCase(2e12d, 1, 1e11d)]
        [TestCase(24690d, 0, 240d)]
        [TestCase(24690.5d, 5, 24690d)]
        [TestCase(3d, 5, 10d)]
        public void Bet_IsARoundPartOfTheJoy(double joy, int choice, double bet) =>
            Assert.AreEqual(bet, Config.BetFor(joy, choice), bet * 1e-9);

        [Test]
        public void Bets_ClimbToEverything()
        {
            for (int i = 1; i < Config.BetShares.Count; i++)
                Assert.Greater(Config.BetShares[i], Config.BetShares[i - 1]);
            Assert.AreEqual(1f, Config.BetShares[Config.BetShares.Count - 1]);
            Assert.Less(Config.FirstChoice, Config.BetShares.Count);
        }

        [Test]
        public void Machine_IsNoSourceOfJoy_EvenAtTheLastLevel()
        {
            Assert.IsNotNull(Upgrade, "Run Noel > Setup > Build Shop");
            var stats = new GameStats();
            for (int level = 1; level <= Upgrade.MaxLevel; level++)
            {
                stats.Reset();
                Upgrade.Effect.Apply(stats, level);
                double back = Config.ExpectedPayout() * stats.Get(StatId.SlotPower);
                Assert.Greater(back, 0.85d, $"Level {level} feels like a theft");
                Assert.Less(back, 1d, $"Level {level} is better than opening gifts");
            }
        }

        [Test]
        public void EveryPrize_CanBeWon_AndEveryToyHasOne()
        {
            foreach (SlotReel reel in Config.Reels)
            {
                foreach (SlotPrize prize in Config.Prizes)
                    Assert.IsTrue(reel.Toys.Contains(prize.Toy), prize.Toy.Id);
                foreach (ToyType toy in reel.Toys)
                    Assert.IsNotNull(Config.FindPrize(toy), toy.Id);
            }
        }

        [Test]
        public void Pick_FollowsTheWeights()
        {
            const int Count = 100000;
            double back = 0d;
            for (int i = 0; i < Count; i++)
                back += Config.Pick((i + 0.5f) / Count)?.Payout ?? 0d;
            Assert.AreEqual(Config.ExpectedPayout(), back / Count, 0.01d);
        }
    }
}
