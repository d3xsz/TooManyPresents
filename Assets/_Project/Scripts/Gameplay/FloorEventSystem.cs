using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>Lets the event of the floor happen every few minutes and pays for what the player catches.</summary>
    public sealed class FloorEventSystem : MonoBehaviour
    {
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private GiftPile _pile;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private Collider _player;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private GiftBlast _blast;

        private FloorEventDefinition _event;
        private EventTarget[] _targets;
        private EconomySystem _economy;
        private BoostSystem _boosts;
        private KeyRing _keys;
        private float _untilNext;
        private int _launched;

        public FloorEventDefinition Event => _event;
        public bool IsRunning { get; private set; }
        public float SecondsLeft { get; private set; }
        public int Caught { get; private set; }
        public int Count => _launched;
        public double Earned { get; private set; }

        /// <summary>Called by GameBootstrap; a floor may have no event.</summary>
        public void Initialize(FloorEventDefinition definition, EconomySystem economy, BoostSystem boosts, KeyRing keys)
        {
            _event = definition;
            _economy = economy;
            _boosts = boosts;
            _keys = keys;
            enabled = _event != null;
            if (_event == null)
                return;

            _untilNext = _event.FirstPause;
            _targets = new EventTarget[_event.Count];
            for (int i = 0; i < _targets.Length; i++)
            {
                _targets[i] = Instantiate(_event.Target, transform);
                _targets[i].Initialize(_player);
            }
        }

        public void Begin()
        {
            if (IsRunning || _event == null)
                return;

            IsRunning = true;
            SecondsLeft = _event.Seconds;
            Caught = 0;
            Earned = 0d;
            _launched = _targets.Length;
            float turn = Random.value;
            for (int i = 0; i < _targets.Length; i++)
                _targets[i].Launch(_event, _pile.transform.position, _pile.Config.Radius, turn + (i + Random.value * 0.6f) / _targets.Length);
            GameEvents.RaiseFloorEventStarted(_event);
            if (_event.Boost != null)
                _boosts.Begin(_event.Boost);
        }

        private void OnEnable()
        {
            GameEvents.EventTargetHit += OnEventTargetHit;
            GameEvents.EventTargetLanded += OnEventTargetLanded;
        }

        private void OnDisable()
        {
            GameEvents.EventTargetHit -= OnEventTargetHit;
            GameEvents.EventTargetLanded -= OnEventTargetLanded;
        }

        // Where it lands, the pile blows open.
        private void OnEventTargetLanded(EventTarget target, Vector3 at) => _blast.Strike(at, target.Event.BlastCount);

        private void Update()
        {
            if (!IsRunning)
            {
                _untilNext -= Time.deltaTime;
                if (_untilNext <= 0f)
                    Begin();
                return;
            }

            SecondsLeft -= Time.deltaTime;
            if (SecondsLeft <= 0f)
                End();
        }

        private void OnEventTargetHit(EventTarget target)
        {
            if (target.HitsLeft > 0)
                return;

            // Paid at once and shown where it was caught, so that every catch counts.
            double joy = _economy.JoyOf(_event.ToysWorth);
            _economy.Wallet.Add(CurrencyId.Joy, joy);
            Earned += joy;
            GameEvents.RaiseEventTargetPaid(target.Center, joy);
            PileCell top = _pile.FindNearestTop(target.Center);
            if (_event.BlastCount > 0 && top.IsValid)
                target.Dive(_pile.PositionOf(top));
            Caught++;
            if (Caught < _launched)
                return;

            _keys.Add(_event.KeysForAll);
            End();
        }

        private void End()
        {
            IsRunning = false;
            BoostDefinition result = Caught >= _launched ? _event.AllBoost : _event.MissBoost;
            if (_launched > 0 && result != null)
                _boosts.Begin(result);
            if (_launched > 0)
                GameEvents.RaiseFloorEventScored(Caught, _launched, Earned);
            _untilNext = Random.Range(_event.Pause.x, _event.Pause.y);
            foreach (EventTarget target in _targets)
                target.Hide();
            GameEvents.RaiseFloorEventEnded(_event);
        }
    }
}
