using System;
using System.Collections.Generic;
using System.IO;
using Noel.Core;
using UnityEditor;
using UnityEngine;

namespace Noel.Editor
{
    /// <summary>
    /// The English texts are written in Data/Text/English.json, key by key, and copied into the text table from there.
    /// Noel > Setup > Import English Texts; run it again after a setup adds new keys.
    /// </summary>
    internal static class EnglishTextImport
    {
        private const string SourcePath = "Assets/_Project/Data/Text/English.json";

        [Serializable]
        private sealed class Row
        {
            public string Key;
            public string Text;
        }

        [Serializable]
        private sealed class Source
        {
            public Row[] Entries;
        }

        [MenuItem("Noel/Setup/Import English Texts")]
        public static void ImportFromMenu()
        {
            List<string> missing = Import();
            if (missing.Count > 0)
                Debug.LogWarning("No English text yet for: " + string.Join(", ", missing));
        }

        /// <summary>Writes every English text into the table; returns the keys still without one.</summary>
        public static List<string> Import()
        {
            var source = JsonUtility.FromJson<Source>(File.ReadAllText(SourcePath));
            var english = new Dictionary<string, string>(source.Entries.Length);
            foreach (Row row in source.Entries)
                english[row.Key] = row.Text;

            var table = AssetDatabase.LoadAssetAtPath<TextTable>(UiSetupUtility.TextsPath);
            var serialized = new SerializedObject(table);
            SerializedProperty entries = serialized.FindProperty("_entries");
            var missing = new List<string>();
            for (int i = 0; i < entries.arraySize; i++)
            {
                SerializedProperty entry = entries.GetArrayElementAtIndex(i);
                string key = entry.FindPropertyRelative("Key").stringValue;
                if (english.TryGetValue(key, out string text))
                    entry.FindPropertyRelative("English").stringValue = text;
                else
                    missing.Add(key);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return missing;
        }
    }
}
