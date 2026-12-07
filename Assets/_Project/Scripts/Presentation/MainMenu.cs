using System.IO;
using Noel.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>
    /// The first screen: the cover with Continue (when there is a save), New game, Settings and Quit. A new game
    /// over a saved one asks first; the old save is kept aside as save.json.finished.
    /// </summary>
    public sealed class MainMenu : MonoBehaviour
    {
        [SerializeField] private TextTable _texts;
        [SerializeField] private string _gameScene = "Factory";
        [SerializeField] private GameObject _buttons;
        [SerializeField] private Button _continue;
        [SerializeField] private Button _newGame;
        [SerializeField] private Button _settings;
        [SerializeField] private Button _quit;
        [SerializeField] private SettingsPanel _settingsPanel;
        [SerializeField] private ConfirmPanel _confirm;
        [SerializeField] private CanvasGroup _fade;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.8f;

        private float _time;
        private bool _isLeaving;

        private static bool HasSave => File.Exists(SaveService.DefaultPath);

        private void Awake()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            _continue.onClick.AddListener(Play);
            _newGame.onClick.AddListener(NewGame);
            _settings.onClick.AddListener(() =>
            {
                _buttons.SetActive(false);
                _settingsPanel.Show(ShowButtons);
            });
            _quit.onClick.AddListener(GameExit.Quit);
        }

        private void Start() => ShowButtons();

        private void Update()
        {
            // The cover comes up out of the dark; leaving fades it down again.
            _time += Time.unscaledDeltaTime;
            float share = Mathf.Clamp01(_time / _fadeSeconds);
            _fade.alpha = _isLeaving ? share : 1f - share;
            if (_isLeaving && share >= 1f)
                SceneManager.LoadScene(_gameScene);
        }

        private void NewGame()
        {
            if (!HasSave)
            {
                Play();
                return;
            }

            _buttons.SetActive(false);
            _confirm.Ask(_texts.Get("menu.new_ask"), () =>
            {
                new SaveService(SaveService.DefaultPath).StartOver();
                Play();
            }, ShowButtons);
        }

        private void Play()
        {
            if (_isLeaving)
                return;

            _isLeaving = true;
            _time = 0f;
            _buttons.SetActive(false);
        }

        private void ShowButtons()
        {
            _buttons.SetActive(true);
            _continue.gameObject.SetActive(HasSave);
            (HasSave ? _continue : _newGame).Select();
        }
    }
}
