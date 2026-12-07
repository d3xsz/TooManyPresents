using System;
using Noel.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>
    /// Sliders for the loudness and the look sensitivity, a full screen switch and the language; every change counts at
    /// once. A new language reloads the scene, so every text is written again (the game is saved on the way).
    /// </summary>
    public sealed class SettingsPanel : MonoBehaviour
    {
        [SerializeField] private SettingsApplier _applier;
        [SerializeField] private GameObject _panel;
        [SerializeField] private Slider _master;
        [SerializeField] private Slider _music;
        [SerializeField] private Slider _sfx;
        [SerializeField] private Slider _look;
        [SerializeField] private Toggle _fullScreen;
        [SerializeField] private Button _back;
        [SerializeField] private Button _language;
        [SerializeField] private TMP_Text _languageName;
        [SerializeField] private TextTable _texts;

        private Action _closed;
        private bool _isFilling;

        public bool IsOpen => _panel.activeSelf;

        private void Awake()
        {
            _panel.SetActive(false);
            _master.onValueChanged.AddListener(_ => Change());
            _music.onValueChanged.AddListener(_ => Change());
            _sfx.onValueChanged.AddListener(_ => Change());
            _look.onValueChanged.AddListener(_ => Change());
            _fullScreen.onValueChanged.AddListener(_ => Change());
            _back.onClick.AddListener(Close);
            _language.onClick.AddListener(SwitchLanguage);
        }

        /// <summary>Shows the panel; the callback runs when the player goes back.</summary>
        public void Show(Action closed)
        {
            _closed = closed;
            GameSettings settings = _applier.Current;
            _isFilling = true;
            _master.value = settings.Master;
            _music.value = settings.Music;
            _sfx.value = settings.Sfx;
            _look.value = settings.LookSensitivity;
            _fullScreen.isOn = settings.FullScreen;
            _languageName.text = _texts.Get(settings.Language == Language.English ? "settings.english" : "settings.turkish");
            _isFilling = false;
            _panel.SetActive(true);
            _back.Select();
        }

        public void Close()
        {
            if (!IsOpen)
                return;

            _panel.SetActive(false);
            _applier.Current.Save();
            Action closed = _closed;
            _closed = null;
            closed?.Invoke();
        }

        private void Change()
        {
            if (_isFilling)
                return;

            GameSettings settings = _applier.Current;
            settings.Master = _master.value;
            settings.Music = _music.value;
            settings.Sfx = _sfx.value;
            settings.LookSensitivity = _look.value;
            settings.FullScreen = _fullScreen.isOn;
            _applier.Apply(settings);
        }

        private void SwitchLanguage()
        {
            GameSettings settings = _applier.Current;
            settings.Language = settings.Language == Language.English ? Language.Turkish : Language.English;
            settings.Save();
            Localization.Current = settings.Language;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
