using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// Brings the elf to life: flat under the door, popping up with a jingle, hopping along and
    /// shaking while it works on a box.
    /// </summary>
    public sealed class ElfView : MonoBehaviour
    {
        [SerializeField, Tooltip("A helper on the pile, or else the sweeper.")]
        private ElfHelper _elf;
        [SerializeField] private TrashElf _sweeper;
        [SerializeField, Tooltip("The sweeper's sack, which fills up with paper.")]
        private Transform _sack;
        [SerializeField] private Transform _visual;

        [Header("Arrival")]
        [SerializeField] private AudioSource _audio;
        [SerializeField, Tooltip("Width and height while it slips under the door.")]
        private Vector2 _flatScale = new Vector2(1.5f, 0.08f);
        [SerializeField, Min(0.01f)] private float _popDuration = 0.5f;

        [Header("Walking")]
        [SerializeField, Min(0.1f), Tooltip("Metres per hop.")]
        private float _hopLength = 1.4f;
        [SerializeField] private float _hopHeight = 0.35f;
        [SerializeField, Tooltip("Metres per second it falls when it stops in the middle of a hop.")]
        private float _landSpeed = 3f;

        [Header("Opening")]
        [SerializeField] private float _shakeAngle = 10f;
        [SerializeField] private float _shakesPerSecond = 6f;
        [SerializeField] private float _leanAngle = 15f;

        private ElfState _lastState;
        private Vector3 _lastPosition;
        private float _walked;
        private float _height;
        private float _pop;
        private Vector3 _sackScale;
        private float _sweeperCarry = 1f;

        private void Awake()
        {
            if (_sack != null)
                _sackScale = _sack.localScale;
        }

        private void Start()
        {
            if (_sweeper != null)
                _sweeperCarry = Mathf.Max(1, _sweeper.MostCarried);
        }

        private void OnEnable()
        {
            _lastState = ElfState.Away;
            _visual.gameObject.SetActive(false);
        }

        // After the elf has moved.
        private void LateUpdate()
        {
            ElfState state = _elf != null ? _elf.State : _sweeper.State;
            if (_sack != null)
                _sack.localScale = _sackScale * Mathf.Lerp(0.55f, 1.15f, (float)_sweeper.Carried / _sweeperCarry);
            if (state != _lastState)
                ChangeState(state);
            if (state == ElfState.Away)
                return;

            Vector3 position = transform.position;
            Vector3 moved = position - _lastPosition;
            _lastPosition = position;
            moved.y = 0f;

            if (state == ElfState.Walking)
            {
                _walked += moved.magnitude;
                _height = Mathf.Abs(Mathf.Sin(_walked / _hopLength * Mathf.PI)) * _hopHeight;
            }
            else
            {
                _walked = 0f;
                _height = Mathf.MoveTowards(_height, 0f, _landSpeed * Time.deltaTime);
            }

            if (state != ElfState.Arriving)
                _pop = Mathf.Min(1f, _pop + Time.deltaTime / _popDuration);

            float up = Ease.OutBack(_pop);
            float width = Mathf.LerpUnclamped(_flatScale.x, 1f, up);
            bool isOpening = state == ElfState.Opening;
            float shake = isOpening ? Mathf.Sin(Time.time * _shakesPerSecond * 2f * Mathf.PI) * _shakeAngle : 0f;

            _visual.localPosition = new Vector3(0f, _height, 0f);
            _visual.localRotation = Quaternion.Euler(isOpening ? _leanAngle : 0f, 0f, shake);
            _visual.localScale = new Vector3(width, Mathf.LerpUnclamped(_flatScale.y, 1f, up), width);
        }

        private void ChangeState(ElfState state)
        {
            if (state == ElfState.Arriving)
            {
                _pop = 0f;
                _height = 0f;
                _lastPosition = transform.position;
            }
            else if (_lastState == ElfState.Arriving && state != ElfState.Away)
            {
                _audio.Play();
            }

            _visual.gameObject.SetActive(state != ElfState.Away);
            _lastState = state;
        }
    }
}
