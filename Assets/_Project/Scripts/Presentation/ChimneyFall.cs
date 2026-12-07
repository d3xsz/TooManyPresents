using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>
    /// The way from one floor to the next: a hop into the open hatch, the fall through the chimney and
    /// the landing in the new hall.
    /// </summary>
    public sealed class ChimneyFall : MonoBehaviour
    {
        [Header("Set on the instance in the scene")]
        [SerializeField] private PlayerController _player;
        [SerializeField] private PlayerInputGate _gate;
        [SerializeField] private FloorSystem _floors;
        [SerializeField, Tooltip("Hidden while the player falls.")]
        private Canvas[] _gameUi;

        [Header("Jump")]
        [SerializeField] private Transform _hatch;
        [SerializeField, Tooltip("Metres from the middle of the hatch where the jump starts.")]
        private float _edgeDistance = 1.7f;
        [SerializeField] private float _stepSeconds = 0.8f;
        [SerializeField] private float _hopSeconds = 0.75f;
        [SerializeField] private float _hopHeight = 0.7f;
        [SerializeField, Tooltip("How far down the feet are when the dark swallows everything.")]
        private float _hopDepth = 1.5f;

        [Header("Fall")]
        [SerializeField, Tooltip("The top of the chimney; it leads straight down.")]
        private Transform _shaft;
        [SerializeField] private GameObject _shaftModel;
        [SerializeField] private float _fallDepth = 55f;
        [SerializeField] private float _fallSeconds = 4.2f;
        [SerializeField] private float _swing = 0.35f;
        [SerializeField] private float _lookDown = 62f;
        [SerializeField] private AudioSource _wind;

        [Header("Landing")]
        [SerializeField, Tooltip("Where the chimney ends in the ceiling.")]
        private Transform _mouth;
        [SerializeField] private float _gravity = 14f;
        [SerializeField] private ParticleSystem _soot;
        [SerializeField] private AudioSource _thump;
        [SerializeField] private float _bendDepth = 0.55f;
        [SerializeField] private float _bendSeconds = 0.6f;

        [Header("Screen")]
        [SerializeField] private TextTable _texts;
        [SerializeField] private Image _cover;
        [SerializeField] private float _fadeSeconds = 0.25f;
        [SerializeField] private Color _glowColor = new Color(1f, 0.75f, 0.4f);
        [SerializeField] private CanvasGroup _title;
        [SerializeField] private TMP_Text _number;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private float _titleSeconds = 3.5f;
        [SerializeField] private float _titleFade = 0.8f;

        private Transform _head;

        private void Awake()
        {
            _shaftModel.SetActive(false);
            _title.alpha = 0f;
            _cover.color = Color.clear;
            _cover.enabled = false;
        }

        private void OnEnable() => GameEvents.HatchOpened += OnHatchOpened;

        private void OnDisable() => GameEvents.HatchOpened -= OnHatchOpened;

        private void Start()
        {
            _head = _player.GetComponentInChildren<Camera>().transform;
            if (_floors.IsArriving)
                StartCoroutine(Land());
        }

        private void OnHatchOpened() => StartCoroutine(Jump());

        private IEnumerator Jump()
        {
            TakeOver();

            // The lid opens away from the player. It is square, so nobody sees it turn.
            Vector3 side = _player.transform.position - _hatch.position;
            _hatch.rotation = Quaternion.LookRotation(Mathf.Abs(side.x) > Mathf.Abs(side.z)
                ? new Vector3(Mathf.Sign(side.x), 0f, 0f)
                : new Vector3(0f, 0f, Mathf.Sign(side.z)));
            yield return StepToEdge();
            yield return Hop();

            _floors.Leave();
            yield return Fall();
            _floors.LoadNext();
        }

        private void TakeOver()
        {
            _gate.BeginCutscene();
            _player.enabled = false;
            for (int i = 0; i < _gameUi.Length; i++)
                _gameUi[i].enabled = false;
        }

        private IEnumerator StepToEdge()
        {
            Transform body = _player.transform;
            Vector3 start = body.position;
            Vector3 edge = _hatch.position + _hatch.forward * _edgeDistance;
            Quaternion bodyStart = body.rotation;
            Quaternion headStart = _head.localRotation;
            Quaternion bodyEnd = Quaternion.LookRotation(-_hatch.forward);
            for (float time = 0f; time < _stepSeconds; time += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, time / _stepSeconds);
                body.SetPositionAndRotation(Vector3.Lerp(start, edge, t), Quaternion.Slerp(bodyStart, bodyEnd, t));
                _head.localRotation = Quaternion.Slerp(headStart, Quaternion.Euler(45f, 0f, 0f), t);
                yield return null;
            }

            body.SetPositionAndRotation(edge, bodyEnd);
        }

        private IEnumerator Hop()
        {
            Transform body = _player.transform;
            Vector3 start = body.position;
            Vector3 end = _hatch.position + Vector3.down * _hopDepth;
            _cover.enabled = true;
            for (float time = 0f; time < _hopSeconds; time += Time.deltaTime)
            {
                float t = time / _hopSeconds;
                Vector3 position = Vector3.Lerp(start, end, t);
                position.y = start.y + 4f * _hopHeight * t * (1f - t) - _hopDepth * t * t;
                body.position = position;
                _head.localRotation = Quaternion.Euler(Mathf.Lerp(45f, _lookDown, t), 0f, 0f);
                _cover.color = new Color(0f, 0f, 0f, Mathf.Clamp01((t - 0.7f) / 0.3f));
                yield return null;
            }

            _cover.color = Color.black;
        }

        private IEnumerator Fall()
        {
            _shaftModel.SetActive(true);
            _wind.Play();
            ShowTitle(_floors.Index + 1, _floors.Next);

            Transform body = _player.transform;
            float heading = body.eulerAngles.y;
            for (float time = 0f; time < _fallSeconds; time += Time.deltaTime)
            {
                float t = time / _fallSeconds;
                float sway = time * 2.1f;
                var offset = new Vector3(Mathf.Sin(sway) * _swing, -_fallDepth * t * t, Mathf.Cos(sway * 0.8f) * _swing);
                body.SetPositionAndRotation(_shaft.position + offset, Quaternion.Euler(0f, heading + time * 35f, 0f));
                _head.localRotation = Quaternion.Euler(_lookDown + Mathf.Sin(sway) * 6f, 0f, Mathf.Sin(sway * 0.7f) * 9f);

                _wind.volume = Mathf.Lerp(0.15f, 0.8f, t);
                _wind.pitch = Mathf.Lerp(0.7f, 1.35f, t);
                _title.alpha = Mathf.Clamp01((time - 0.5f) / _titleFade);

                // Out of the dark at first, into the light of the next floor at the end.
                Color color = Color.black;
                color.a = 1f - Mathf.Clamp01(time / _fadeSeconds);
                if (t > 0.88f)
                    color = new Color(_glowColor.r, _glowColor.g, _glowColor.b, (t - 0.88f) / 0.12f);
                _cover.color = color;
                yield return null;
            }

            _cover.color = _glowColor;
        }

        private IEnumerator Land()
        {
            TakeOver();
            ShowTitle(_floors.Index, _floors.Current);
            _title.alpha = 1f;
            _cover.enabled = true;

            var ground = new Vector3(_mouth.position.x, 0f, _mouth.position.z);
            Transform body = _player.transform;
            Vector3 headRest = _head.localPosition;
            float height = _mouth.position.y - headRest.y;
            float speed = 4f;
            body.SetPositionAndRotation(ground + Vector3.up * height, Quaternion.identity);
            for (float time = 0f; height > 0f; time += Time.deltaTime)
            {
                speed += _gravity * Time.deltaTime;
                height = Mathf.Max(0f, height - speed * Time.deltaTime);
                body.position = ground + Vector3.up * height;
                _head.localRotation = Quaternion.Euler(Mathf.Lerp(0f, 25f, height / _mouth.position.y), 0f, 0f);
                _cover.color = new Color(_glowColor.r, _glowColor.g, _glowColor.b, 1f - Mathf.Clamp01(time / _fadeSeconds));
                yield return null;
            }

            _cover.enabled = false;
            _soot.transform.position = ground;
            _soot.Play();
            _thump.Play();
            for (float time = 0f; time < _bendSeconds; time += Time.deltaTime)
            {
                float bend = Mathf.Sin(Mathf.Sqrt(time / _bendSeconds) * Mathf.PI) * _bendDepth;
                _head.localPosition = headRest + Vector3.down * bend;
                yield return null;
            }

            _head.localPosition = headRest;
            _player.Teleport(ground, 0f);
            _player.enabled = true;
            for (int i = 0; i < _gameUi.Length; i++)
                _gameUi[i].enabled = true;
            _floors.FinishArrival();
            _gate.Resume();

            yield return new WaitForSeconds(_titleSeconds);
            for (float time = 0f; time < _titleFade; time += Time.deltaTime)
            {
                _title.alpha = 1f - time / _titleFade;
                yield return null;
            }

            _title.alpha = 0f;
        }

        private void ShowTitle(int index, FloorConfig floor)
        {
            _number.text = string.Format(_texts.Get("floor.number"), index + 1, _floors.Config.Floors.Count);
            _name.text = _texts.Get(floor.NameKey);
        }
    }
}
