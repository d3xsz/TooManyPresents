using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    public enum WinSize
    {
        Small,
        Medium,
        Big
    }

    /// <summary>
    /// Makes every box in the player's hands sound like a slot machine: a few ticks just before a
    /// large box gives in, then a win as big as the toy is worth compared to the toys before it.
    /// </summary>
    public sealed class WinSounds : MonoBehaviour
    {
        [SerializeField] private AudioSource _tick;
        [SerializeField] private AudioSource _win;
        [SerializeField] private AudioClip[] _smallClips;
        [SerializeField] private AudioClip _mediumClip;
        [SerializeField] private AudioClip _bigClip;

        [Header("Ticks")]
        [SerializeField, Tooltip("Semitones of the last strokes before the box opens, one tick each; they fit the music.")]
        private int[] _scale = { 4, 7, 12 };

        [SerializeField, Tooltip("Boxes with fewer strokes have no ticks.")]
        private int _minStrokes = 8;

        [Header("Wins")]
        [SerializeField, Tooltip("Times the usual value for a medium win.")]
        private float _mediumRatio = 2.5f;
        [SerializeField, Tooltip("Times the usual value for a big win.")]
        private float _bigRatio = 6f;
        [SerializeField, Range(0f, 1f), Tooltip("How quickly the usual value follows the toys.")]
        private float _getsUsedTo = 0.08f;
        [SerializeField, Tooltip("Seconds between two small wins, so the fastest tools do not rattle.")]
        private float _smallGap = 0.15f;

        private double _usual;
        private float _nextSmall;
        private int _nextClip;
        private GiftBox _goldenBox;

        private void OnEnable()
        {
            GameEvents.GiftOpenStepped += OnGiftOpenStepped;
            GameEvents.GoldenToyFound += OnGoldenToyFound;
            GameEvents.GiftOpened += OnGiftOpened;
        }

        private void OnDisable()
        {
            GameEvents.GiftOpenStepped -= OnGiftOpenStepped;
            GameEvents.GoldenToyFound -= OnGoldenToyFound;
            GameEvents.GiftOpened -= OnGiftOpened;
        }

        public WinSize SizeOf(double value, double usual) =>
            value >= usual * _bigRatio ? WinSize.Big : value >= usual * _mediumRatio ? WinSize.Medium : WinSize.Small;

        private void OnGiftOpenStepped(GiftBox box, int step, int totalSteps)
        {
            if (!box.IsHeld || box.State == GiftBoxState.Opened || totalSteps < _minStrokes)
                return;

            // The last stroke is the win itself.
            int note = step - (totalSteps - _scale.Length);
            if (note < 0)
                return;

            _tick.pitch = Mathf.Pow(2f, _scale[note] / 12f);
            _tick.Play();
        }

        private void OnGoldenToyFound(GiftBox box) => _goldenBox = box;

        private void OnGiftOpened(GiftBox box, ToyType toy, double value)
        {
            bool isGolden = box == _goldenBox;
            _goldenBox = null;
            if (!box.IsHeld)
                return;

            // The toy alone: a high combo must not turn every box into a big win.
            double usual = _usual > 0d ? _usual : toy.Value;
            _usual = usual + (toy.Value - usual) * _getsUsedTo;

            // Golden toys and star boxes have a sound of their own.
            if (!isGolden && box.Type.OpenJingle == null)
                Play(SizeOf(toy.Value, usual));
        }

        private void Play(WinSize size)
        {
            if (size == WinSize.Big)
            {
                _win.PlayOneShot(_bigClip);
            }
            else if (size == WinSize.Medium)
            {
                _win.PlayOneShot(_mediumClip);
            }
            else if (Time.time >= _nextSmall)
            {
                _nextSmall = Time.time + _smallGap;
                _win.PlayOneShot(_smallClips[_nextClip]);
                _nextClip = (_nextClip + 1) % _smallClips.Length;
            }
        }
    }
}
