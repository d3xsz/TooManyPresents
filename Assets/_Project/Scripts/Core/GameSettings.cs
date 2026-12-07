using UnityEngine;

namespace Noel.Core
{
    /// <summary>The player's own settings: kept in PlayerPrefs, apart from the save, so a new game keeps them.</summary>
    public sealed class GameSettings
    {
        private const string Prefix = "settings.";

        public float Master = 1f;
        public float Music = 0.8f;
        public float Sfx = 1f;
        public float LookSensitivity = 1f;
        public bool FullScreen = true;
        public Language Language = Localization.FromSystem();

        public static GameSettings Load()
        {
            var settings = new GameSettings();
            settings.Master = PlayerPrefs.GetFloat(Prefix + "master", settings.Master);
            settings.Music = PlayerPrefs.GetFloat(Prefix + "music", settings.Music);
            settings.Sfx = PlayerPrefs.GetFloat(Prefix + "sfx", settings.Sfx);
            settings.LookSensitivity = PlayerPrefs.GetFloat(Prefix + "look", settings.LookSensitivity);
            settings.FullScreen = PlayerPrefs.GetInt(Prefix + "fullscreen", settings.FullScreen ? 1 : 0) == 1;
            settings.Language = (Language)PlayerPrefs.GetInt(Prefix + "language", (int)settings.Language);
            return settings;
        }

        public void Save()
        {
            PlayerPrefs.SetFloat(Prefix + "master", Master);
            PlayerPrefs.SetFloat(Prefix + "music", Music);
            PlayerPrefs.SetFloat(Prefix + "sfx", Sfx);
            PlayerPrefs.SetFloat(Prefix + "look", LookSensitivity);
            PlayerPrefs.SetInt(Prefix + "fullscreen", FullScreen ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "language", (int)Language);
            PlayerPrefs.Save();
        }

        /// <summary>A slider from 0 to 1 heard as loudness; 0 is silence.</summary>
        public static float ToDecibels(float volume) => volume <= 0.0001f ? -80f : Mathf.Log10(volume) * 20f;
    }
}
