using System;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>All data of one upgrade. A new upgrade is a new asset, plus an effect class if it does something new.</summary>
    [CreateAssetMenu(menuName = "Noel/Upgrade", fileName = "Upgrade")]
    public sealed class UpgradeDefinition : ScriptableObject
    {
        [Serializable]
        private struct Level
        {
            [Min(1), Tooltip("For sale from this floor on; 1 is the first one.")]
            public int Floor;
            [Min(0f), Tooltip("Joy.")]
            public double Cost;
        }

        [SerializeField, Tooltip("Stable key for saves and for the texts upgrade.<id>.name, .description and .level.<n>.")]
        private string _id;

        [SerializeField, Tooltip("What each level costs and where it is for sale.")]
        private Level[] _levels = { new Level { Floor = 1, Cost = 10d } };

        [SerializeField, Tooltip("An asset that implements IUpgradeEffect.")]
        private ScriptableObject _effect;

        [Header("Unlocking")]
        [SerializeField, Tooltip("Locked until this upgrade has the level below; empty = for sale from the start.")]
        private UpgradeDefinition _requires;
        [SerializeField, Min(1)] private int _requiredLevel = 1;

        [Header("Tree")]
        [SerializeField] private UpgradeBranch _branch;
        [SerializeField, Tooltip("Place in the tree in steps of one node; the root is at 0, 0.")]
        private Vector2 _treePosition;

        public string Id => _id;
        public int MaxLevel => _levels.Length;
        public IUpgradeEffect Effect => (IUpgradeEffect)_effect;
        public UpgradeDefinition Requires => _requires;
        public int RequiredLevel => _requiredLevel;
        public UpgradeBranch Branch => _branch;
        public Vector2 TreePosition => _treePosition;
        public string NameKey => "upgrade." + _id + ".name";
        public string DescriptionKey => "upgrade." + _id + ".description";

        /// <summary>Optional: the name of what the player has at this level.</summary>
        public string LevelKey(int level) => "upgrade." + _id + ".level." + level;

        /// <summary>How the number behind a level is written, for levels without a name.</summary>
        public string ValueKey => "upgrade." + _id + ".value";

        /// <summary>Whole Joy needed to go from this level to the next one.</summary>
        public double CostAt(int level) => Next(level).Cost;

        /// <summary>The floor from which the level after this one is for sale.</summary>
        public int FloorAt(int level) => Next(level).Floor;

        // After the last level there is nothing left to buy; it keeps answering with that level.
        private Level Next(int level) => _levels[Math.Min(level, _levels.Length - 1)];

        private void OnValidate()
        {
            if (_effect == null || _effect is IUpgradeEffect)
                return;

            Debug.LogError($"{_effect.name} is not an upgrade effect.", this);
            _effect = null;
        }
    }
}
