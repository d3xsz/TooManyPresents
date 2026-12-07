using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>The papers on the board. One whose wish has come true turns golden and waves until it is taken.</summary>
    public sealed class RequestBoardView : MonoBehaviour
    {
        private static readonly int ColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private RequestBoard _board;
        [SerializeField] private TextTable _texts;
        [SerializeField] private TMP_Text _title;
        [SerializeField, Tooltip("They hang from their origin.")]
        private Transform[] _notes;
        [SerializeField] private Renderer[] _papers;
        [SerializeField] private TMP_Text[] _wishes;
        [SerializeField] private TMP_Text[] _progress;
        [SerializeField] private TMP_Text[] _rewards;

        [SerializeField] private Color _paperColor = new Color(0.98f, 0.93f, 0.8f);
        [SerializeField] private Color _doneColor = new Color(1f, 0.78f, 0.25f);
        [SerializeField, Min(0.01f)] private float _growSeconds = 0.4f;
        [SerializeField] private float _waveAngle = 5f;

        [Header("Effects")]
        [SerializeField] private ParticleSystem _confetti;
        [SerializeField] private int _confettiCount = 60;
        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioClip _newClip;
        [SerializeField] private AudioClip _payClip;

        private MaterialPropertyBlock _properties;
        private float[] _sizes;

        private void Awake()
        {
            _properties = new MaterialPropertyBlock();
            _sizes = new float[_notes.Length];
            _title.text = _texts.Get("request.title");
        }

        private void OnEnable()
        {
            GameEvents.RequestChanged += OnRequestChanged;
            GameEvents.RequestClaimed += OnRequestClaimed;
        }

        private void OnDisable()
        {
            GameEvents.RequestChanged -= OnRequestChanged;
            GameEvents.RequestClaimed -= OnRequestClaimed;
        }

        private void OnRequestChanged(int place)
        {
            ref readonly Request request = ref _board[place];
            if (!request.Exists)
                return;

            if (_sizes[place] <= 0f)
                _audio.PlayOneShot(_newClip);
            _wishes[place].text = RequestText.Describe(_texts, request);
            _progress[place].text = request.IsDone ? _texts.Get("request.take") : RequestText.Progress(_texts, request);
            _rewards[place].text = RequestText.Reward(_texts, request);
            _properties.SetColor(ColorId, request.IsDone ? _doneColor : _paperColor);
            _papers[place].SetPropertyBlock(_properties);
        }

        private void OnRequestClaimed(int place)
        {
            _confetti.transform.position = _papers[place].bounds.center;
            _confetti.Emit(_confettiCount);
            _audio.PlayOneShot(_payClip);
        }

        private void Update()
        {
            for (int i = 0; i < _notes.Length; i++)
            {
                _sizes[i] = Mathf.MoveTowards(_sizes[i], _board[i].Exists ? 1f : 0f, Time.deltaTime / _growSeconds);
                _notes[i].localScale = Vector3.one * Mathf.Max(0.001f, Ease.OutBack(_sizes[i]));
                float wave = _board[i].IsDone ? Mathf.Sin(Time.time * 6f + i) * _waveAngle : 0f;
                _notes[i].localRotation = Quaternion.Euler(0f, 0f, wave);
            }
        }
    }
}
