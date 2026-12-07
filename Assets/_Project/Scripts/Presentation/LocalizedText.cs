using Noel.Core;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>A label that never changes while playing: written in the current language when it appears.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private TextTable _texts;
        [SerializeField] private string _key;

        private void OnEnable() => GetComponent<TMP_Text>().text = _texts.Get(_key);
    }
}
