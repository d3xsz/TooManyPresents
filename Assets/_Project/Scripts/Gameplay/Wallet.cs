using System;

namespace Noel.Gameplay
{
    /// <summary>The only place where currency is added or spent.</summary>
    public sealed class Wallet
    {
        private static readonly int CurrencyCount = Enum.GetValues(typeof(CurrencyId)).Length;

        private readonly double[] _balances = new double[CurrencyCount];

        public double Get(CurrencyId id) => _balances[(int)id];

        public void Add(CurrencyId id, double amount)
        {
            if (!(amount >= 0d))
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Use TrySpend to take currency away.");

            Change(id, amount);
        }

        public bool TrySpend(CurrencyId id, double cost)
        {
            if (!(cost >= 0d))
                throw new ArgumentOutOfRangeException(nameof(cost), cost, "A cost cannot be negative.");

            if (_balances[(int)id] < cost)
                return false;

            Change(id, -cost);
            return true;
        }

        /// <summary>Repeats the current balances for listeners that have just appeared.</summary>
        public void Publish()
        {
            for (int i = 0; i < _balances.Length; i++)
                GameEvents.RaiseCurrencyChanged((CurrencyId)i, _balances[i], 0d);
        }

        private void Change(CurrencyId id, double delta)
        {
            _balances[(int)id] += delta;
            GameEvents.RaiseCurrencyChanged(id, _balances[(int)id], delta);
        }
    }
}
