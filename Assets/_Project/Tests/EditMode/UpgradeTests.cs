using System.Collections.Generic;
using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Noel.Tests.EditMode
{
    public sealed class UpgradeTests
    {
        private List<UpgradeDefinition> _definitions;
        private UpgradeDefinition _tool;
        private UpgradeDefinition _hold;
        private Wallet _wallet;
        private GameStats _stats;

        [SetUp]
        public void SetUp()
        {
            _definitions = ShopDefinitions();
            _tool = Find("tool");
            _hold = Find("hold");
            _wallet = new Wallet();
            _stats = new GameStats();
        }

        [Test]
        public void EveryUpgrade_ChangesSomethingOfItsOwn()
        {
            // Only strokes and elves have two ways to get better: a new tool or more power, a faster elf or a faster team.
            var shared = new HashSet<StatId> { StatId.StrokePower, StatId.ElfSeconds };
            var stats = new HashSet<StatId>();
            foreach (UpgradeDefinition definition in _definitions)
            {
                StatId stat = ((StatEffect)definition.Effect).Stat;
                Assert.IsTrue(stats.Add(stat) || shared.Contains(stat), definition.Id);
            }
        }

        [Test]
        public void EveryUpgrade_IsComplete_AndHasTexts()
        {
            var texts = AssetDatabase.LoadAssetAtPath<TextTable>("Assets/_Project/Data/Text/TextTable.asset");
            var ids = new HashSet<string>();
            var starts = new HashSet<StatId>();
            var places = new HashSet<Vector2>();
            foreach (UpgradeDefinition definition in _definitions)
            {
                Assert.IsTrue(ids.Add(definition.Id), definition.Id);
                Assert.AreNotEqual(definition.NameKey, texts.Get(definition.NameKey));
                Assert.AreNotEqual(definition.DescriptionKey, texts.Get(definition.DescriptionKey));
                Assert.AreNotEqual(definition.ValueKey, texts.Get(definition.ValueKey));

                var effect = definition.Effect as StatEffect;
                Assert.IsNotNull(effect, definition.Id);
                Assert.AreEqual(definition.MaxLevel, effect.LevelCount, definition.Id);
                if (effect.Change == StatChange.Set)
                    Assert.IsTrue(starts.Add(effect.Stat), $"Two starting values for {effect.Stat}");
                Assert.IsTrue(places.Add(definition.TreePosition), $"{definition.Id} covers another upgrade");
                Assert.That(definition.FloorAt(0), Is.InRange(1, 5), definition.Id);
                for (int level = 1; level < definition.MaxLevel; level++)
                    Assert.That(definition.FloorAt(level), Is.InRange(definition.FloorAt(level - 1), 5), $"{definition.Id} {level}");
            }

            // The first ten stats are numbers of their own, not bonuses.
            for (int i = 0; i <= (int)StatId.ElfCount; i++)
                Assert.IsTrue(starts.Contains((StatId)i), $"{(StatId)i} needs its starting value");
        }

        [Test]
        public void EveryLevel_IsBetterAndMoreExpensive()
        {
            foreach (UpgradeDefinition definition in _definitions)
            {
                var stat = ((StatEffect)definition.Effect).Stat;
                bool isLess = stat == StatId.FetchSeconds || stat == StatId.GrinderSeconds || stat == StatId.ElfSeconds;
                for (int level = 1; level <= definition.MaxLevel; level++)
                {
                    float before = definition.Effect.ValueAt(level - 1);
                    float after = definition.Effect.ValueAt(level);

                    // Zero seconds per box means no elf at all.
                    bool isFirstElf = stat == StatId.ElfSeconds && level == 1;
                    Assert.IsTrue(isFirstElf || (isLess ? after < before : after > before), $"{definition.Id} {level}");
                    if (level < definition.MaxLevel)
                        Assert.Greater(definition.CostAt(level), definition.CostAt(level - 1), $"{definition.Id} {level}");
                }
            }
        }

        [Test]
        public void FirstLoad_PaysTheFirstUpgrade()
        {
            // Twenty of the cheapest toys; the average load is worth about three times as much.
            double cheapest = double.MaxValue;
            foreach (UpgradeDefinition definition in _definitions)
            {
                if (definition.Requires == null)
                    cheapest = System.Math.Min(cheapest, definition.CostAt(0));
            }

            Assert.That(cheapest, Is.InRange(15d, 40d));
        }

        [Test]
        public void Buying_TakesTheCost_ChangesTheStat_AndAnnouncesTheLevel()
        {
            UpgradeService service = CreateService(null);
            Assert.AreEqual(1f, _stats.Get(StatId.StrokePower));
            Assert.AreEqual(20, _stats.GetInt(StatId.BagCapacity));
            _wallet.Add(CurrencyId.Joy, service.CostOf(_tool) + 5d);

            int announced = 0;
            void OnPurchased(UpgradeDefinition definition, int level) => announced = definition == _tool ? level : -1;
            GameEvents.UpgradePurchased += OnPurchased;
            try
            {
                Assert.IsTrue(service.TryBuy(_tool));
            }
            finally
            {
                GameEvents.UpgradePurchased -= OnPurchased;
            }

            Assert.AreEqual(5d, _wallet.Get(CurrencyId.Joy));
            Assert.AreEqual(1, service.LevelOf(_tool));
            Assert.AreEqual(1, announced);
            Assert.AreEqual(1.5f, _stats.Get(StatId.StrokePower));
        }

        [Test]
        public void Buying_FailsWithoutEnoughJoy()
        {
            UpgradeService service = CreateService(null);
            _wallet.Add(CurrencyId.Joy, service.CostOf(_tool) - 1d);

            Assert.IsFalse(service.CanBuy(_tool));
            Assert.IsFalse(service.TryBuy(_tool));
            Assert.AreEqual(_tool.CostAt(0) - 1d, _wallet.Get(CurrencyId.Joy));
            Assert.AreEqual(0, service.LevelOf(_tool));
        }

        [Test]
        public void LockedUpgrade_IsNotForSale_UntilItsRequirementIsMet()
        {
            UpgradeService service = CreateService(null);
            _wallet.Add(CurrencyId.Joy, 1e6d);

            Assert.IsFalse(service.IsUnlocked(_hold));
            Assert.IsFalse(service.TryBuy(_hold));
            Assert.AreEqual(1e6d, _wallet.Get(CurrencyId.Joy));

            service.TryBuy(_tool);
            Assert.IsTrue(service.IsUnlocked(_hold));
            Assert.IsTrue(service.TryBuy(_hold));
        }

        [Test]
        public void EveryUpgrade_CanBeMaxed()
        {
            UpgradeService service = CreateService(null);
            _wallet.Add(CurrencyId.Joy, 1e40d);
            for (int round = 0; round < 100; round++)
            {
                foreach (UpgradeDefinition definition in _definitions)
                    service.TryBuy(definition);
            }

            foreach (UpgradeDefinition definition in _definitions)
            {
                Assert.IsTrue(service.IsMaxed(definition), definition.Id);
                Assert.IsFalse(service.TryBuy(definition));
            }
        }

        [Test]
        public void EveryUpgrade_GrowsOutOfTheTreeInTheRightOrder()
        {
            foreach (UpgradeDefinition definition in _definitions)
            {
                UpgradeDefinition before = definition.Requires;
                if (before == null)
                {
                    Assert.AreSame(_tool, definition, "The tree has one root");
                    continue;
                }

                Assert.Less(_definitions.IndexOf(before), _definitions.IndexOf(definition), definition.Id);
                Assert.LessOrEqual(before.FloorAt(definition.RequiredLevel - 1), definition.FloorAt(0), definition.Id);
                Assert.LessOrEqual(definition.RequiredLevel, before.MaxLevel, definition.Id);
                Assert.Less(Vector2.Distance(before.TreePosition, definition.TreePosition), 2.9f, definition.Id);
            }
        }

        [Test]
        public void HigherLevels_WaitUntilThePlayerIsOnTheirFloor()
        {
            UpgradeDefinition toys = Find("toy_value");
            int firstFloorLevels = 0;
            while (toys.FloorAt(firstFloorLevels) == 1)
                firstFloorLevels++;
            var save = new SaveData
            {
                upgrades = new[] { new UpgradeSave { id = "tool", level = 1 }, new UpgradeSave { id = "bag", level = 1 } }
            };
            _wallet.Add(CurrencyId.Joy, 1e40d);

            var above = new UpgradeService(_definitions.ToArray(), _wallet, new GameStats(), save, 1);
            while (above.TryBuy(toys))
            {
            }

            Assert.AreEqual(firstFloorLevels, above.LevelOf(toys));
            Assert.IsFalse(above.IsMaxed(toys));
            Assert.IsFalse(above.IsFloorReached(toys));
            Assert.AreEqual(2, above.FloorOf(toys));

            above.Capture(save);
            var below = new UpgradeService(_definitions.ToArray(), _wallet, new GameStats(), save, 2);
            Assert.IsTrue(below.TryBuy(toys));
        }

        [Test]
        public void Stats_AddFirst_ThenMultiply()
        {
            Assert.AreEqual(1f, _stats.Get(StatId.ToyValue), "A factor starts at one");
            Assert.AreEqual(0f, _stats.Get(StatId.BlastChance));

            _stats.Multiply(StatId.StrokePower, 2f);
            _stats.Add(StatId.StrokePower, 1f);
            _stats.Set(StatId.StrokePower, 3f);
            _stats.Multiply(StatId.StrokePower, 1.5f);
            Assert.AreEqual(12f, _stats.Get(StatId.StrokePower), 0.0001f);

            _stats.Reset();
            Assert.AreEqual(0f, _stats.Get(StatId.StrokePower));
        }

        [Test]
        public void SeveralUpgrades_WorkOnOneStat_AndNothingCountsTwice()
        {
            UpgradeService service = CreateService(null);
            _wallet.Add(CurrencyId.Joy, 1e9d);
            service.TryBuy(_tool);
            service.TryBuy(_tool);
            service.TryBuy(Find("strength"));
            Assert.AreEqual(2f * 1.5f, _stats.Get(StatId.StrokePower), 0.0001f);

            service.TryBuy(Find("strength"));
            Assert.AreEqual(2f * 2.2f, _stats.Get(StatId.StrokePower), 0.0001f);
        }

        [Test]
        public void Levels_SurviveSaving()
        {
            UpgradeService service = CreateService(null);
            _wallet.Add(CurrencyId.Joy, 1e6d);
            service.TryBuy(_tool);
            service.TryBuy(_tool);
            service.TryBuy(_hold);

            var save = new SaveData();
            service.Capture(save);
            save = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(save));
            _stats = new GameStats();
            UpgradeService loaded = CreateService(save);

            Assert.AreEqual(2, loaded.LevelOf(_tool));
            Assert.AreEqual(1, loaded.LevelOf(_hold));
            Assert.AreEqual(2f, _stats.Get(StatId.StrokePower));
            Assert.AreEqual(3f, _stats.Get(StatId.HoldRate));
        }

        [TestCase("{\"version\":3,\"joy\":5,\"giftsLeft\":10}", 0)]
        [TestCase("{\"version\":3,\"upgrades\":[{\"id\":\"gone\",\"level\":4},{\"id\":\"tool\",\"level\":99}]}", 5)]
        [TestCase("{\"version\":3,\"upgrades\":[{\"id\":\"tool\",\"level\":-2}]}", 0)]
        public void OddSaves_LoadSafely(string json, int expectedLevel)
        {
            UpgradeService service = CreateService(JsonUtility.FromJson<SaveData>(json));

            Assert.AreEqual(expectedLevel, service.LevelOf(_tool));
            Assert.AreEqual(0, service.LevelOf(_hold));
        }

        private UpgradeService CreateService(SaveData save) =>
            new UpgradeService(_definitions.ToArray(), _wallet, _stats, save);

        private UpgradeDefinition Find(string id)
        {
            UpgradeDefinition found = _definitions.Find(definition => definition.Id == id);
            Assert.IsNotNull(found, id);
            return found;
        }

        /// <summary>What the game systems prefab really sells.</summary>
        private static List<UpgradeDefinition> ShopDefinitions()
        {
            var systems = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/GameSystems.prefab");
            SerializedProperty list = new SerializedObject(systems.GetComponent<UpgradeSystem>()).FindProperty("_definitions");
            var definitions = new List<UpgradeDefinition>();
            for (int i = 0; i < list.arraySize; i++)
                definitions.Add((UpgradeDefinition)list.GetArrayElementAtIndex(i).objectReferenceValue);
            return definitions;
        }
    }
}
