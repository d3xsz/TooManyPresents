using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>The wishes of the elves in three short lines, so that nobody has to walk to the board to read them.</summary>
    public sealed class RequestHud : MonoBehaviour
    {
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private RequestBoard _board;
        [SerializeField] private TextTable _texts;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text[] _lines;
        [SerializeField] private TMP_Text[] _progress;
        [SerializeField] private UiPunch[] _punches;
        [SerializeField] private Color _openColor = Color.white;
        [SerializeField] private Color _doneColor = new Color(1f, 0.8f, 0.25f);

        private void Awake() => _title.text = _texts.Get("request.title");

        private void OnEnable()
        {
            GameEvents.RequestChanged += OnRequestChanged;
            GameEvents.RequestDone += OnRequestDone;
        }

        private void OnDisable()
        {
            GameEvents.RequestChanged -= OnRequestChanged;
            GameEvents.RequestDone -= OnRequestDone;
        }

        private void OnRequestChanged(int place)
        {
            ref readonly Request request = ref _board[place];
            _lines[place].enabled = request.Exists;
            _progress[place].enabled = request.Exists;
            if (!request.Exists)
                return;

            Color color = request.IsDone ? _doneColor : _openColor;
            _lines[place].color = color;
            _progress[place].color = color;
            _lines[place].text = request.IsDone ? _texts.Get("request.ready") : RequestText.Describe(_texts, request);
            _progress[place].text = request.IsDone ? RequestText.Reward(_texts, request) : RequestText.Progress(_texts, request);
        }

        private void OnRequestDone(int place) => _punches[place].Play();
    }
}
