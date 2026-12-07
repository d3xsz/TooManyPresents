using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    public enum GiantGiftState
    {
        Waiting,
        Falling,
        Standing,
        Bursting,
        Gone
    }

    /// <summary>
    /// The finale of a floor: once the hatch is free, a gift as big as a room falls onto it. The player tears
    /// it open stroke by stroke where it stands, its toys fly into the grinder, and the way down is free.
    /// </summary>
    public sealed class GiantGift : MonoBehaviour, IOpenable
    {
        [SerializeField] private GiantGiftConfig _config;
        [SerializeField] private ChimneyHatch _hatch;
        [SerializeField] private Collider _collider;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private GiftPile _pile;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private Transform _player;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private ToyGrinder _grinder;

        private GameStats _stats;
        private EconomySystem _economy;
        private KeyRing _keys;
        private float _toughness;
        private float _time;
        private int _thrown;
        private bool _isWanted;

        public GiantGiftState State { get; private set; }

        /// <summary>From 0 to 1.</summary>
        public float Progress { get; private set; }
        public float FallSeconds => _config.FallSeconds;
        public bool IsGone => State == GiantGiftState.Gone;
        public bool CanOpen => State == GiantGiftState.Standing;
        public bool CanHold => _stats.Get(StatId.HoldRate) > 0f;

        /// <summary>Called by GameBootstrap; save is null for a new game.</summary>
        public void Initialize(SaveData save, GameStats stats, EconomySystem economy, KeyRing keys, float toughness)
        {
            _stats = stats;
            _economy = economy;
            _keys = keys;
            _toughness = toughness;
            _collider.enabled = false;
            if (save != null && save.giantOpened)
                State = GiantGiftState.Gone;
        }

        public void Capture(SaveData save) => save.giantOpened = IsGone;

        /// <summary>One stroke. Pressing faster than the hands can move is remembered.</summary>
        public void Open()
        {
            if (!CanOpen)
                return;

            if (_time < _config.StrokeSeconds)
            {
                _isWanted = true;
                return;
            }

            Stroke();
        }

        private void Update()
        {
            _time += Time.deltaTime;
            switch (State)
            {
                case GiantGiftState.Waiting:
                    if (_hatch.IsUnlocked && !_hatch.IsCovered() && IsPlayerAway())
                        Fall();
                    break;
                case GiantGiftState.Falling:
                    if (_time >= _config.FallSeconds)
                        Land();
                    break;
                case GiantGiftState.Standing:
                    if (_isWanted && _time >= _config.StrokeSeconds)
                        Stroke();
                    break;
                case GiantGiftState.Bursting:
                    Burst();
                    break;
            }
        }

        // Solid from the start, so that nobody walks under it.
        private void Fall()
        {
            _collider.enabled = true;
            SetState(GiantGiftState.Falling);
            GameEvents.RaiseGiantGiftFell();
        }

        private void Land()
        {
            SetState(GiantGiftState.Standing);
            GameEvents.RaiseGiantGiftLanded();
        }

        private void Stroke()
        {
            _isWanted = false;
            _time = 0f;
            Progress += _config.ShareOfStroke(_stats.Get(StatId.StrokePower) * _stats.Get(StatId.GiantPower) / _toughness);
            if (Progress > 0.999f)
                Progress = 1f;
            GameEvents.RaiseGiantGiftStepped(Progress);
            if (Progress < 1f)
                return;

            _collider.enabled = false;
            _thrown = 0;
            SetState(GiantGiftState.Bursting);
            _keys.Add(_config.Keys);
            GameEvents.RaiseGiantGiftOpened();
        }

        private void Burst()
        {
            int due = Mathf.Min(_config.Toys, Mathf.FloorToInt(_time / _config.BurstSeconds * _config.Toys));
            double value = _economy.AverageToy * _config.ToysWorth;
            for (; _thrown < due; _thrown++)
            {
                GiftBoxType type = _pile.Config.Types[_pile.Config.PickType(Random.value)];
                Vector3 from = transform.position + Vector3.up * Random.Range(0.4f, 2f) + Random.insideUnitSphere * 0.8f;
                _grinder.Throw(type.PickToy(Random.value), value, from);
            }

            if (_thrown == _config.Toys)
                SetState(GiantGiftState.Gone);
        }

        private bool IsPlayerAway()
        {
            Vector3 offset = _player.position - transform.position;
            offset.y = 0f;
            return offset.magnitude >= _config.PlayerSpace;
        }

        private void SetState(GiantGiftState state)
        {
            State = state;
            _time = 0f;
        }
    }
}
