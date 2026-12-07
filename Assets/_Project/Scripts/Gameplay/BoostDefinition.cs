using System;
using System.Collections.Generic;
using UnityEngine;

namespace Noel.Gameplay
{
    [Serializable]
    public struct BoostChange
    {
        public StatId Stat;

        [Tooltip("Set is for upgrades only.")]
        public StatChange Change;
        public float Value;

        [Tooltip("Grows with the power stat of its boost: a factor of 1.5 becomes 1 + 0.5 x power.")]
        public bool IsScaled;
    }

    /// <summary>
    /// Something good that lasts for a while: it changes stats for some seconds or for some gifts opened by
    /// hand, or gives something at once. A new one is a new asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Noel/Boost", fileName = "Boost")]
    public sealed class BoostDefinition : ScriptableObject
    {
        [SerializeField, Tooltip("Stable key for saves and for the texts boost.<id>.name and boost.<id>.text.")]
        private string _id;

        [SerializeField, Min(0f), Tooltip("0 when it does not end with time.")]
        private float _seconds;

        [SerializeField, Min(0), Tooltip("It ends after so many gifts opened by hand; 0 when they do not count.")]
        private int _gifts;

        [SerializeField] private BoostChange[] _changes = new BoostChange[0];
        [SerializeField, Tooltip("Its scaled changes grow with the stat below.")]
        private bool _hasPower;
        [SerializeField] private StatId _power;

        [Header("At once")]
        [SerializeField] private bool _startsSnowstorm;
        [SerializeField, Min(0f), Tooltip("Joy of so many average toys of this floor.")]
        private float _toysWorth;

        [Header("Offer")]
        [SerializeField, Tooltip("Only offered while the stat below is above 0.")]
        private bool _hasNeed;
        [SerializeField] private StatId _need;
        [SerializeField, Tooltip("Shown on its card.")]
        private ToyType _picture;
        [SerializeField] private Color _color = Color.white;

        public string Id => _id;
        public string NameKey => $"boost.{_id}.name";
        public string TextKey => $"boost.{_id}.text";
        public float Seconds => _seconds;
        public int Gifts => _gifts;
        public bool Lasts => _seconds > 0f || _gifts > 0;
        public IReadOnlyList<BoostChange> Changes => _changes;
        public bool StartsSnowstorm => _startsSnowstorm;
        public float ToysWorth => _toysWorth;
        public ToyType Picture => _picture;
        public Color Color => _color;

        /// <summary>The value of a change, grown by the power stat when it is scaled.</summary>
        public float ValueOf(BoostChange change, GameStats stats)
        {
            if (!change.IsScaled || !_hasPower)
                return change.Value;

            float power = stats.Get(_power);
            return change.Change == StatChange.Multiply ? 1f + (change.Value - 1f) * power : change.Value * power;
        }

        public bool IsUseful(GameStats stats) => !_hasNeed || stats.Get(_need) > 0f;
    }
}
