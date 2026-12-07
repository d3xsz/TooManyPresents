using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// Decides which toy is in a box and what it is worth, and turns the loads of the grinder into Joy.
    /// Runs the combo and snowstorm clocks.
    /// </summary>
    public sealed class EconomySystem : MonoBehaviour
    {
        [SerializeField] private EconomyConfig _config;

        private GameStats _stats;
        private double _floorValue;
        private double _meanToy;

        public Wallet Wallet { get; private set; }
        public ToyBag Bag { get; private set; }
        public ComboTracker Combo { get; private set; }
        public SnowstormController Snowstorm { get; private set; }

        /// <summary>What a toy of this floor is worth on average, with the upgrades but without combo or storm.</summary>
        public double AverageToy => _meanToy * _floorValue * _stats.Get(StatId.ToyValue);

        /// <summary>The Joy the grinder would make of so many average toys.</summary>
        public double JoyOf(double toys) => RewardCalculator.Grind(AverageToy * toys, _stats.Get(StatId.GrinderPower), 1f);

        /// <summary>Called by GameBootstrap before anything else runs; save is null for a new game.</summary>
        public void Initialize(SaveData save, GameStats stats, FactoryConfig factory, FloorConfig floor)
        {
            _stats = stats;
            _floorValue = floor.ToyValue;
            _meanToy = floor.Pile.MeanToyValue();
            Wallet = new Wallet();
            Bag = new ToyBag(stats);
            if (save != null)
            {
                if (save.joy > 0d)
                    Wallet.Add(CurrencyId.Joy, save.joy);
                Bag.Load(save, factory);
            }

            Combo = new ComboTracker(_config.ComboTiers, _config.ComboHoldSeconds, _config.ComboFadeSeconds);
            Snowstorm = new SnowstormController(_config.SnowstormDuration, _config.SnowstormMultiplier);
        }

        /// <summary>Passes on what upgrades and boosts change. Called by GameBootstrap once they are loaded.</summary>
        public void ApplyStats()
        {
            Combo.ExtraHoldSeconds = _stats.Get(StatId.ComboSeconds);
            Combo.Power = _stats.Get(StatId.ComboPower);
            Snowstorm.ExtraSeconds = _stats.Get(StatId.StormSeconds);
            Snowstorm.Power = _stats.Get(StatId.StormPower);
        }

        public void Capture(SaveData save) => save.joy = Wallet.Get(CurrencyId.Joy);

        private void OnEnable()
        {
            GameEvents.GiftUnwrapped += OnGiftUnwrapped;
            GameEvents.GrindFinished += OnGrindFinished;
            GameEvents.UpgradePurchased += OnUpgradePurchased;
            GameEvents.StatsChanged += OnUpgradesOrBoostsChanged;
        }

        private void OnDisable()
        {
            GameEvents.GiftUnwrapped -= OnGiftUnwrapped;
            GameEvents.GrindFinished -= OnGrindFinished;
            GameEvents.UpgradePurchased -= OnUpgradePurchased;
            GameEvents.StatsChanged -= OnUpgradesOrBoostsChanged;
        }

        private void Update()
        {
            Combo.Tick(Time.deltaTime);
            Snowstorm.Tick(Time.deltaTime);
        }

        private void OnGiftUnwrapped(GiftBox box)
        {
            // Only openings by hand build the combo and profit from it.
            float combo = 1f;
            float extra = 1f;
            bool startsStorm = box.Type.StartsSnowstorm;
            if (box.IsHeld)
            {
                // The box counts towards its own combo, but a star box only helps the boxes after it.
                Combo.RegisterOpening();
                combo = Combo.Multiplier;
                startsStorm |= Chance(StatId.StormChance);
                if (Chance(StatId.GoldenToyChance))
                {
                    extra = _config.GoldenToyMultiplier * _stats.Get(StatId.GoldenToyPower);
                    GameEvents.RaiseGoldenToyFound(box);
                }
            }
            else if (!box.IsBlasted)
            {
                extra = _stats.Get(StatId.ElfValue);
            }

            ToyType toy = box.Type.PickToy(Random.value);
            double value = toy.Value * _floorValue * _stats.Get(StatId.ToyValue) * extra;
            GameEvents.RaiseGiftOpened(box, toy, RewardCalculator.Toy(value, combo, Snowstorm.Multiplier));
            if (box.IsHeld && Chance(StatId.LuckyChance))
            {
                ToyType bonus = box.Type.PickToy(Random.value);
                double bonusValue = bonus.Value * _floorValue * _stats.Get(StatId.ToyValue);
                GameEvents.RaiseBonusToyFound(box, bonus, RewardCalculator.Toy(bonusValue, combo, Snowstorm.Multiplier));
            }

            if (startsStorm)
                Snowstorm.Begin();
        }

        private void OnGrindFinished(int toys, double joy) => Wallet.Add(CurrencyId.Joy, joy);

        private void OnUpgradePurchased(UpgradeDefinition definition, int newLevel) => OnUpgradesOrBoostsChanged();

        // The bag can have grown.
        private void OnUpgradesOrBoostsChanged()
        {
            ApplyStats();
            Bag.Publish();
        }

        private bool Chance(StatId percent) => Random.value * 100f < _stats.Get(percent);
    }
}
