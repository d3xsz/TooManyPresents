using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>
    /// The menu behind Esc: go on, settings, a new game or back to the main menu. The game stands still
    /// meanwhile; the save is written when the scene is left.
    /// </summary>
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private PlayerInputGate _gate;
        [SerializeField] private TextTable _texts;
        [SerializeField] private string _menuScene = "MainMenu";
        [SerializeField] private GameObject _panel;
        [SerializeField] private GameObject _buttons;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private Button _resume;
        [SerializeField] private Button _settings;
        [SerializeField] private Button _restart;
        [SerializeField] private Button _mainMenu;
        [SerializeField] private Button _quit;
        [SerializeField] private SettingsPanel _settingsPanel;
        [SerializeField] private ConfirmPanel _confirm;
        [SerializeField] private UiPunch _punch;

        private void Awake()
        {
            _panel.SetActive(false);
            _resume.onClick.AddListener(() => _gate.Resume());
            _settings.onClick.AddListener(() =>
            {
                _buttons.SetActive(false);
                _settingsPanel.Show(ShowButtons);
            });
            _restart.onClick.AddListener(() => Ask("menu.restart_ask", () => GameEvents.RaiseRestartRequested()));
            _mainMenu.onClick.AddListener(() => SceneManager.LoadScene(_menuScene));
            _quit.onClick.AddListener(GameExit.Quit);
        }

        private void OnEnable() => GameEvents.PauseToggled += OnPauseToggled;

        private void OnDisable() => GameEvents.PauseToggled -= OnPauseToggled;

        private void OnPauseToggled(bool isPaused)
        {
            if (!isPaused)
            {
                _settingsPanel.Close();
                _confirm.Answer(false);
            }

            _panel.SetActive(isPaused);
            if (!isPaused)
                return;

            _title.text = _texts.Get("menu.paused");
            _punch.Play();
            ShowButtons();
        }

        private void Ask(string key, System.Action onYes)
        {
            _buttons.SetActive(false);
            _confirm.Ask(_texts.Get(key), onYes, ShowButtons);
        }

        private void ShowButtons()
        {
            _buttons.SetActive(true);
            _resume.Select();
        }
    }
}
