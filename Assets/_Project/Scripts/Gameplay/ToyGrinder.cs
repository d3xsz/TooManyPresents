using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The machine that presses the Joy out of toys. One Open command empties the bag into it; with
    /// enough toys it grinds one load after another.
    /// </summary>
    public sealed class ToyGrinder : MonoBehaviour, IOpenable
    {
        [SerializeField] private GrinderConfig _config;
        [SerializeField, Tooltip("Where the toys of the player start; set on the instance in the scene.")]
        private Transform _player;

        private GameStats _stats;
        private ToyBag _bag;
        private double _value;
        private int _grindingToys;
        private double _grindingValue;
        private float _grindLeft;
        private float _untilThrow;
        private float _throwSeconds;
        private float _feedDistance;
        private float _waited;
        private int _minToys;

        /// <summary>Toys that wait for the next load.</summary>
        public int Loaded { get; private set; }
        public int Capacity => _stats.GetInt(StatId.GrinderCapacity);
        public int MinToys => _minToys;
        public bool IsGrinding => _grindingToys > 0;
        public bool IsFeeding { get; private set; }
        public bool HasRoom => Loaded < Capacity;
        public bool CanOpen => !IsFeeding && HasRoom && _bag.Count > 0;

        /// <summary>Called by GameBootstrap; save is null for a new game.</summary>
        public void Initialize(SaveData save, GameStats stats, ToyBag bag)
        {
            _stats = stats;
            _bag = bag;
            _minToys = _config.MinToys;
            if (save == null)
                return;

            Loaded = Mathf.Max(0, save.grinderToys);
            _value = save.grinderValue;
        }

        /// <summary>A load that is being ground is saved as waiting.</summary>
        public void Capture(SaveData save)
        {
            save.grinderToys = Loaded + _grindingToys;
            save.grinderValue = _value + _grindingValue;
        }

        public void Publish() => GameEvents.RaiseGrinderChanged(Loaded, Capacity);

        /// <summary>The player starts to throw everything in the bag into the machine, and stops on walking away.</summary>
        public void Open()
        {
            if (!CanOpen)
                return;

            IsFeeding = true;
            _untilThrow = 0f;
            _throwSeconds = _config.FirstThrowSeconds;
            _feedDistance = PlayerDistance() + _config.LeaveDistance;
        }

        /// <summary>Check HasRoom first.</summary>
        public void Throw(ToyType toy, double value, Vector3 from)
        {
            Loaded++;
            _value += value;
            GameEvents.RaiseToyThrown(toy, from);
            Publish();
        }

        /// <summary>Many toys at once, from the conveyor belt; the view shows one of them.</summary>
        public void Load(ToyType toy, int count, double value, Vector3 from)
        {
            Loaded += count;
            _value += value;
            _waited = 0f;
            GameEvents.RaiseToyThrown(toy, from);
            Publish();
        }

        private void OnEnable()
        {
            GameEvents.PileProgressChanged += OnPileProgressChanged;
            GameEvents.UpgradePurchased += OnUpgradePurchased;
            GameEvents.StatsChanged += OnStatsChanged;
            GameEvents.BonusToyFound += OnBonusToyFound;
        }

        private void OnDisable()
        {
            GameEvents.PileProgressChanged -= OnPileProgressChanged;
            GameEvents.UpgradePurchased -= OnUpgradePurchased;
            GameEvents.StatsChanged -= OnStatsChanged;
            GameEvents.BonusToyFound -= OnBonusToyFound;
        }

        private void OnBonusToyFound(GiftBox box, ToyType toy, double value) => Throw(toy, value, box.Center);

        // Otherwise the last few toys would stay in the machine forever.
        private void OnPileProgressChanged(int remaining, int total) => _minToys = remaining > 0 ? _config.MinToys : 1;

        private void OnUpgradePurchased(UpgradeDefinition definition, int newLevel) => Publish();

        // Boosts may change the room in it; before Initialize there is nothing to tell.
        private void OnStatsChanged()
        {
            if (_stats != null)
                Publish();
        }

        private void Update()
        {
            if (!IsFeeding && CanOpen && _stats.Get(StatId.AutoFeed) > 0f && PlayerDistance() < _config.AutoFeedDistance)
                Open();

            if (IsFeeding)
                Feed();

            if (IsGrinding)
            {
                _grindLeft -= Time.deltaTime;
                if (_grindLeft <= 0f)
                    Finish();
            }

            if (!IsGrinding)
                TryStart();
        }

        private float PlayerDistance()
        {
            Vector3 offset = _player.position - transform.position;
            offset.y = 0f;
            return offset.magnitude;
        }

        private void Feed()
        {
            // What has not been thrown yet stays in the bag.
            if (PlayerDistance() > _feedDistance)
            {
                IsFeeding = false;
                return;
            }

            _untilThrow -= Time.deltaTime;
            while (_untilThrow <= 0f)
            {
                if (!HasRoom || !_bag.TryTake(out ToyType toy, out double value))
                {
                    IsFeeding = false;
                    return;
                }

                _waited = 0f;
                _untilThrow += _throwSeconds;
                _throwSeconds = Mathf.Max(_config.FastestThrowSeconds, _throwSeconds * _config.ThrowAcceleration);
                Throw(toy, value, _player.position);
            }
        }

        private void TryStart()
        {
            if (Loaded < _minToys || IsFeeding && HasRoom)
                return;

            _waited += Time.deltaTime;
            if (HasRoom && _waited < _config.WaitSeconds)
                return;

            _waited = 0f;
            _grindingToys = Loaded;
            _grindingValue = _value;
            _grindLeft = _stats.Get(StatId.GrinderSeconds);
            Loaded = 0;
            _value = 0d;
            GameEvents.RaiseGrindStarted(_grindingToys, _grindLeft);
            Publish();
        }

        private void Finish()
        {
            int toys = _grindingToys;
            double joy = RewardCalculator.Grind(_grindingValue, _stats.Get(StatId.GrinderPower), _config.LoadBonus(toys, _stats.Get(StatId.LoadBonus)));
            _grindingToys = 0;
            _grindingValue = 0d;
            GameEvents.RaiseGrindFinished(toys, joy);
        }
    }
}
