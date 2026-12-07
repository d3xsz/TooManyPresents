using System.Collections.Generic;
using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEditor;

namespace Noel.Tests.EditMode
{
    public sealed class GoldenPlanTests
    {
        private const int Total = 10000;
        private const int Games = 500;

        private GoldenGiftConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = AssetDatabase.LoadAssetAtPath<GoldenGiftConfig>("Assets/_Project/Data/GoldenGiftConfig.asset");
            Assert.IsNotNull(_config);
        }

        [Test]
        public void GoldenGift_IsAlwaysInTheLastLayer()
        {
            for (int seed = 1; seed <= Games; seed++)
            {
                var plan = new GoldenPlan(_config, Total, seed);
                Assert.That(plan.AppearsAtRemaining, Is.InRange(1, (int)(Total * 0.15f)), $"Seed {seed}");
                Assert.That(plan.Distance, Is.InRange(0f, _config.SpotRadius), $"Seed {seed}");
            }
        }

        [Test]
        public void GoldenGift_HidesSomewhereElseEveryGame()
        {
            var moments = new HashSet<int>();
            var angles = new HashSet<float>();
            for (int seed = 1; seed <= 50; seed++)
            {
                var plan = new GoldenPlan(_config, Total, seed);
                moments.Add(plan.AppearsAtRemaining);
                angles.Add(plan.Angle);
            }

            Assert.Greater(moments.Count, 30);
            Assert.Greater(angles.Count, 30);
        }

        [Test]
        public void SameSeed_IsTheSameGame()
        {
            var first = new GoldenPlan(_config, Total, 1234);
            var second = new GoldenPlan(_config, Total, 1234);

            Assert.AreEqual(first.AppearsAtRemaining, second.AppearsAtRemaining);
            Assert.AreEqual(first.Angle, second.Angle);
            Assert.AreEqual(first.Distance, second.Distance);
            for (int opened = 0; opened <= Total; opened += 10)
                Assert.AreEqual(first.RibbonsAfter(opened), second.RibbonsAfter(opened));
        }

        [Test]
        public void Ribbons_ComeOneByOne_AndBeforeTheGoldenGift()
        {
            for (int seed = 1; seed <= Games; seed++)
            {
                var plan = new GoldenPlan(_config, Total, seed);
                Assert.AreEqual(5, plan.RibbonCount);
                Assert.AreEqual(0, plan.RibbonsAfter(0));

                int previous = 0;
                for (int opened = 1; opened <= Total - plan.AppearsAtRemaining; opened++)
                {
                    int found = plan.RibbonsAfter(opened);
                    Assert.That(found - previous, Is.InRange(0, 1), $"Seed {seed}, gift {opened}");
                    previous = found;
                }

                Assert.AreEqual(5, previous, $"Seed {seed}");
            }
        }

        [Test]
        public void Texts_AreComplete()
        {
            var texts = AssetDatabase.LoadAssetAtPath<TextTable>("Assets/_Project/Data/Text/TextTable.asset");
            string[] keys =
            {
                "golden.ribbons", "golden.ribbon_found", "golden.appeared", "ending.title", "ending.thanks",
                "ending.gifts", "ending.time", "ending.continue"
            };

            foreach (string key in keys)
                Assert.AreNotEqual(key, texts.Get(key));
        }
    }
}
