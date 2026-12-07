using UnityEngine;

namespace Noel.Gameplay
{
    public enum StatChange
    {
        /// <summary>The level decides the starting value. Only one upgrade may do this for a stat.</summary>
        Set = 0,
        Add = 1,
        Multiply = 2
    }

    /// <summary>Changes one stat by the value of the level.</summary>
    [CreateAssetMenu(menuName = "Noel/Upgrade Effects/Stat", fileName = "StatEffect")]
    public sealed class StatEffect : ScriptableObject, IUpgradeEffect
    {
        [SerializeField] private StatId _stat;
        [SerializeField] private StatChange _change;

        [SerializeField, Tooltip("The first entry is the value without the upgrade, then one per level.")]
        private float[] _values = { 0f, 1f };

        public StatId Stat => _stat;
        public StatChange Change => _change;
        public int LevelCount => _values.Length - 1;

        public void Apply(GameStats stats, int level)
        {
            float value = ValueAt(level);
            switch (_change)
            {
                case StatChange.Add:
                    stats.Add(_stat, value);
                    break;
                case StatChange.Multiply:
                    stats.Multiply(_stat, value);
                    break;
                default:
                    stats.Set(_stat, value);
                    break;
            }
        }

        public float ValueAt(int level) => _values[Mathf.Clamp(level, 0, _values.Length - 1)];
    }
}
