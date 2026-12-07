using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>
    /// From the key to the thank-you screen: the player is taken to the door, walks out into the
    /// Christmas morning and may then go back to the gifts that are left.
    /// </summary>
    public sealed class EndingSequence : MonoBehaviour
    {
        [Header("Set on the instance in the scene")]
        [SerializeField] private PlayerController _player;
        [SerializeField] private PlayerInputGate _gate;
        [SerializeField] private GoldenGiftController _golden;
        [SerializeField] private PlayTime _playTime;
        [SerializeField] private FloorSystem _floors;
        [SerializeField] private FactoryDoor _door;
        [SerializeField, Tooltip("Hidden while the ending plays.")]
        private Canvas[] _gameUi;

        [Header("Walk")]
        [SerializeField] private Vector3 _walkStart = new Vector3(0f, 0f, 8f);
        [SerializeField] private Vector3 _walkEnd = new Vector3(0f, 0f, 19f);
        [SerializeField] private Vector3 _returnPoint = new Vector3(0f, 0f, 11f);
        [SerializeField] private float _walkSeconds = 8f;
        [SerializeField] private float _bobHeight = 0.04f;
        [SerializeField] private float _stepsPerSecond = 1.8f;

        [Header("Timing")]
        [SerializeField, Tooltip("Time to look at the key.")]
        private float _keySeconds = 3f;
        [SerializeField] private float _fadeSeconds = 0.8f;
        [SerializeField, Tooltip("Time to look at the morning.")]
        private float _morningSeconds = 2f;

        [Header("Screen")]
        [SerializeField] private TextTable _texts;
        [SerializeField] private Image _cover;
        [SerializeField] private Color _screenColor = new Color(1f, 0.97f, 0.9f, 0.75f);
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _thanks;
        [SerializeField] private TMP_Text _gifts;
        [SerializeField] private TMP_Text _time;
        [SerializeField] private Button _continue;
        [SerializeField] private Button _restart;
        [SerializeField] private TMP_Text _restartLabel;
        [SerializeField] private TMP_Text _continueLabel;

        private void Awake()
        {
            _title.text = _texts.Get("ending.title");
            _thanks.text = _texts.Get("ending.thanks");
            _continueLabel.text = _texts.Get("ending.continue");
            _continue.onClick.AddListener(OnContinue);
            _restartLabel.text = _texts.Get("ending.restart");
            _restart.onClick.AddListener(OnRestart);
            _panel.SetActive(false);
            _cover.color = Color.clear;
            _cover.enabled = false;
        }

        private void OnEnable() => GameEvents.GoldenGiftOpened += OnGoldenGiftOpened;

        private void OnDisable() => GameEvents.GoldenGiftOpened -= OnGoldenGiftOpened;

        private void Start()
        {
            if (_golden.IsFinished)
                _door.StandOpen();
        }

        private void OnGoldenGiftOpened() => StartCoroutine(PlayEnding());

        private IEnumerator PlayEnding()
        {
            _gate.BeginCutscene();
            SetGameUi(false);
            yield return new WaitForSeconds(_keySeconds);

            // The player may stand anywhere around the pile, so the walk starts in front of the door.
            yield return FadeTo(Color.black);
            _player.enabled = false;
            _player.Teleport(_walkStart, 0f);
            _door.Open();
            yield return FadeTo(Color.clear);

            yield return WalkOut();
            yield return new WaitForSeconds(_morningSeconds);

            _golden.Finish();
            ShowScreen();
        }

        private IEnumerator WalkOut()
        {
            Transform body = _player.transform;
            for (float time = 0f; time < _walkSeconds; time += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, time / _walkSeconds);
                float bob = Mathf.Abs(Mathf.Sin(time * _stepsPerSecond * Mathf.PI)) * _bobHeight;
                body.position = Vector3.Lerp(_walkStart, _walkEnd, t) + Vector3.up * bob;
                yield return null;
            }

            body.position = _walkEnd;
        }

        private void ShowScreen()
        {
            _gifts.text = string.Format(_texts.Get("ending.gifts"), _floors.GiftsOpened);
            _time.text = string.Format(_texts.Get("ending.time"), FormatTime(_playTime.Seconds));

            _cover.enabled = true;
            _cover.color = _screenColor;
            _panel.SetActive(true);
            _gate.ShowEndScreen();
            EventSystem.current.SetSelectedGameObject(_continue.gameObject);
        }

        private void OnContinue()
        {
            _panel.SetActive(false);
            EventSystem.current.SetSelectedGameObject(null);
            StartCoroutine(ReturnToGifts());
        }

        private void OnRestart()
        {
            _panel.SetActive(false);
            EventSystem.current.SetSelectedGameObject(null);
            GameEvents.RaiseRestartRequested();
        }

        private IEnumerator ReturnToGifts()
        {
            yield return FadeTo(Color.black);
            _player.Teleport(_returnPoint, 180f);
            _player.enabled = true;
            SetGameUi(true);
            _gate.Resume();
            yield return FadeTo(Color.clear);
        }

        private IEnumerator FadeTo(Color target)
        {
            Color start = _cover.color;
            _cover.enabled = true;
            for (float time = 0f; time < _fadeSeconds; time += Time.deltaTime)
            {
                _cover.color = Color.Lerp(start, target, time / _fadeSeconds);
                yield return null;
            }

            _cover.color = target;
            _cover.enabled = target.a > 0f;
        }

        private void SetGameUi(bool visible)
        {
            for (int i = 0; i < _gameUi.Length; i++)
                _gameUi[i].enabled = visible;
        }

        public static string FormatTime(double seconds)
        {
            int total = (int)seconds;
            int hours = total / 3600;
            return hours > 0
                ? $"{hours}:{total / 60 % 60:00}:{total % 60:00}"
                : $"{total / 60}:{total % 60:00}";
        }
    }
}
