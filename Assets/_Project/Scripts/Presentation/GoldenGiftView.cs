using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// The Golden Gift opens like every other gift, only grander: the ribbon flies off, every step rips gold
    /// paper off the box below, light leaks out between the flaps and at the end they burst open, a column of
    /// light shoots up and the key rises out of it.
    /// </summary>
    public sealed class GoldenGiftView : MonoBehaviour
    {
        [SerializeField] private GoldenGift _gift;
        [SerializeField] private Transform _visual;
        [SerializeField] private Transform _ribbon;
        [SerializeField, Tooltip("Pieces of wrapping paper in the order in which they are ripped off.")]
        private Transform[] _paper = new Transform[0];
        [SerializeField, Tooltip("Their origin is the hinge: front, back, left, right.")]
        private Transform[] _flaps = new Transform[0];
        [SerializeField, Tooltip("Grows out of the box along its Y axis.")]
        private Transform _light;
        [SerializeField, Tooltip("Shines from inside the box, brighter the more it opens.")]
        private Light _glow;
        [SerializeField] private Transform _key;

        [Header("Closed")]
        [SerializeField] private float _appearDuration = 0.8f;
        [SerializeField] private float _focusScale = 0.06f;

        [Header("Every step")]
        [SerializeField] private float _punchDuration = 0.35f;
        [SerializeField] private float _punchSquash = 0.2f;
        [SerializeField] private float _punchTilt = 12f;
        [SerializeField, Tooltip("Extra size by the time of the last step.")]
        private float _swelling = 0.15f;

        [Header("Ribbon and paper")]
        [SerializeField] private float _ribbonDuration = 0.5f;
        [SerializeField] private float _ribbonRise = 0.9f;
        [SerializeField] private float _ribbonSpin = 300f;
        [SerializeField] private float _ripDuration = 0.6f;
        [SerializeField] private float _ripDistance = 0.9f;
        [SerializeField] private float _ripFall = 1.2f;
        [SerializeField] private float _ripSpin = 320f;

        [Header("Flaps and light")]
        [SerializeField] private float[] _flapAngles = { 200f, 196f, 160f, 156f };
        [SerializeField, Range(0f, 1f), Tooltip("How far the flaps are up per step before the last one.")]
        private float _flapPeek = 0.16f;
        [SerializeField] private float _flapDuration = 0.45f;
        [SerializeField, Tooltip("Height of the light while it leaks and when the box is open, in box sizes.")]
        private Vector2 _lightHeight = new Vector2(0.6f, 6f);
        [SerializeField] private Vector2 _glowIntensity = new Vector2(1.5f, 9f);

        [Header("Open")]
        [SerializeField] private float _openDuration = 2.4f;
        [SerializeField] private float _keyRise = 1.4f;
        [SerializeField] private float _keySpin = 720f;

        private float[] _ripTimes = new float[0];
        private Vector3[] _paperPositions = new Vector3[0];
        private Quaternion[] _paperRotations = new Quaternion[0];
        private Vector3[] _paperScales = new Vector3[0];
        private Quaternion[] _flapRotations = new Quaternion[0];
        private bool _isFocused;
        private bool _isOpen;
        private float _appear;
        private float _punch;
        private float _ribbonTime = -1f;
        private float _openTime;
        private float _progress;
        private float _openness;
        private float _opennessFrom;
        private float _opennessTo;
        private float _flapTime = 1f;

        private void Awake()
        {
            _ripTimes = new float[_paper.Length];
            _paperPositions = new Vector3[_paper.Length];
            _paperRotations = new Quaternion[_paper.Length];
            _paperScales = new Vector3[_paper.Length];
            for (int i = 0; i < _paper.Length; i++)
            {
                _paperPositions[i] = _paper[i].localPosition;
                _paperRotations[i] = _paper[i].localRotation;
                _paperScales[i] = _paper[i].localScale;
            }

            _flapRotations = new Quaternion[_flaps.Length];
            for (int i = 0; i < _flaps.Length; i++)
                _flapRotations[i] = _flaps[i].localRotation;
        }

        private void OnEnable()
        {
            GameEvents.OpenableFocused += OnOpenableFocused;
            GameEvents.GoldenGiftStepped += OnStepped;
            _appear = 0f;
            _punch = 1f;
            _key.gameObject.SetActive(false);
            _light.gameObject.SetActive(false);
            _glow.intensity = 0f;
            for (int i = 0; i < _ripTimes.Length; i++)
                _ripTimes[i] = -1f;
        }

        private void OnDisable()
        {
            GameEvents.OpenableFocused -= OnOpenableFocused;
            GameEvents.GoldenGiftStepped -= OnStepped;
        }

        private void OnOpenableFocused(IOpenable openable) => _isFocused = ReferenceEquals(openable, _gift);

        private void OnStepped(int step, int totalSteps)
        {
            _punch = 0f;
            _progress = step / (float)totalSteps;
            _isOpen = step >= totalSteps;

            // The first step takes the ribbon, the ones up to the last rip the paper, the last opens it.
            if (step == 1)
                _ribbonTime = 0f;
            int paperSteps = Mathf.Max(1, totalSteps - 2);
            int ripped = step <= 1 ? 0 : Mathf.Min(_paper.Length, Mathf.CeilToInt((step - 1) * _paper.Length / (float)paperSteps));
            for (int i = 0; i < ripped; i++)
            {
                if (_ripTimes[i] < 0f)
                    _ripTimes[i] = 0f;
            }

            // While the last pieces go, the flaps lift a little and light leaks out.
            float target = _isOpen ? 1.08f : Mathf.Max(0f, step - (totalSteps - 3)) * _flapPeek;
            if (!Mathf.Approximately(target, _opennessTo))
            {
                _opennessFrom = _openness;
                _opennessTo = target;
                _flapTime = 0f;
            }

            _key.gameObject.SetActive(_isOpen);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            _appear = Mathf.Min(1f, _appear + deltaTime / _appearDuration);
            _punch = Mathf.Min(1f, _punch + deltaTime / _punchDuration);

            float force = 1f + _progress;
            float squash = Ease.Wobble(_punch, 1f) * _punchSquash * force;
            float tilt = Ease.Wobble(_punch, 2f) * _punchTilt * force;
            float size = Ease.OutBack(_appear) * (1f + _progress * _swelling + (_isFocused ? _focusScale : 0f));
            _visual.localRotation = Quaternion.Euler(0f, 0f, tilt);
            _visual.localScale = new Vector3(size * (1f + squash), size * (1f - squash), size * (1f + squash));

            PoseRibbon(deltaTime);
            for (int i = 0; i < _paper.Length; i++)
                PosePaper(i, deltaTime);
            PoseFlaps(deltaTime);
            if (_isOpen)
                PoseKey(deltaTime);
        }

        private void PoseRibbon(float deltaTime)
        {
            if (_ribbonTime < 0f)
                return;

            _ribbonTime = Mathf.Min(1f, _ribbonTime + deltaTime / _ribbonDuration);
            float t = _ribbonTime;
            _ribbon.gameObject.SetActive(t < 1f);
            _ribbon.localPosition = Vector3.up * (Ease.OutCubic(t) * _ribbonRise);
            _ribbon.localRotation = Quaternion.Euler(0f, t * _ribbonSpin, t * 30f);
            _ribbon.localScale = Vector3.one * ((1f + 0.3f * Mathf.Sin(t * Mathf.PI)) * (1f - t * t));
        }

        private void PosePaper(int index, float deltaTime)
        {
            if (_ripTimes[index] < 0f || _ripTimes[index] >= 1f)
                return;

            _ripTimes[index] = Mathf.Min(1f, _ripTimes[index] + deltaTime / _ripDuration);
            float t = _ripTimes[index];
            Transform piece = _paper[index];
            piece.gameObject.SetActive(t < 1f);
            Vector3 start = _paperPositions[index];
            Vector3 outwards = (start - new Vector3(0f, 0.5f, 0f)).normalized;
            float side = index % 2 == 0 ? 1f : -1f;
            piece.localPosition = start + outwards * (Ease.OutCubic(t) * _ripDistance) + Vector3.down * (t * t * _ripFall);
            piece.localRotation = Quaternion.Euler(t * _ripSpin, side * t * _ripSpin * 0.6f, side * t * _ripSpin) * _paperRotations[index];
            piece.localScale = _paperScales[index] * (1f - t * t * t);
        }

        private void PoseFlaps(float deltaTime)
        {
            if (_flapTime >= 1f && _openness <= 0f)
                return;

            _flapTime = Mathf.Min(1f, _flapTime + deltaTime / _flapDuration);
            _openness = Mathf.LerpUnclamped(_opennessFrom, _opennessTo, _isOpen ? Ease.OutBack(_flapTime) : Ease.OutCubic(_flapTime));
            for (int i = 0; i < _flaps.Length && i < _flapAngles.Length; i++)
                _flaps[i].localRotation = _flapRotations[i] * Quaternion.Euler(-_openness * _flapAngles[i], 0f, 0f);

            bool isLit = _openness > 0f;
            _light.gameObject.SetActive(isLit);
            float height = _isOpen ? Mathf.Lerp(_lightHeight.x, _lightHeight.y, Ease.OutCubic(_flapTime)) : _lightHeight.x * _openness / _flapPeek;
            _light.localScale = new Vector3(_isOpen ? 1.3f : 1f, height, _isOpen ? 1.3f : 1f);
            _glow.intensity = isLit ? Mathf.Lerp(_glowIntensity.x, _glowIntensity.y, _isOpen ? _flapTime : 0f) : 0f;
        }

        private void PoseKey(float deltaTime)
        {
            _openTime = Mathf.Min(1f, _openTime + deltaTime / _openDuration);
            float eased = Ease.OutCubic(_openTime);
            _key.localPosition = Vector3.up * (0.3f + eased * _keyRise + Mathf.Sin(_openTime * 9f) * 0.03f * eased);
            _key.localRotation = Quaternion.Euler(0f, eased * _keySpin, 0f);
            _key.localScale = Vector3.one * (0.4f + 0.6f * Ease.OutBack(Mathf.Clamp01(_openTime * 2f)));
        }
    }
}
