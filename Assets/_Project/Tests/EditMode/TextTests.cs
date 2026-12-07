using System.Text.RegularExpressions;
using Noel.Core;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Noel.Tests.EditMode
{
    public sealed class TextTests
    {
        /// <summary>Turkish needs letters that are not in the basic font atlas.</summary>
        [Test]
        public void TheGameFontHasEveryLetterOfEveryText()
        {
            var table = AssetDatabase.LoadMainAssetAtPath("Assets/_Project/Data/Text/TextTable.asset");
            SerializedProperty entries = new SerializedObject(table).FindProperty("_entries");
            Assert.Greater(entries.arraySize, 0);
            for (int i = 0; i < entries.arraySize; i++)
            {
                foreach (string field in new[] { "Text", "English" })
                {
                    string text = entries.GetArrayElementAtIndex(i).FindPropertyRelative(field).stringValue.Replace("\n", "");
                    bool complete = TMP_Settings.defaultFontAsset.HasCharacters(text, out uint[] missing, true, true);
                    Assert.IsTrue(complete, $"\"{text}\" misses {missing?.Length} letters");
                }
            }
        }

        [Test]
        public void EveryText_HasAnEnglishOne_WithTheSameBlanks()
        {
            var table = AssetDatabase.LoadMainAssetAtPath("Assets/_Project/Data/Text/TextTable.asset");
            SerializedProperty entries = new SerializedObject(table).FindProperty("_entries");
            var blank = new Regex(@"\{\d");
            for (int i = 0; i < entries.arraySize; i++)
            {
                SerializedProperty entry = entries.GetArrayElementAtIndex(i);
                string key = entry.FindPropertyRelative("Key").stringValue;
                string turkish = entry.FindPropertyRelative("Text").stringValue;
                string english = entry.FindPropertyRelative("English").stringValue;
                Assert.IsFalse(string.IsNullOrEmpty(english), key + " has no English text");
                Assert.AreEqual(blank.Matches(turkish).Count, blank.Matches(english).Count, key);
            }
        }

        [Test]
        public void English_IsShown_WhenChosen()
        {
            var table = AssetDatabase.LoadAssetAtPath<TextTable>("Assets/_Project/Data/Text/TextTable.asset");
            try
            {
                Localization.Current = Language.English;
                Assert.AreEqual("Joy", table.Get("hud.joy"));
                Assert.AreEqual("12.3K", NumberFormatter.Short(12345d));
                Assert.AreEqual("1,234", NumberFormatter.Short(1234d));
            }
            finally
            {
                Localization.Current = Language.Turkish;
            }

            Assert.AreEqual("Neşe", table.Get("hud.joy"));
        }
    }
}
