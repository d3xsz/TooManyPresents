using System;
using System.Collections.Generic;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>What three equal toys in a row bring.</summary>
    [Serializable]
    public sealed class SlotPrize
    {
        [SerializeField] private ToyType _toy;
        [SerializeField, Min(0f)] private float _weight = 1f;
        [SerializeField, Min(0f), Tooltip("Times the bet.")]
        private double _payout = 1d;
        [SerializeField] private bool _startsSnowstorm;
        [SerializeField] private bool _isJackpot;
        [SerializeField, Tooltip("Turns the toy so that its best side looks to the front.")]
        private Vector3 _turn;

        public ToyType Toy => _toy;
        public float Weight => _weight;
        public double Payout => _payout;
        public bool StartsSnowstorm => _startsSnowstorm;
        public bool IsJackpot => _isJackpot;
        public Quaternion Turn => Quaternion.Euler(_turn);
    }

    /// <summary>One reel of the slot machine; the toys are in the order in which they pass by.</summary>
    [Serializable]
    public sealed class SlotReel
    {
        [SerializeField] private ToyType[] _toys;

        public IReadOnlyList<ToyType> Toys => _toys;
    }

    /// <summary>Bets, odds and prizes of the slot machine. It only ever takes and gives Joy.</summary>
    [CreateAssetMenu(menuName = "Noel/Slot Config", fileName = "SlotConfig")]
    public sealed class SlotConfig : ScriptableObject
    {
        [Header("Bet")]
        [SerializeField, Tooltip("The player chooses which part of the Joy one pull costs; 1 is all of it.")]
        private float[] _betShares = { 0.01f, 0.05f, 0.1f, 0.25f, 0.5f, 1f };
        [SerializeField, Min(0)] private int _firstChoice = 1;
        [SerializeField, Min(1f)] private double _minBet = 10d;

        [Header("Prizes")]
        [SerializeField, Min(0f), Tooltip("Compared to the weights of the prizes.")]
        private float _loseWeight = 745f;
        [SerializeField] private SlotPrize[] _prizes;
        [SerializeField] private SlotReel[] _reels;

        [Header("Time")]
        [SerializeField, Tooltip("Seconds until each reel stands still.")]
        private float[] _reelSeconds = { 1f, 1.5f, 2f };
        [SerializeField, Min(0f), Tooltip("The last reel turns this much longer when all the others show the same toy.")]
        private float _suspenseSeconds = 1.2f;

        public double MinBet => _minBet;
        public IReadOnlyList<float> BetShares => _betShares;
        public int FirstChoice => _firstChoice;
        public IReadOnlyList<SlotPrize> Prizes => _prizes;
        public IReadOnlyList<SlotReel> Reels => _reels;
        public float SuspenseSeconds => _suspenseSeconds;

        public float SecondsOf(int reel) => _reelSeconds[reel];

        /// <summary>The prize for three of these, or null.</summary>
        public SlotPrize FindPrize(ToyType toy)
        {
            foreach (SlotPrize prize in _prizes)
            {
                if (prize.Toy == toy)
                    return prize;
            }

            return null;
        }

        /// <summary>A round number near the chosen share of the Joy, never below the smallest bet.</summary>
        public double BetFor(double joy, int choice)
        {
            if (_betShares[choice] >= 1f)
                return Math.Max(_minBet, Math.Floor(joy));

            double bet = Math.Max(_minBet, joy * _betShares[choice]);
            double step = Math.Pow(10d, Math.Floor(Math.Log10(bet)) - 1d);
            return Math.Max(_minBet, Math.Floor(bet / step) * step);
        }

        /// <summary>What comes back on average for a bet of 1, without any upgrade.</summary>
        public double ExpectedPayout()
        {
            double sum = 0d;
            double weights = _loseWeight;
            foreach (SlotPrize prize in _prizes)
            {
                sum += prize.Weight * prize.Payout;
                weights += prize.Weight;
            }

            return sum / weights;
        }

        /// <summary>The prize for a random number from 0 to 1, or null.</summary>
        public SlotPrize Pick(float random)
        {
            float weights = _loseWeight;
            foreach (SlotPrize prize in _prizes)
                weights += prize.Weight;

            float left = random * weights;
            foreach (SlotPrize prize in _prizes)
            {
                left -= prize.Weight;
                if (left < 0f)
                    return prize;
            }

            return null;
        }
    }
}
