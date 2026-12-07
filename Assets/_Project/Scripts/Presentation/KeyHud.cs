using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>How many keys the player has. Hidden until the first one is found.</summary>
    public sealed class KeyHud : MonoBehaviour
    {
        [SerializeField] private TextTable _texts;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private TMP_Text _value;
        [SerializeField] private UiPunch _punch;

        private void Awake()
        {
            _label.text = _texts.Get("hud.keys");
            _panel.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.KeysChanged += OnKeysChanged;
            GameEvents.LockRefused += OnLockRefused;
        }

        private void OnDisable()
        {
            GameEvents.KeysChanged -= OnKeysChanged;
            GameEvents.LockRefused -= OnLockRefused;
        }

        private void OnKeysChanged(int count)
        {
            bool isNew = !_panel.activeSelf;
            if (isNew && count == 0)
                return;

            _panel.SetActive(true);
            _value.SetText("{0}", count);
            if (!isNew)
                _punch.Play();
        }

        private void OnLockRefused() => _punch.Play();
    }
}
