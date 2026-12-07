using System;
using System.IO;
using UnityEngine;

namespace Noel.Core
{
    /// <summary>Reads and writes one JSON save file.</summary>
    public sealed class SaveService
    {
        private readonly string _path;

        public SaveService(string path)
        {
            _path = path;
        }

        /// <summary>Set by the automated tests, so they never touch the player's own save.</summary>
        public static string PathOverride { get; set; }

        public static string DefaultPath =>
            PathOverride ?? Path.Combine(Application.persistentDataPath, "save.json");

        /// <summary>Returns null when there is no usable save. A broken file is kept next to it as a backup.</summary>
        public SaveData Load()
        {
            try
            {
                if (!File.Exists(_path))
                    return null;

                var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(_path));
                // Version 1 had no toys, version 2 only one floor; neither fits into this game.
                if (data != null && data.version == SaveData.CurrentVersion)
                    return data;

                Debug.LogWarning($"Save file has an unknown version and was set aside: {_path}");
            }
            catch (Exception exception) when (exception is IOException or ArgumentException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Save file could not be read and was set aside: {exception.Message}");
            }

            SetAside();
            return null;
        }

        /// <summary>Writes to a second file first, so a crash while saving cannot destroy the old save.</summary>
        public void Save(SaveData data)
        {
            string temporary = _path + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path));
                File.WriteAllText(temporary, JsonUtility.ToJson(data, true));
                if (File.Exists(_path))
                    File.Replace(temporary, _path, null);
                else
                    File.Move(temporary, _path);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Saving failed: {exception.Message}");
            }
        }

        /// <summary>Keeps the old save as save.json.finished and removes it, so the next start is a new game.</summary>
        public void StartOver()
        {
            try
            {
                if (!File.Exists(_path))
                    return;

                File.Copy(_path, _path + ".finished", true);
                File.Delete(_path);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"The save could not be removed for a new game: {exception.Message}");
            }
        }

        private void SetAside()
        {
            try
            {
                File.Copy(_path, _path + ".broken", true);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"The broken save could not be backed up: {exception.Message}");
            }
        }

        // Statics survive between Play sessions when domain reload is off.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPath() => PathOverride = null;
    }
}
