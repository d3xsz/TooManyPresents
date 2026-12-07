using System;
using System.Collections.Generic;
using UnityEngine;

namespace Noel.Core
{
    /// <summary>All text the player reads, by key.</summary>
    [CreateAssetMenu(menuName = "Noel/Text Table", fileName = "TextTable")]
    public sealed class TextTable : ScriptableObject
    {
        [Serializable]
        private struct Entry
        {
            public string Key;
            [TextArea(1, 4)] public string Text;
            [TextArea(1, 4)] public string English;
        }

        [SerializeField] private Entry[] _entries = Array.Empty<Entry>();

        private Dictionary<string, string> _turkish;
        private Dictionary<string, string> _english;

        /// <summary>
        /// The text in the current language. A text not translated yet falls back to Turkish; a missing key returns
        /// itself, so the gap is visible on screen.
        /// </summary>
        public string Get(string key)
        {
            if (_turkish == null)
            {
                _turkish = new Dictionary<string, string>(_entries.Length);
                _english = new Dictionary<string, string>(_entries.Length);
                foreach (Entry entry in _entries)
                {
                    _turkish[entry.Key] = entry.Text;
                    if (!string.IsNullOrEmpty(entry.English))
                        _english[entry.Key] = entry.English;
                }
            }

            if (Localization.Current == Language.English && _english.TryGetValue(key, out string english))
                return english;

            return _turkish.TryGetValue(key, out string text) ? text : key;
        }

        private void OnValidate() => _turkish = _english = null;
    }
}
