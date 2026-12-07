using System;

namespace Noel.Gameplay
{
    /// <summary>
    /// The current values of everything upgrades can change. Several upgrades may work on one stat: the
    /// result is (starting value + everything added) x everything multiplied. Boosts work the same way, but
    /// they are kept apart, because buying an upgrade calculates the upgrades anew.
    /// </summary>
    public sealed class GameStats
    {
        private static readonly int Count = Enum.GetValues(typeof(StatId)).Length;

        private readonly float[] _starts = new float[Count];
        private readonly float[] _added = new float[Count];
        private readonly float[] _factors = new float[Count];
        private readonly float[] _boostAdded = new float[Count];
        private readonly float[] _boostFactors = new float[Count];

        public GameStats()
        {
            Reset();
            ResetBoosts();
        }

        public float Get(StatId id)
        {
            int i = (int)id;
            return (_starts[i] + _added[i] + _boostAdded[i]) * _factors[i] * _boostFactors[i];
        }

        public int GetInt(StatId id) => (int)Math.Round(Get(id));

        /// <summary>Back to the values of a game without any upgrade. Boosts stay.</summary>
        public void Reset()
        {
            for (int i = 0; i < Count; i++)
            {
                _starts[i] = IsFactor((StatId)i) ? 1f : 0f;
                _added[i] = 0f;
                _factors[i] = 1f;
            }
        }

        public void Set(StatId id, float value) => _starts[(int)id] = value;

        public void Add(StatId id, float value) => _added[(int)id] += value;

        public void Multiply(StatId id, float factor) => _factors[(int)id] *= factor;

        public void ResetBoosts()
        {
            for (int i = 0; i < Count; i++)
            {
                _boostAdded[i] = 0f;
                _boostFactors[i] = 1f;
            }
        }

        public void Boost(StatId id, StatChange change, float value)
        {
            if (change == StatChange.Multiply)
                _boostFactors[(int)id] *= value;
            else
                _boostAdded[(int)id] += value;
        }

        /// <summary>These are factors of something else, so without upgrades they change nothing.</summary>
        private static bool IsFactor(StatId id)
        {
            switch (id)
            {
                case StatId.ToyValue:
                case StatId.ComboPower:
                case StatId.StormPower:
                case StatId.GoldenToyPower:
                case StatId.LoadBonus:
                case StatId.ElfValue:
                case StatId.WalkSpeed:
                case StatId.Reach:
                case StatId.StoveSeconds:
                case StatId.StovePower:
                case StatId.GiantPower:
                    return true;
                default:
                    return false;
            }
        }
    }
}
