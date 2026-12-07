using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// The name of every toy that comes out of a box, how many boxes a blast opens, and the Joy of every load
    /// of the grinder and every win of the slot machine in big letters. Uses a fixed set of texts in turn; when all are busy the oldest one is reused.
    /// </summary>
    public sealed class RewardPopups : MonoBehaviour
    {
        private struct Popup
        {
            public Vector3 WorldPosition;
            public bool IsOnScreen;
            public float Rise;
            public float Age;
            public float Lifetime;
            public float Size;
            public Color Color;
        }

        [SerializeField, Tooltip("The player's camera; set on the instance in the scene.")]
        private Camera _camera;
        [SerializeField] private TextTable _toyNames;
        [SerializeField] private TMP_Text[] _texts;
        [SerializeField] private float _growDuration = 0.15f;

        [Header("Toys")]
        [SerializeField] private float _toyLifetime = 1.1f;
        [SerializeField, Tooltip("Metres the text climbs during its life.")]
        private float _toyRise = 0.5f;
        [SerializeField, Tooltip("Metres above the place of the effects.")]
        private float _toyHeight = 0.18f;
        [SerializeField, Tooltip("Extra size each time the value doubles.")]
        private float _sizePerDoubling = 0.07f;
        [SerializeField] private float _toySize = 0.65f;
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField, Tooltip("For toys that combo or snowstorm made more valuable.")]
        private Color _boostedColor = new Color(1f, 0.8f, 0.25f);
        [SerializeField, Tooltip("For toys that are worth at least the value below.")]
        private Color _preciousColor = new Color(0.65f, 0.88f, 1f);
        [SerializeField] private double _preciousValue = 20d;
        [SerializeField] private Color _goldenColor = new Color(1f, 0.7f, 0.1f);
        [SerializeField, Tooltip("Extra size of golden toys.")]
        private float _goldenSize = 0.45f;

        [Header("Blasts")]
        [SerializeField] private float _blastSize = 1.1f;
        [SerializeField] private float _blastHeight = 0.9f;
        [SerializeField] private Color _blastColor = new Color(1f, 0.45f, 0.15f);

        [Header("Joy")]
        [SerializeField] private float _joyLifetime = 2f;
        [SerializeField] private float _joySize = 1.6f;
        [SerializeField, Tooltip("Share of the screen, from the bottom left.")]
        private Vector2 _joyPosition = new Vector2(0.5f, 0.68f);
        [SerializeField, Tooltip("Share of the screen height.")]
        private float _joyRise = 0.08f;

        private Popup[] _popups;
        private int _next;
        private GiftBox _goldenBox;
        private float _combo = 1f;
        private bool _isStorm;

        private void Awake()
        {
            _popups = new Popup[_texts.Length];
            for (int i = 0; i < _texts.Length; i++)
                _texts[i].enabled = false;
        }

        private void OnEnable()
        {
            GameEvents.GoldenToyFound += OnGoldenToyFound;
            GameEvents.GiftBlasted += OnGiftBlasted;
            GameEvents.ComboChanged += OnComboChanged;
            GameEvents.SnowstormStarted += OnSnowstormStarted;
            GameEvents.SnowstormEnded += OnSnowstormEnded;
            GameEvents.GiftOpened += OnGiftOpened;
            GameEvents.GrindFinished += OnGrindFinished;
            GameEvents.SlotFinished += OnSlotFinished;
            GameEvents.EventTargetPaid += OnEventTargetPaid;
        }

        private void OnDisable()
        {
            GameEvents.GoldenToyFound -= OnGoldenToyFound;
            GameEvents.GiftBlasted -= OnGiftBlasted;
            GameEvents.ComboChanged -= OnComboChanged;
            GameEvents.SnowstormStarted -= OnSnowstormStarted;
            GameEvents.SnowstormEnded -= OnSnowstormEnded;
            GameEvents.GiftOpened -= OnGiftOpened;
            GameEvents.GrindFinished -= OnGrindFinished;
            GameEvents.SlotFinished -= OnSlotFinished;
            GameEvents.EventTargetPaid -= OnEventTargetPaid;
        }

        // GiftOpened for the same box follows at once.
        private void OnGoldenToyFound(GiftBox box) => _goldenBox = box;

        private void OnComboChanged(int count, float multiplier) => _combo = multiplier;

        private void OnSnowstormStarted(float duration) => _isStorm = true;

        private void OnSnowstormEnded() => _isStorm = false;

        private void OnGiftBlasted(Vector3 origin, int count) =>
            Show(string.Format(_toyNames.Get("blast.popup"), count), new Popup
            {
                WorldPosition = origin + Vector3.up * _blastHeight,
                Rise = _toyRise,
                Lifetime = _joyLifetime,
                Size = _blastSize,
                Color = _blastColor
            });

        private void OnGiftOpened(GiftBox box, ToyType toy, double value)
        {
            bool isGolden = box == _goldenBox;
            _goldenBox = null;
            bool isPrecious = toy.Value >= _preciousValue;

            // A blast has its own text; thirty names at once would hide it.
            if (box.IsBlasted && !isPrecious)
                return;

            // The upgrades and the floor raise every toy alike, so they do not count here.
            bool isBoosted = _isStorm || box.IsHeld && _combo > 1f;
            string name = _toyNames.Get(toy.NameKey);
            float size = _toySize + Mathf.Log(Mathf.Max(1f, (float)toy.Value * (box.IsHeld ? _combo : 1f)), 2f) * _sizePerDoubling;
            Show(isGolden ? string.Format(_toyNames.Get("toy.golden"), name) : name, new Popup
            {
                WorldPosition = box.BurstPoint + Vector3.up * _toyHeight,
                Rise = _toyRise,
                Lifetime = _toyLifetime,
                Size = isGolden ? size + _goldenSize : size,
                Color = isGolden ? _goldenColor : isPrecious ? _preciousColor : isBoosted ? _boostedColor : _normalColor
            });
        }

        private void OnGrindFinished(int toys, double joy) => ShowJoy(joy);

        private void OnEventTargetPaid(Vector3 at, double joy) => Show("+" + NumberFormatter.Short(joy), new Popup
        {
            WorldPosition = at + Vector3.up * _toyHeight,
            Rise = _toyRise,
            Lifetime = _joyLifetime,
            Size = _blastSize,
            Color = _boostedColor
        });

        private void OnSlotFinished(SlotSpin spin)
        {
            if (spin.Win > 0d)
                ShowJoy(spin.Win);
        }

        private void ShowJoy(double joy) => Show("+" + NumberFormatter.Short(joy), new Popup
        {
            WorldPosition = _joyPosition,
            IsOnScreen = true,
            Rise = _joyRise,
            Lifetime = _joyLifetime,
            Size = _joySize,
            Color = _boostedColor
        });

        private void Show(string text, Popup popup)
        {
            _popups[_next] = popup;
            _texts[_next].text = text;
            _texts[_next].transform.SetAsLastSibling();
            _next = (_next + 1) % _popups.Length;
        }

        // After the player has moved and turned, so the texts do not lag behind the view.
        private void LateUpdate()
        {
            for (int i = 0; i < _popups.Length; i++)
            {
                if (_popups[i].Age < _popups[i].Lifetime)
                    UpdatePopup(ref _popups[i], _texts[i]);
            }
        }

        private void UpdatePopup(ref Popup popup, TMP_Text text)
        {
            float t = popup.Age / popup.Lifetime;
            popup.Age += Time.deltaTime;

            Vector3 place = popup.WorldPosition + Vector3.up * (Ease.OutCubic(t) * popup.Rise);
            Vector3 screen = popup.IsOnScreen
                ? new Vector3(place.x * Screen.width, place.y * Screen.height, 1f)
                : _camera.WorldToScreenPoint(place);
            text.enabled = popup.Age < popup.Lifetime && screen.z > 0f;
            if (!text.enabled)
                return;

            float grow = Ease.OutBack(Mathf.Clamp01(popup.Age / _growDuration));
            screen.z = 0f;
            text.transform.position = screen;
            text.transform.localScale = Vector3.one * (popup.Size * grow);

            Color color = popup.Color;
            color.a = 1f - t * t * t;
            text.color = color;
        }
    }
}
