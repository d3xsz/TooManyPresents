using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>Asks once more before something that cannot be undone, such as throwing a saved game away.</summary>
    public sealed class ConfirmPanel : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _question;
        [SerializeField] private Button _yes;
        [SerializeField] private Button _no;

        private Action _onYes;
        private Action _onNo;

        public bool IsOpen => _panel.activeSelf;

        private void Awake()
        {
            _panel.SetActive(false);
            _yes.onClick.AddListener(() => Answer(true));
            _no.onClick.AddListener(() => Answer(false));
        }

        public void Ask(string question, Action onYes, Action onNo)
        {
            _question.text = question;
            _onYes = onYes;
            _onNo = onNo;
            _panel.SetActive(true);
            _no.Select();
        }

        public void Answer(bool isYes)
        {
            if (!IsOpen)
                return;

            _panel.SetActive(false);
            Action answer = isYes ? _onYes : _onNo;
            _onYes = _onNo = null;
            answer?.Invoke();
        }
    }
}
