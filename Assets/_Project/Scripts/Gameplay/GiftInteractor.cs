using UnityEngine;
using UnityEngine.InputSystem;

namespace Noel.Gameplay
{
    /// <summary>
    /// Finds what the player looks at, a box of the pile or an openable, and passes the Open command on
    /// to it. While the hands hold a box, the command belongs to them; while they empty the bag into the
    /// grinder, they can do nothing else.
    /// </summary>
    public sealed class GiftInteractor : MonoBehaviour
    {
        [SerializeField] private PlayerConfig _config;
        [SerializeField] private InputActionAsset _input;
        [SerializeField] private Transform _head;
        [SerializeField] private GiftHands _hands;

        private InputAction _open;
        private GameStats _stats;
        private ToyGrinder _grinder;
        private Collider _lastHit;
        private IOpenable _lastHitOpenable;
        private IOpenable _focused;
        private PileCell _focusedCell = PileCell.None;

        /// <summary>Called by GameBootstrap.</summary>
        public void Initialize(GameStats stats, ToyGrinder grinder)
        {
            _stats = stats;
            _grinder = grinder;
        }

        private void Awake()
        {
            _open = _input.FindAction("Player/Open", true);
        }

        private void OnDisable() => SetFocus(null, PileCell.None);

        private void Update()
        {
            bool isPressed = _open.WasPressedThisFrame();
            bool isHeld = _open.IsPressed();
            _hands.SetHolding(isHeld);

            if (_hands.IsBusy)
            {
                SetFocus(null, PileCell.None);
                if (isPressed)
                    _hands.Press();
                return;
            }

            if (_grinder.IsFeeding)
            {
                SetFocus(null, PileCell.None);
                return;
            }

            FindTarget(out IOpenable openable, out PileCell cell);
            SetFocus(openable, cell);
            if (cell.IsValid && (isPressed || isHeld && _hands.CanTakeByHolding(cell)))
                _hands.Take(cell);
            else if (openable != null && (isPressed || isHeld && openable.CanHold))
                openable.Open();
        }

        private void FindTarget(out IOpenable openable, out PileCell cell)
        {
            openable = null;
            cell = PileCell.None;
            if (!Physics.Raycast(_head.position, _head.forward, out RaycastHit hit,
                    _config.InteractDistance * _stats.Get(StatId.Reach),
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                return;

            if (_hands.Pile.TryGetCell(hit, out cell))
                return;

            if (hit.collider != _lastHit)
            {
                _lastHit = hit.collider;
                _lastHitOpenable = _lastHit.GetComponentInParent<IOpenable>();
            }

            openable = _lastHitOpenable != null && _lastHitOpenable.CanOpen ? _lastHitOpenable : null;
        }

        private void SetFocus(IOpenable openable, PileCell cell)
        {
            if (!ReferenceEquals(openable, _focused))
            {
                _focused = openable;
                GameEvents.RaiseOpenableFocused(openable);
            }

            if (!cell.Equals(_focusedCell))
            {
                _focusedCell = cell;
                GameEvents.RaisePileFocused(cell);
            }
        }
    }
}
