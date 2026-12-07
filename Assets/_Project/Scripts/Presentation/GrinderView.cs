using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// The machine at work: turning rollers, rattling, steam and scraps of toys, and a shower of sparks
    /// when the Joy comes out. Its lamp calls the player when the bag is full.
    /// </summary>
    public sealed class GrinderView : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private ToyGrinder _grinder;
        [SerializeField] private TextTable _texts;

        [Header("Parts")]
        [SerializeField, Tooltip("Rattles while grinding.")]
        private Transform _body;
        [SerializeField] private Transform _rollerA;
        [SerializeField] private Transform _rollerB;
        [SerializeField, Tooltip("Turn around their Z axis, every second one the other way.")]
        private Transform[] _gears;
        [SerializeField, Tooltip("Light up one after the other with the load.")]
        private Renderer[] _bar;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _counter;
        [SerializeField] private Renderer _lamp;
        [SerializeField] private Light _lampLight;

        [Header("Effects")]
        [SerializeField, Tooltip("Where the landing toys are heard.")]
        private Transform _mouth;
        [SerializeField] private ParticleSystem _steam;
        [SerializeField] private ParticleSystem _scraps;
        [SerializeField] private ParticleSystem _joy;
        [SerializeField] private int _joyCount = 120;
        [SerializeField] private AudioSource _hum;
        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioClip _payClip;
        [SerializeField, Tooltip("For a load of at least this many toys.")]
        private AudioClip _bigPayClip;
        [SerializeField] private int _bigLoad = 60;
        [SerializeField, Tooltip("Used in turn for toys that fall in.")]
        private AudioSource[] _landings;
        [SerializeField, Tooltip("Seconds a thrown toy flies.")]
        private float _flightSeconds = 0.5f;
        [SerializeField, Tooltip("Landings closer than this are heard as one.")]
        private float _landingGap = 0.035f;
        [SerializeField, Tooltip("Semitones the landings climb while the bag is emptied; they fit the music.")]
        private int[] _fillScale = { 0, 2, 4, 7, 9, 12, 14, 16, 19 };
        [SerializeField, Min(1), Tooltip("Landings on every note.")]
        private int _landingsPerNote = 2;
        [SerializeField, Tooltip("After this many seconds without a toy the notes start from below again.")]
        private float _fillPause = 0.5f;

        [Header("Movement")]
        [SerializeField] private float _idleSpin = 25f;
        [SerializeField] private float _grindSpin = 620f;
        [SerializeField, Tooltip("Compared to the rollers.")]
        private float _gearSpeed = 0.4f;
        [SerializeField] private float _rattle = 0.025f;
        [SerializeField] private float _rattleAngle = 1.2f;
        [SerializeField] private float _warmUpSeconds = 0.35f;

        [Header("Lamp")]
        [SerializeField] private Color _restColor = new Color(0.1f, 0.3f, 0.1f);
        [SerializeField] private Color _callColor = new Color(2.5f, 1.6f, 0.2f);
        [SerializeField] private Color _workColor = new Color(2.5f, 0.25f, 0.1f);
        [SerializeField] private float _lampIntensity = 6f;

        [Header("Bar")]
        [SerializeField, Tooltip("From the first lamps to the last ones.")]
        private Color[] _barColors = { new Color(1f, 0.14f, 0.1f), new Color(1f, 0.6f, 0.1f), new Color(0.15f, 0.85f, 0.25f) };
        [SerializeField, Tooltip("Glow of a lamp that is off and of one that is on.")]
        private Vector2 _barGlow = new Vector2(0.04f, 2.5f);
        [SerializeField, Tooltip("Slowest rise, in parts of the bar per second. While grinding it empties as fast as the machine works.")]
        private float _barSpeed = 0.12f;
        [SerializeField, Tooltip("How quickly the bar catches up with the toys that are in.")]
        private float _barFollow = 1.6f;
        [SerializeField, Tooltip("Extra glow of the light that runs along the bar while grinding.")]
        private float _barWave = 0.7f;

        private MaterialPropertyBlock _properties;
        private float _fill;
        private float _shownFill;
        private float _emptySpeed = 1f;
        private float _work;
        private float _angle;
        private float _nextLanding;
        private float _lastLanding = -10f;
        private readonly float[] _dueLandings = new float[64];
        private int _dueCount;
        private int _nextSource;
        private int _fillCount;
        private bool _isGrinding;
        private bool _isCalling;

        private void Awake()
        {
            _properties = new MaterialPropertyBlock();
            _title.text = _texts.Get("grinder.sign");
            foreach (AudioSource landing in _landings)
                landing.transform.position = _mouth.position;
        }

        private void OnEnable()
        {
            GameEvents.GrinderChanged += OnGrinderChanged;
            GameEvents.GrindStarted += OnGrindStarted;
            GameEvents.GrindFinished += OnGrindFinished;
            GameEvents.ToyThrown += OnToyThrown;
            GameEvents.BagChanged += OnBagChanged;
        }

        private void OnDisable()
        {
            GameEvents.GrinderChanged -= OnGrinderChanged;
            GameEvents.GrindStarted -= OnGrindStarted;
            GameEvents.GrindFinished -= OnGrindFinished;
            GameEvents.ToyThrown -= OnToyThrown;
            GameEvents.BagChanged -= OnBagChanged;
        }

        // Below the minimum the number the player needs to reach is the interesting one. The bar always shows the whole machine.
        private void OnGrinderChanged(int loaded, int capacity)
        {
            int goal = loaded < _grinder.MinToys ? _grinder.MinToys : capacity;
            _counter.SetText("{0} / {1}", (float)loaded, (float)goal);
            _fill = Mathf.Clamp01(loaded / (float)Mathf.Max(1, capacity));
        }

        private void OnGrindStarted(int toys, float seconds)
        {
            _isGrinding = true;
            _emptySpeed = 1f / Mathf.Max(0.1f, seconds);
            _steam.Play();
            _scraps.Play();
        }

        private void OnGrindFinished(int toys, double joy)
        {
            _isGrinding = false;
            _steam.Stop();
            _scraps.Stop();
            _joy.Emit(_joyCount);
            _audio.PlayOneShot(toys >= _bigLoad ? _bigPayClip : _payClip);
        }

        private void OnBagChanged(int count, int capacity) => _isCalling = count >= capacity;

        // Every toy is heard when it lands, not when it is thrown.
        private void OnToyThrown(ToyType toy, Vector3 from)
        {
            float due = Mathf.Max(Time.time + _flightSeconds, _nextLanding);
            if (_dueCount > 0 && due - _dueLandings[_dueCount - 1] < _landingGap || _dueCount == _dueLandings.Length)
                return;

            _dueLandings[_dueCount++] = due;
            _nextLanding = due + _landingGap;
        }

        private void PlayLandings()
        {
            int played = 0;
            while (played < _dueCount && _dueLandings[played] <= Time.time)
            {
                _fillCount = Time.time > _lastLanding + _fillPause ? 0 : _fillCount + 1;
                _lastLanding = Time.time;
                AudioSource source = _landings[_nextSource];
                _nextSource = (_nextSource + 1) % _landings.Length;
                int note = Mathf.Min(_fillScale.Length - 1, _fillCount / _landingsPerNote);
                source.pitch = Mathf.Pow(2f, _fillScale[note] / 12f);
                source.PlayOneShot(source.clip);
                played++;
            }

            if (played == 0)
                return;

            _dueCount -= played;
            System.Array.Copy(_dueLandings, played, _dueLandings, 0, _dueCount);
        }

        private void Update()
        {
            _work = Mathf.MoveTowards(_work, _isGrinding ? 1f : 0f, Time.deltaTime / _warmUpSeconds);
            _angle += Mathf.Lerp(_idleSpin, _grindSpin, _work) * Time.deltaTime;
            _rollerA.localRotation = Quaternion.Euler(-_angle, 0f, 0f);
            _rollerB.localRotation = Quaternion.Euler(_angle, 0f, 0f);
            for (int i = 0; i < _gears.Length; i++)
                _gears[i].localRotation = Quaternion.Euler(0f, 0f, _angle * (i % 2 == 0 ? _gearSpeed : -_gearSpeed));

            float time = Time.time * 28f;
            _body.localPosition = new Vector3(Mathf.Sin(time), Mathf.Abs(Mathf.Sin(time * 1.3f)), 0f) * (_rattle * _work);
            _body.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(time * 0.8f) * _rattleAngle * _work);

            _hum.volume = _work;
            _hum.pitch = 0.7f + 0.3f * _work;
            if (_work > 0f && !_hum.isPlaying)
                _hum.Play();
            else if (_work <= 0f && _hum.isPlaying)
                _hum.Stop();

            PlayLandings();
            UpdateLamp();
            UpdateBar();
        }

        private void UpdateBar()
        {
            float speed = _fill > _shownFill ? Mathf.Max(_barSpeed, (_fill - _shownFill) * _barFollow) : _emptySpeed;
            _shownFill = Mathf.MoveTowards(_shownFill, _fill, Time.deltaTime * speed);
            for (int i = 0; i < _bar.Length; i++)
            {
                float wave = Mathf.Max(0f, Mathf.Sin(Time.time * 9f - i * 0.8f)) * _barWave * _work;
                float glow = Mathf.Lerp(_barGlow.x, _barGlow.y + wave, Mathf.Clamp01(_shownFill * _bar.Length - i));
                // Red at the start of the bar, through yellow, to green at its end.
                float along = i / (float)Mathf.Max(1, _bar.Length - 1) * (_barColors.Length - 1);
                int from = Mathf.Min((int)along, _barColors.Length - 2);
                Color color = Color.Lerp(_barColors[from], _barColors[from + 1], along - from);
                // The lamps are unlit: their color is their light.
                _properties.SetColor(BaseColorId, color * Mathf.Max(0.3f, glow));
                _bar[i].SetPropertyBlock(_properties);
            }
        }

        private void UpdateLamp()
        {
            float blink = 0.5f + 0.5f * Mathf.Sin(Time.time * 7f);
            Color color = _isGrinding ? _workColor : _isCalling ? Color.Lerp(_restColor, _callColor, blink) : _restColor;
            _properties.Clear();
            _properties.SetColor(EmissionId, color);
            _lamp.SetPropertyBlock(_properties);
            _lampLight.color = _isGrinding ? new Color(1f, 0.35f, 0.15f) : new Color(1f, 0.75f, 0.25f);
            _lampLight.intensity = _isGrinding ? _lampIntensity : _isCalling ? _lampIntensity * blink : 0f;
        }
    }
}
