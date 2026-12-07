using Noel.Core;
using Noel.Gameplay;
using UnityEngine;
using UnityEngine.Audio;

namespace Noel.Presentation
{
    /// <summary>Puts the player's settings into effect in a scene: loudness, look sensitivity and full screen.</summary>
    public sealed class SettingsApplier : MonoBehaviour
    {
        [SerializeField] private AudioMixer _mixer;
        [SerializeField, Tooltip("Set on the instance in the scene; none in the menu.")]
        private PlayerController _player;
        [SerializeField] private string _masterVolume = "MasterVolume";
        [SerializeField] private string _musicVolume = "MusicVolume";
        [SerializeField] private string _sfxVolume = "SfxVolume";
        [SerializeField, Tooltip("The music sits this many decibels under the effects at full volume.")]
        private float _musicDecibels = -9f;

        public GameSettings Current { get; private set; }

        private void Awake() => Current = GameSettings.Load();

        // The mixer ignores values set before the first frame.
        private void Start() => Apply(Current);

        public void Apply(GameSettings settings)
        {
            Current = settings;
            _mixer.SetFloat(_masterVolume, GameSettings.ToDecibels(settings.Master));
            _mixer.SetFloat(_musicVolume, _musicDecibels + GameSettings.ToDecibels(settings.Music));
            _mixer.SetFloat(_sfxVolume, GameSettings.ToDecibels(settings.Sfx));
            if (_player != null)
                _player.LookScale = settings.LookSensitivity;
            if (!Application.isEditor && Screen.fullScreen != settings.FullScreen)
                Screen.fullScreen = settings.FullScreen;
        }
    }
}
