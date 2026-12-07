using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The player's hands: they pull a box out of the pile in front of the eyes, open it stroke by
    /// stroke and put its toy into the bag. GiftInteractor tells them what the player presses.
    /// </summary>
    public sealed class GiftHands : MonoBehaviour
    {
        [SerializeField] private HandsConfig _config;
        [SerializeField, Tooltip("Where a held box stands, in front of the camera.")]
        private Transform _anchor;

        private GameStats _stats;
        private GiftPile _pile;
        private float _toughness;
        private ToyBag _bag;
        private KeyRing _keys;
        private GiftBox _box;
        private Vector3 _fetchPosition;
        private Quaternion _fetchRotation;
        private float _fetchSize;
        private Vector3 _heldPosition;
        private float _heldSize;
        private float _time;
        private float _untilStroke;
        private int _queued;
        private bool _isHolding;

        public HandsState State { get; private set; }
        public GiftPile Pile => _pile;
        public bool IsBusy => State != HandsState.Empty;

        /// <summary>The box in the hands, also while its toy is shown; otherwise null.</summary>
        public GiftBox Box => _box;

        public ToyType Toy { get; private set; }
        public double ToyValue { get; private set; }

        /// <summary>Holding the Open command goes on by itself.</summary>
        public bool CanHold => _stats.Get(StatId.HoldRate) > 0f;

        public bool HasRoom => !_bag.IsFull;

        /// <summary>Where the box stands as soon as it has arrived in the hands.</summary>
        public Matrix4x4 HeldMatrix =>
            _anchor.localToWorldMatrix * Matrix4x4.TRS(_heldPosition, _config.HeldRotation, Vector3.one * _heldSize);

        /// <summary>Holding the command takes no box that needs a decision or a quick hand.</summary>
        public bool CanTakeByHolding(PileCell cell)
        {
            GiftBoxType type = _pile.TypeAt(cell);
            return CanHold && HasRoom && type.Hops == 0 && !type.NeedsKey;
        }

        private bool CollectsToys => _stats.Get(StatId.AutoCollect) > 0f;

        /// <summary>Called by GameBootstrap.</summary>
        public void Initialize(GameStats stats, GiftPile pile, ToyBag bag, KeyRing keys, float toughness)
        {
            _keys = keys;
            _toughness = toughness;
            _stats = stats;
            _pile = pile;
            _bag = bag;
        }

        /// <summary>Takes a box if the bag still has room for its toy and no lock is in the way.</summary>
        public void Take(PileCell cell)
        {
            if (IsBusy)
                return;

            if (!HasRoom)
            {
                GameEvents.RaiseBagRefused();
                return;
            }

            if (_pile.TypeAt(cell).NeedsKey && !_keys.TryUse())
            {
                GameEvents.RaiseLockRefused();
                return;
            }

            Hold(_pile.Take(cell));
        }

        private void Hold(GiftBox box)
        {
            _box = box;
            _box.transform.SetParent(_anchor, true);
            _box.Prepare(_stats.Get(StatId.StrokePower) / _toughness, true);
            _fetchPosition = _box.transform.localPosition;
            _fetchRotation = _box.transform.localRotation;
            _fetchSize = _box.transform.localScale.x;

            // The middle of the box is always at the same place, however high it is.
            _heldSize = _config.HeldSize * _box.Type.HeldScaleOf(_box.Layer);
            _heldPosition = _config.HeldRotation * Vector3.up * ((1f - _box.Shape.Size.y) * 0.5f * _heldSize);
            _queued = 0;
            SetState(HandsState.Fetching);
        }

        /// <summary>One press of the Open command while the hands are busy.</summary>
        public void Press()
        {
            if (State == HandsState.ShowingToy)
                _queued = 1;
            else if (_queued < _config.QueuedStrokes)
                _queued++;
        }

        /// <summary>Whether the Open command is held right now.</summary>
        public void SetHolding(bool isHolding) => _isHolding = isHolding && CanHold;

        private void OnEnable()
        {
            GameEvents.GiftOpened += OnGiftOpened;
            GameEvents.InnerBoxFound += OnInnerBoxFound;
        }

        private void OnDisable()
        {
            GameEvents.GiftOpened -= OnGiftOpened;
            GameEvents.InnerBoxFound -= OnInnerBoxFound;
        }

        private void Update()
        {
            _time += Time.deltaTime;
            switch (State)
            {
                case HandsState.Fetching:
                    Fetch();
                    break;
                case HandsState.Opening:
                    Open();
                    break;
                case HandsState.ShowingToy:
                    ShowToy();
                    break;
            }
        }

        private void Fetch()
        {
            float t = Mathf.Clamp01(_time / _stats.Get(StatId.FetchSeconds));
            float eased = 1f - (1f - t) * (1f - t);
            Transform box = _box.transform;
            box.localPosition = Vector3.Lerp(_fetchPosition, _heldPosition, eased);
            box.localRotation = Quaternion.Slerp(_fetchRotation, _config.HeldRotation, eased);
            box.localScale = Vector3.one * Mathf.Lerp(_fetchSize, _heldSize, eased);
            if (t < 1f)
                return;

            _untilStroke = 0f;
            SetState(HandsState.Opening);
        }

        private void Open()
        {
            _untilStroke -= Time.deltaTime;
            float holdSeconds = _isHolding ? 1f / _stats.Get(StatId.HoldRate) : float.MaxValue;

            // Several strokes in one frame, so the fastest tools do not depend on the frame rate.
            while (_untilStroke <= 0f && State == HandsState.Opening)
            {
                if (_queued > 0)
                {
                    // Clicking is never slower than holding.
                    _queued--;
                    _untilStroke += Mathf.Min(_config.StrokeSeconds, holdSeconds);
                }
                else if (_isHolding)
                {
                    _untilStroke += holdSeconds;
                }
                else
                {
                    // Waiting must not add up to a burst of strokes.
                    _untilStroke = 0f;
                    return;
                }

                _box.Stroke();
            }
        }

        // The outer box falls away while the inner one grows out of it.
        private void OnInnerBoxFound(GiftBox box)
        {
            if (box != _box)
                return;

            GiftBox inner = _pile.TakeInner(box);
            box.LetGo();
            Hold(inner);
        }

        // The economy has looked into the box the hands have just opened.
        private void OnGiftOpened(GiftBox box, ToyType toy, double value)
        {
            if (box != _box)
                return;

            Toy = toy;
            ToyValue = value;
            _queued = 0;
            SetState(HandsState.ShowingToy);
        }

        private void ShowToy()
        {
            bool isAutomatic = CollectsToys || _isHolding;
            bool isWanted = isAutomatic ? _time >= _config.AutoToySeconds : _queued > 0 && _time >= _config.ToySeconds;
            if (!isWanted)
                return;

            ToyType toy = Toy;
            double value = ToyValue;
            Toy = null;
            _box.LetGo();
            _box = null;
            _queued = 0;
            _bag.Add(toy, value);
            SetState(HandsState.Empty);
            GameEvents.RaiseToyCollected(toy, value);
        }

        private void SetState(HandsState state)
        {
            State = state;
            _time = 0f;
            GameEvents.RaiseHandsChanged(state);
        }
    }
}
