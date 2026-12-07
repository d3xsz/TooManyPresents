using System;
using System.Collections.Generic;
using UnityEngine;

namespace Noel.Gameplay
{
    [Serializable]
    public struct ComboTier
    {
        [Min(1), Tooltip("Boxes opened in a row to reach this tier.")]
        public int Count;

        [Min(1f)]
        public float Multiplier;

        public ComboTier(int count, float multiplier)
        {
            Count = count;
            Multiplier = multiplier;
        }
    }

    [CreateAssetMenu(menuName = "Noel/Economy Config", fileName = "EconomyConfig")]
    public sealed class EconomyConfig : ScriptableObject
    {
        [Header("Combo")]
        [SerializeField, Tooltip("Lowest count first.")]
        private ComboTier[] _comboTiers =
        {
            new ComboTier(10, 1.5f),
            new ComboTier(25, 2f),
            new ComboTier(50, 3f),
            new ComboTier(100, 5f)
        };

        [SerializeField, Min(0f), Tooltip("Seconds without opening before the combo starts to fade.")]
        private float _comboHoldSeconds = 6f;

        [SerializeField, Min(0f), Tooltip("Seconds a full fade takes, whatever the combo count was.")]
        private float _comboFadeSeconds = 4f;

        [Header("Snowstorm")]
        [SerializeField, Min(0f)] private float _snowstormDuration = 20f;
        [SerializeField, Min(1f)] private float _snowstormMultiplier = 3f;

        [Header("Golden toys")]
        [SerializeField, Min(1f)] private float _goldenToyMultiplier = 10f;

        public IReadOnlyList<ComboTier> ComboTiers => _comboTiers;
        public float ComboHoldSeconds => _comboHoldSeconds;
        public float ComboFadeSeconds => _comboFadeSeconds;
        public float SnowstormDuration => _snowstormDuration;
        public float SnowstormMultiplier => _snowstormMultiplier;
        public float GoldenToyMultiplier => _goldenToyMultiplier;
    }
}
