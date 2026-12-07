using System.IO;
using UnityEditor;
using UnityEngine;

namespace Noel.Editor
{
    /// <summary>The finished sounds. They are mixed outside of Unity by tools/audio/build_sounds.py.</summary>
    internal static class GameAudio
    {
        private const string Folder = "Assets/_Project/Audio/Sounds/";

        public static AudioClip Load(string name)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Folder + name + ".wav");
            return clip != null ? clip : throw new FileNotFoundException($"{Folder}{name}.wav is missing.");
        }

        /// <summary>Minutes of music are read from the disk while they play.</summary>
        public static AudioClip LoadMusic(string name)
        {
            var importer = (AudioImporter)AssetImporter.GetAtPath(Folder + name + ".wav");
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            if (settings.loadType != AudioClipLoadType.Streaming)
            {
                settings.loadType = AudioClipLoadType.Streaming;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = 0.7f;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
            }

            return Load(name);
        }
    }
}
