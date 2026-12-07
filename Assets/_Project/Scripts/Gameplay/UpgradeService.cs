using System;
using System.Collections.Generic;
using Noel.Core;

namespace Noel.Gameplay
{
    /// <summary>Knows the level of every upgrade and is the only place that sells them.</summary>
    public sealed class UpgradeService
    {
        private readonly UpgradeDefinition[] _definitions;
        private readonly int[] _levels;
        private readonly Wallet _wallet;
        private readonly GameStats _stats;
        private readonly int _floor;

        /// <summary>Starts from the saved levels; save is null for a new game. The first floor is 1.</summary>
        public UpgradeService(UpgradeDefinition[] definitions, Wallet wallet, GameStats stats, SaveData save,
            int floor = int.MaxValue)
        {
            _definitions = definitions;
            _levels = new int[definitions.Length];
            _wallet = wallet;
            _stats = stats;
            _floor = floor;

            for (int i = 0; i < _definitions.Length; i++)
                _levels[i] = SavedLevel(save, _definitions[i]);
            ApplyAll();
        }

        public IReadOnlyList<UpgradeDefinition> Definitions => _definitions;

        public int LevelOf(UpgradeDefinition definition) => _levels[IndexOf(definition)];

        public bool IsMaxed(UpgradeDefinition definition) => LevelOf(definition) >= definition.MaxLevel;

        public bool IsUnlocked(UpgradeDefinition definition) =>
            definition.Requires == null || LevelOf(definition.Requires) >= definition.RequiredLevel;

        /// <summary>The higher levels of most upgrades are only for sale on lower floors.</summary>
        public bool IsFloorReached(UpgradeDefinition definition) => _floor >= FloorOf(definition);

        /// <summary>Floor from which the next level is for sale.</summary>
        public int FloorOf(UpgradeDefinition definition) => definition.FloorAt(LevelOf(definition));

        /// <summary>The tree grows: an upgrade shows up once the one before it has been bought.</summary>
        public bool IsVisible(UpgradeDefinition definition) =>
            definition.Requires == null || LevelOf(definition.Requires) > 0;

        /// <summary>Price of the next level; meaningless once the upgrade is maxed.</summary>
        public double CostOf(UpgradeDefinition definition) => definition.CostAt(LevelOf(definition));

        public bool CanBuy(UpgradeDefinition definition) =>
            IsForSale(definition) && _wallet.Get(CurrencyId.Joy) >= CostOf(definition);

        public bool CanBuyAny()
        {
            for (int i = 0; i < _definitions.Length; i++)
            {
                if (CanBuy(_definitions[i]))
                    return true;
            }

            return false;
        }

        public bool TryBuy(UpgradeDefinition definition)
        {
            if (!IsForSale(definition) || !_wallet.TrySpend(CurrencyId.Joy, CostOf(definition)))
                return false;

            int level = ++_levels[IndexOf(definition)];
            ApplyAll();
            GameEvents.RaiseUpgradePurchased(definition, level);
            return true;
        }

        public void Capture(SaveData save)
        {
            save.upgrades = new UpgradeSave[_definitions.Length];
            for (int i = 0; i < _definitions.Length; i++)
                save.upgrades[i] = new UpgradeSave { id = _definitions[i].Id, level = _levels[i] };
        }

        private bool IsForSale(UpgradeDefinition definition) =>
            IsUnlocked(definition) && IsFloorReached(definition) && !IsMaxed(definition);

        private void ApplyAll()
        {
            _stats.Reset();
            for (int i = 0; i < _definitions.Length; i++)
                _definitions[i].Effect.Apply(_stats, _levels[i]);
        }

        private int IndexOf(UpgradeDefinition definition)
        {
            int index = Array.IndexOf(_definitions, definition);
            if (index < 0)
                throw new ArgumentException("This upgrade is not for sale.", nameof(definition));
            return index;
        }

        private static int SavedLevel(SaveData save, UpgradeDefinition definition)
        {
            if (save?.upgrades == null)
                return 0;

            foreach (UpgradeSave saved in save.upgrades)
            {
                if (saved.id == definition.Id)
                    return Math.Max(0, Math.Min(saved.level, definition.MaxLevel));
            }

            return 0;
        }
    }
}
