using System.Collections.Generic;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// Counts boxes opened in quick succession. After a pause the count drains smoothly,
    /// and opening another box during the drain continues from what is left.
    /// </summary>
    public sealed class ComboTracker
    {
        private readonly IReadOnlyList<ComboTier> _tiers;
        private readonly float _holdSeconds;
        private readonly float _fadeSeconds;

        private float _idleSeconds;
        private int _countBeforeFade;

        public ComboTracker(IReadOnlyList<ComboTier> tiers, float holdSeconds, float fadeSeconds)
        {
            _tiers = tiers;
            _holdSeconds = holdSeconds;
            _fadeSeconds = fadeSeconds;
        }

        /// <summary>Seconds added to the time before it fades.</summary>
        public float ExtraHoldSeconds { get; set; }

        /// <summary>Factor for everything above a multiplier of one.</summary>
        public float Power { get; set; } = 1f;

        public int Count { get; private set; }
        public float Multiplier { get; private set; } = 1f;

        public void RegisterOpening()
        {
            _idleSeconds = 0f;
            _countBeforeFade = Count + 1;
            SetCount(_countBeforeFade);
        }

        public void Tick(float deltaTime)
        {
            if (Count == 0)
                return;

            _idleSeconds += deltaTime;
            float fadeTime = _idleSeconds - _holdSeconds - ExtraHoldSeconds;
            if (fadeTime < 0f)
                return;

            float left = _fadeSeconds > 0f ? Mathf.Clamp01(1f - fadeTime / _fadeSeconds) : 0f;
            int count = Mathf.CeilToInt(_countBeforeFade * left);
            if (count != Count)
                SetCount(count);
        }

        private void SetCount(int count)
        {
            Count = count;
            Multiplier = MultiplierFor(count);
            GameEvents.RaiseComboChanged(Count, Multiplier);
        }

        private float MultiplierFor(int count)
        {
            float multiplier = 1f;
            for (int i = 0; i < _tiers.Count && count >= _tiers[i].Count; i++)
                multiplier = _tiers[i].Multiplier;
            return 1f + (multiplier - 1f) * Power;
        }
    }
}
