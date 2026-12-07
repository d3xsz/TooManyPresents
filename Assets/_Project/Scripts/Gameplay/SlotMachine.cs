using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// Stands in a corner once the upgrade for it has been bought. One Open command bets the chosen
    /// part of the Joy; three equal toys bring more of it back, or a snowstorm.
    /// </summary>
    public sealed class SlotMachine : MonoBehaviour, IOpenable
    {
        [SerializeField] private SlotConfig _config;
        [SerializeField] private Collider _collider;

        private GameStats _stats;
        private Wallet _wallet;
        private SnowstormController _snowstorm;
        private SlotSpin _spin;
        private float _secondsLeft;

        public SlotConfig Config => _config;
        public bool IsUnlocked => _stats.Get(StatId.SlotPower) > 0f;
        public bool IsSpinning { get; private set; }
        public int BetChoice { get; private set; }
        public double Bet => _config.BetFor(_wallet.Get(CurrencyId.Joy), BetChoice);
        public bool CanOpen => IsUnlocked && !IsSpinning;

        /// <summary>Called by GameBootstrap once the upgrades are loaded; save is null in a new game.</summary>
        public void Initialize(SaveData save, GameStats stats, Wallet wallet, SnowstormController snowstorm)
        {
            _stats = stats;
            _wallet = wallet;
            _snowstorm = snowstorm;
            _spin = new SlotSpin(_config.Reels.Count);
            int choice = save != null ? save.slotBet : -1;
            BetChoice = choice >= 0 && choice < _config.BetShares.Count ? choice : _config.FirstChoice;
            _collider.enabled = IsUnlocked;
        }

        /// <summary>The bet is already paid, so a win that is still turning belongs to the player. Call it after the wallet.</summary>
        public void Capture(SaveData save)
        {
            save.slotBet = BetChoice;
            if (IsSpinning)
                save.joy += _spin.Win;
        }

        public void ChooseBet(int choice)
        {
            if (!CanOpen)
                return;

            BetChoice = choice;
            GameEvents.RaiseSlotBetChosen(choice);
        }

        public void Open()
        {
            if (!CanOpen)
                return;

            double bet = Bet;
            if (!_wallet.TrySpend(CurrencyId.Joy, bet))
            {
                GameEvents.RaiseSlotRefused();
                return;
            }

            _spin.Bet = bet;
            _spin.Prize = _config.Pick(Random.value);
            _spin.Win = _spin.Prize != null ? System.Math.Round(bet * _spin.Prize.Payout * _stats.Get(StatId.SlotPower)) : 0d;
            ChooseStops();
            IsSpinning = true;
            GameEvents.RaiseSlotSpun(_spin);
        }

        private void OnEnable() => GameEvents.UpgradePurchased += OnUpgradePurchased;

        private void OnDisable() => GameEvents.UpgradePurchased -= OnUpgradePurchased;

        private void OnUpgradePurchased(UpgradeDefinition definition, int newLevel) => _collider.enabled = IsUnlocked;

        private void Update()
        {
            if (!IsSpinning)
                return;

            _secondsLeft -= Time.deltaTime;
            if (_secondsLeft > 0f)
                return;

            IsSpinning = false;
            if (_spin.Win > 0d)
                _wallet.Add(CurrencyId.Joy, _spin.Win);
            GameEvents.RaiseSlotFinished(_spin);
            if (_spin.Prize != null && _spin.Prize.StartsSnowstorm)
                _snowstorm.Begin();
        }

        private void ChooseStops()
        {
            int last = _spin.Stops.Length - 1;
            do
            {
                for (int i = 0; i <= last; i++)
                    _spin.Stops[i] = _spin.Prize != null ? FindToy(i, _spin.Prize.Toy) : Random.Range(0, _config.Reels[i].Toys.Count);
            }
            while (_spin.Prize == null && ShowSameToy(last));

            for (int i = 0; i <= last; i++)
                _spin.Seconds[i] = _config.SecondsOf(i);
            if (ShowSameToy(last - 1))
                _spin.Seconds[last] += _config.SuspenseSeconds;
            _secondsLeft = _spin.Seconds[last];
        }

        /// <summary>A random one if the reel has the toy more than once.</summary>
        private int FindToy(int reel, ToyType toy)
        {
            int count = _config.Reels[reel].Toys.Count;
            int start = Random.Range(0, count);
            for (int i = 0; i < count; i++)
            {
                int stop = (start + i) % count;
                if (_config.Reels[reel].Toys[stop] == toy)
                    return stop;
            }

            throw new System.InvalidOperationException($"Reel {reel} has no {toy.Id}, so nobody can win with it.");
        }

        private bool ShowSameToy(int lastReel)
        {
            ToyType first = _config.Reels[0].Toys[_spin.Stops[0]];
            for (int i = 1; i <= lastReel; i++)
            {
                if (_config.Reels[i].Toys[_spin.Stops[i]] != first)
                    return false;
            }

            return true;
        }
    }
}
