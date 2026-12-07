using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// The slot machine in the corner: hidden until it is bought, then it pops up. The lever goes down, the
    /// reels with real toys stop one after the other, the bulbs blink and coins fly when something is won.
    /// </summary>
    public sealed class SlotMachineView : MonoBehaviour
    {
        private static readonly int ColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private SlotMachine _slot;
        [SerializeField] private TextTable _texts;

        [Header("Parts")]
        [SerializeField, Tooltip("Everything that can be seen.")]
        private Transform _model;
        [SerializeField, Tooltip("From left to right. They turn around their X axis and look along Z.")]
        private Transform[] _reels;
        [SerializeField] private Transform _lever;
        [SerializeField, Tooltip("Two groups that blink in turn.")]
        private Renderer[] _bulbs;
        [SerializeField] private Light _light;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _display;
        [SerializeField, Tooltip("One place for every prize; its toy goes there.")]
        private Transform[] _prizePlaces;
        [SerializeField] private TMP_Text[] _prizeLabels;
        [SerializeField] private float _prizeToySize = 0.12f;

        [Header("Bets")]
        [SerializeField, Tooltip("One for every bet; they go down along their local Y axis.")]
        private Renderer[] _betButtons;
        [SerializeField] private TMP_Text[] _betLabels;
        [SerializeField] private Color _betColor = new Color(0.55f, 0.48f, 0.38f);
        [SerializeField] private Color _chosenColor = new Color(1f, 0.72f, 0.2f);
        [SerializeField] private float _chosenGlow = 0.8f;
        [SerializeField] private float _buttonDepth = 0.014f;

        [Header("Reels")]
        [SerializeField] private float _reelRadius = 0.28f;
        [SerializeField] private float _toySize = 0.2f;
        [SerializeField] private float _turnsPerSecond = 2f;
        [SerializeField, Range(0.01f, 0.5f), Tooltip("Part of the time in which a reel gets going.")]
        private float _startPart = 0.2f;
        [SerializeField, Tooltip("Degrees a reel swings after it has stopped.")]
        private float _bounce = 9f;
        [SerializeField] private float _bounceSeconds = 0.3f;

        [Header("Movement")]
        [SerializeField] private float _leverAngle = 75f;
        [SerializeField] private float _leverDownSeconds = 0.14f;
        [SerializeField] private float _leverUpSeconds = 0.45f;
        [SerializeField] private float _popSeconds = 0.6f;
        [SerializeField, Tooltip("Size while it pops up.")]
        private AnimationCurve _pop = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.6f, 1.12f), new Keyframe(1f, 1f));
        [SerializeField] private float _winSeconds = 2.2f;
        [SerializeField, Tooltip("How much the winning toys grow.")]
        private float _winGrow = 0.3f;

        [Header("Lights")]
        [SerializeField] private Color _dark = new Color(0.45f, 0.25f, 0.1f);
        [SerializeField] private Color _bright = new Color(2.6f, 1.8f, 0.7f);
        [SerializeField, Tooltip("Changes per second while resting, turning and winning.")]
        private Vector3 _blinks = new Vector3(1.2f, 8f, 14f);
        [SerializeField] private float _lightIntensity = 1.2f;
        [SerializeField] private float _winLightIntensity = 5f;

        [Header("Win")]
        [SerializeField] private ParticleSystem _coins;
        [SerializeField] private ParticleSystem _confetti;
        [SerializeField] private int _coinsPerPayout = 14;
        [SerializeField] private int _maxCoins = 300;
        [SerializeField] private int _confettiCount = 160;
        [SerializeField, Tooltip("Times the bet from which a win is a big one.")]
        private double _bigPayout = 5d;

        [Header("Sounds")]
        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioSource _turning;
        [SerializeField] private AudioSource _stop;
        [SerializeField, Tooltip("Semitones of the reels that stop.")]
        private int[] _stopNotes = { 0, 4, 7 };
        [SerializeField] private AudioClip _leverClip;
        [SerializeField] private AudioClip _tickClip;
        [SerializeField] private AudioClip _chooseClip;
        [SerializeField] private AudioClip _mediumClip;
        [SerializeField] private AudioClip _bigClip;
        [SerializeField] private AudioClip _jackpotClip;
        [SerializeField] private AudioClip _stormClip;
        [SerializeField] private AudioClip _arriveClip;
        [SerializeField] private AudioClip _refuseClip;

        private MaterialPropertyBlock _properties;
        private Transform[][] _toys;
        private Vector3[] _buttonPlaces;
        private Reel[] _states;
        private SlotSpin _spin;
        private float _sinceSpin = float.MaxValue;
        private float _sinceWin = float.MaxValue;
        private float _sincePop = float.MaxValue;
        private float _messageLeft;
        private double _shownBet = -1d;
        private bool _isTurning;
        private bool _hasWon;
        private bool _isSlow;

        private struct Reel
        {
            public float From;
            public float To;
            public bool HasStopped;
            public int LastToy;
        }

        private void Awake()
        {
            _properties = new MaterialPropertyBlock();
            _title.text = _texts.Get("slot.title");
            BuildReels();
            ShowPrizes();
            NameBets();
        }

        private void Start()
        {
            _model.gameObject.SetActive(_slot.IsUnlocked);
            ShowChoice(_slot.BetChoice);
            ShowBet();
        }

        private void OnEnable()
        {
            GameEvents.UpgradePurchased += OnUpgradePurchased;
            GameEvents.CurrencyChanged += OnCurrencyChanged;
            GameEvents.SlotBetChosen += OnBetChosen;
            GameEvents.SlotSpun += OnSpun;
            GameEvents.SlotFinished += OnFinished;
            GameEvents.SlotRefused += OnRefused;
        }

        private void OnDisable()
        {
            GameEvents.UpgradePurchased -= OnUpgradePurchased;
            GameEvents.CurrencyChanged -= OnCurrencyChanged;
            GameEvents.SlotBetChosen -= OnBetChosen;
            GameEvents.SlotSpun -= OnSpun;
            GameEvents.SlotFinished -= OnFinished;
            GameEvents.SlotRefused -= OnRefused;
        }

        private void OnUpgradePurchased(UpgradeDefinition definition, int newLevel)
        {
            if (_model.gameObject.activeSelf || !_slot.IsUnlocked)
                return;

            _model.gameObject.SetActive(true);
            _sincePop = 0f;
            _confetti.Emit(_confettiCount);
            _audio.PlayOneShot(_arriveClip);
            ShowBet();
        }

        private void OnCurrencyChanged(CurrencyId id, double newValue, double delta)
        {
            if (id == CurrencyId.Joy && !_isTurning && _messageLeft <= 0f && _model.gameObject.activeSelf && _slot.Bet != _shownBet)
                ShowBet();
        }

        private void OnBetChosen(int choice)
        {
            ShowChoice(choice);
            ShowBet();
            _audio.PlayOneShot(_chooseClip);
        }

        private void OnSpun(SlotSpin spin)
        {
            _spin = spin;
            _sinceSpin = 0f;
            _sinceWin = float.MaxValue;
            _messageLeft = 0f;
            _isTurning = true;
            _hasWon = false;
            SetToySize(1f);
            WriteBet(spin.Bet);
            _audio.PlayOneShot(_leverClip);
            _turning.Play();

            int last = _states.Length - 1;
            _isSlow = spin.Seconds[last] > _slot.Config.SecondsOf(last);
            for (int i = 0; i <= last; i++)
            {
                float from = Mathf.Repeat(_states[i].To, 360f);
                float way = Mathf.Repeat(-spin.Stops[i] * StepOf(i) - from, 360f);
                _states[i] = new Reel
                {
                    From = from,
                    To = from + way + 360f * Mathf.Max(1, Mathf.RoundToInt(spin.Seconds[i] * _turnsPerSecond)),
                    LastToy = int.MinValue
                };
            }
        }

        private void OnFinished(SlotSpin spin)
        {
            _isTurning = false;
            _turning.Stop();
            if (spin.Prize == null)
            {
                ShowBet();
                return;
            }

            _hasWon = true;
            _sinceWin = 0f;
            _messageLeft = _winSeconds;
            _display.text = spin.Prize.IsJackpot ? _texts.Get("slot.jackpot") : "+" + NumberFormatter.Short(spin.Win);
            _coins.Emit(Mathf.Min(_maxCoins, Mathf.CeilToInt((float)spin.Prize.Payout * _coinsPerPayout)));
            if (spin.Prize.IsJackpot)
                _confetti.Emit(_confettiCount);
            _audio.PlayOneShot(ClipOf(spin.Prize));
        }

        private void OnRefused()
        {
            _messageLeft = _winSeconds;
            _display.text = _texts.Get("slot.poor");
            _audio.PlayOneShot(_refuseClip);
        }

        private AudioClip ClipOf(SlotPrize prize)
        {
            if (prize.IsJackpot)
                return _jackpotClip;
            if (prize.StartsSnowstorm)
                return _stormClip;
            return prize.Payout >= _bigPayout ? _bigClip : _mediumClip;
        }

        private void Update()
        {
            if (!_model.gameObject.activeSelf)
                return;

            UpdatePop();
            UpdateLever();
            for (int i = 0; i < _reels.Length; i++)
                UpdateReel(i);
            _sinceSpin += Time.deltaTime;
            UpdateWin();
            UpdateLights();

            if (_messageLeft <= 0f)
                return;

            _messageLeft -= Time.deltaTime;
            if (_messageLeft <= 0f)
                ShowBet();
        }

        private void UpdatePop()
        {
            if (_sincePop >= _popSeconds)
                return;

            _sincePop += Time.deltaTime;
            _model.localScale = Vector3.one * (_sincePop < _popSeconds ? _pop.Evaluate(_sincePop / _popSeconds) : 1f);
        }

        private void UpdateLever()
        {
            float down = _sinceSpin < _leverDownSeconds
                ? _sinceSpin / _leverDownSeconds
                : 1f - Mathf.SmoothStep(0f, 1f, (_sinceSpin - _leverDownSeconds) / _leverUpSeconds);
            _lever.localRotation = Quaternion.Euler(_leverAngle * down, 0f, 0f);
        }

        private void UpdateReel(int index)
        {
            if (_spin == null)
                return;

            ref Reel reel = ref _states[index];
            float seconds = _spin.Seconds[index];
            float angle = reel.To;
            if (_sinceSpin < seconds)
            {
                bool isSlow = _isSlow && index == _states.Length - 1;
                angle = Mathf.Lerp(reel.From, reel.To, Way(_sinceSpin / seconds, isSlow));
                if (isSlow && _states[index - 1].HasStopped)
                    TickForToys(ref reel, angle, StepOf(index));
            }
            else
            {
                if (!reel.HasStopped)
                {
                    reel.HasStopped = true;
                    _stop.pitch = Mathf.Pow(2f, _stopNotes[index % _stopNotes.Length] / 12f);
                    _stop.PlayOneShot(_stop.clip);
                }

                float since = (_sinceSpin - seconds) / _bounceSeconds;
                if (since < 1f)
                    angle += Mathf.Sin(since * Mathf.PI * 3f) * (1f - since) * _bounce;
            }

            _reels[index].localRotation = Quaternion.Euler(angle, 0f, 0f);
        }

        /// <summary>Gets going, then turns evenly; a slow one gets slower and slower at the end.</summary>
        private float Way(float time, bool isSlow)
        {
            float way = time < _startPart ? time * time / (2f * _startPart) : time - _startPart * 0.5f;
            way /= 1f - _startPart * 0.5f;
            return isSlow ? 1f - (1f - way) * (1f - way) : way;
        }

        private void TickForToys(ref Reel reel, float angle, float step)
        {
            int toy = Mathf.FloorToInt(angle / step + 0.5f);
            if (reel.LastToy != int.MinValue && toy != reel.LastToy)
                _audio.PlayOneShot(_tickClip);
            reel.LastToy = toy;
        }

        private void UpdateWin()
        {
            if (_sinceWin >= _winSeconds)
                return;

            _sinceWin += Time.deltaTime;
            float left = Mathf.Clamp01(1f - _sinceWin / _winSeconds);
            SetToySize(1f + _winGrow * Mathf.Abs(Mathf.Sin(_sinceWin * 8f)) * left);
            if (_sinceWin >= _winSeconds)
                _hasWon = false;
        }

        private void SetToySize(float factor)
        {
            for (int i = 0; i < _toys.Length; i++)
                _toys[i][_spin.Stops[i]].localScale = Vector3.one * (_toySize * factor);
        }

        private void UpdateLights()
        {
            float speed = _hasWon ? _blinks.z : _isTurning ? _blinks.y : _blinks.x;
            bool isFirst = Mathf.Repeat(Time.time * speed, 2f) < 1f;
            for (int i = 0; i < _bulbs.Length; i++)
            {
                _properties.SetColor(ColorId, i == 0 == isFirst ? _bright : _dark);
                _bulbs[i].SetPropertyBlock(_properties);
            }

            _light.intensity = _hasWon && isFirst ? _winLightIntensity : _lightIntensity;
        }

        private void ShowBet() => WriteBet(_slot.Bet);

        private void WriteBet(double bet)
        {
            _messageLeft = 0f;
            _shownBet = bet;
            _display.text = _texts.Get("slot.bet") + " " + NumberFormatter.Short(bet);
        }

        private float StepOf(int reel) => 360f / _toys[reel].Length;

        private void BuildReels()
        {
            SlotConfig config = _slot.Config;
            _states = new Reel[_reels.Length];
            _toys = new Transform[_reels.Length][];
            for (int i = 0; i < _reels.Length; i++)
            {
                int count = config.Reels[i].Toys.Count;
                _toys[i] = new Transform[count];
                for (int j = 0; j < count; j++)
                {
                    ToyType toy = config.Reels[i].Toys[j];
                    Quaternion place = Quaternion.Euler(j * 360f / count, 0f, 0f);
                    _toys[i][j] = AddToy(_reels[i], toy, place * Vector3.forward * _reelRadius, place * config.FindPrize(toy).Turn, _toySize);
                }
            }
        }

        private void ShowPrizes()
        {
            string times = _texts.Get("slot.times");
            for (int i = 0; i < _prizePlaces.Length; i++)
            {
                SlotPrize prize = _slot.Config.Prizes[i];
                AddToy(_prizePlaces[i], prize.Toy, Vector3.zero, prize.Turn, _prizeToySize);
                _prizeLabels[i].text = prize.StartsSnowstorm ? _texts.Get("slot.storm") : string.Format(times, prize.Payout);
            }
        }

        private void NameBets()
        {
            _buttonPlaces = new Vector3[_betButtons.Length];
            string share = _texts.Get("slot.share");
            for (int i = 0; i < _betButtons.Length; i++)
            {
                _buttonPlaces[i] = _betButtons[i].transform.localPosition;
                float part = _slot.Config.BetShares[i];
                _betLabels[i].text = part >= 1f ? _texts.Get("slot.all") : string.Format(share, part * 100f);
            }
        }

        private void ShowChoice(int choice)
        {
            for (int i = 0; i < _betButtons.Length; i++)
            {
                bool isChosen = i == choice;
                _properties.SetColor(ColorId, isChosen ? _chosenColor : _betColor);
                _properties.SetColor(EmissionId, isChosen ? _chosenColor * _chosenGlow : Color.black);
                _betButtons[i].SetPropertyBlock(_properties);
                _betButtons[i].transform.localPosition = _buttonPlaces[i] + (isChosen ? Vector3.down * _buttonDepth : Vector3.zero);
            }
        }

        private static Transform AddToy(Transform parent, ToyType toy, Vector3 position, Quaternion rotation, float size)
        {
            var part = new GameObject(toy.Id);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localRotation = rotation;
            part.transform.localScale = Vector3.one * size;
            part.AddComponent<MeshFilter>().sharedMesh = toy.Mesh;
            part.AddComponent<MeshRenderer>().sharedMaterials = toy.Materials;
            return part.transform;
        }
    }
}
