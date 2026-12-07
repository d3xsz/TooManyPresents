using UnityEngine;
using UnityEngine.InputSystem;

namespace Noel.Gameplay
{
    /// <summary>
    /// Owns the cursor lock and the Player action map and decides whether the player walks, shops
    /// or pauses. Actions that do not fit the mode are off, so other systems never need to check it.
    /// </summary>
    public sealed class PlayerInputGate : MonoBehaviour
    {
        private enum Mode
        {
            Playing,
            Shop,
            Paused,
            Cutscene,
            EndScreen,
            Book
        }

        [SerializeField] private InputActionAsset _input;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private CollectionBook _book;
        [SerializeField, Range(0.1f, 1f), Tooltip("How far a stick or key must lean to turn a page.")]
        private float _turnLean = 0.6f;

        private InputActionMap _playerMap;
        private InputAction _pause;
        private InputAction _toggleShop;
        private InputAction _cancel;
        private InputAction _navigate;
        private Mode _mode;
        private bool _isLeaning;

        public bool IsPaused => _mode == Mode.Paused;
        public bool IsShopOpen => _mode == Mode.Shop;

        /// <summary>Takes every control away from the player.</summary>
        public void BeginCutscene() => SetMode(Mode.Cutscene);

        /// <summary>Frees the cursor for the buttons at the end of a cutscene.</summary>
        public void ShowEndScreen() => SetMode(Mode.EndScreen);

        public void Resume() => SetMode(Mode.Playing);

        private void Awake()
        {
            _playerMap = _input.FindActionMap("Player", true);
            _pause = _playerMap.FindAction("Pause", true);
            _toggleShop = _playerMap.FindAction("ToggleShop", true);
            _cancel = _input.FindAction("UI/Cancel", true);
            _navigate = _input.FindAction("UI/Navigate", true);
        }

        private void OnEnable()
        {
            _cancel.Enable();
            _navigate.Enable();
            GameEvents.CollectionBookToggled += OnBookToggled;
            SetMode(Mode.Playing);
        }

        private void OnDisable()
        {
            GameEvents.CollectionBookToggled -= OnBookToggled;
            _cancel.Disable();
            _navigate.Disable();
            _playerMap.Disable();
            Time.timeScale = 1f;
            SetCursorLocked(false);
        }

        // Polled rather than through callbacks: Esc is both Pause and Cancel, and closing the shop
        // must not switch Pause on while that same key press is still being handed out.
        private void Update()
        {
            switch (_mode)
            {
                case Mode.Playing when _pause.WasPressedThisFrame():
                    SetMode(Mode.Paused);
                    break;
                case Mode.Playing when _toggleShop.WasPressedThisFrame():
                    SetMode(Mode.Shop);
                    break;
                case Mode.Shop when _toggleShop.WasPressedThisFrame() || _cancel.WasPressedThisFrame():
                case Mode.Paused when _pause.WasPressedThisFrame():
                    SetMode(Mode.Playing);
                    break;
                case Mode.Book when _cancel.WasPressedThisFrame():
                    _book.Close();
                    break;
                case Mode.Book:
                    TurnPages();
                    break;
            }
        }

        private void OnBookToggled(bool isOpen)
        {
            if (isOpen && _mode == Mode.Playing)
                SetMode(Mode.Book);
            else if (!isOpen && _mode == Mode.Book)
                SetMode(Mode.Playing);
        }

        // One page for every lean of the stick or press of a key.
        private void TurnPages()
        {
            float lean = _navigate.ReadValue<Vector2>().x;
            if (Mathf.Abs(lean) < _turnLean * 0.5f)
                _isLeaning = false;
            else if (!_isLeaning && Mathf.Abs(lean) >= _turnLean)
            {
                _isLeaning = true;
                _book.Turn(lean > 0f ? 1 : -1);
            }
        }

        private void SetMode(Mode mode)
        {
            bool shopWasOpen = IsShopOpen;
            bool wasPaused = IsPaused;
            _mode = mode;

            // The pause menu stops the game; everything else lets it run.
            Time.timeScale = IsPaused ? 0f : 1f;

            foreach (InputAction action in _playerMap.actions)
            {
                if (IsAllowed(action))
                    action.Enable();
                else
                    action.Disable();
            }

            SetCursorLocked(mode == Mode.Playing || mode == Mode.Cutscene);
            if (IsShopOpen != shopWasOpen)
                GameEvents.RaiseShopToggled(IsShopOpen);
            if (IsPaused != wasPaused)
                GameEvents.RaisePauseToggled(IsPaused);
        }

        private bool IsAllowed(InputAction action)
        {
            switch (_mode)
            {
                case Mode.Shop: return action == _toggleShop;
                case Mode.Paused: return action == _pause;
                case Mode.Cutscene:
                case Mode.EndScreen:
                case Mode.Book: return false;
                default: return true;
            }
        }

        private static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
