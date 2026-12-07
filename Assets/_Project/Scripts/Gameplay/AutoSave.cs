using System;
using Noel.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Noel.Gameplay
{
    /// <summary>Saves at a fixed interval and whenever the scene or the game is left.</summary>
    public sealed class AutoSave : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float _intervalSeconds = 30f;

        private SaveService _service;
        private Action<SaveData> _capture;
        private float _secondsLeft;

        /// <summary>Called by GameBootstrap once every system has loaded its state.</summary>
        public void Initialize(SaveService service, Action<SaveData> capture)
        {
            _service = service;
            _capture = capture;
            _secondsLeft = _intervalSeconds;
        }

        public void SaveNow()
        {
            _secondsLeft = _intervalSeconds;

            var data = new SaveData();
            _capture(data);
            _service.Save(data);
        }

        /// <summary>Puts the save aside and loads the scene again: a new game from the first floor.</summary>
        public void StartOver()
        {
            _service.StartOver();

            // Nothing may write the finished game back while the scene closes.
            _service = null;
            SceneManager.LoadScene(gameObject.scene.name);
        }

        private void Update()
        {
            // Saving must go on in a menu that stops the game clock.
            if (_service == null)
                return;

            _secondsLeft -= Time.unscaledDeltaTime;
            if (_secondsLeft <= 0f)
                SaveNow();
        }

        // Also runs when the game quits.
        private void OnDisable()
        {
            // Never overwrite a save with a game that failed to start.
            if (_service != null)
                SaveNow();
        }
    }
}
