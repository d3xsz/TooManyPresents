using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>The fewer gifts are left, the warmer and brighter the hall.</summary>
    public sealed class HallWarmth : MonoBehaviour
    {
        [SerializeField] private Light[] _lamps;

        [Header("Full pile")]
        [SerializeField] private Color _coldLamp = new Color(0.95f, 0.88f, 0.78f);
        [SerializeField] private float _coldIntensity = 28f;
        [SerializeField] private Color _coldAmbient = new Color(0.22f, 0.22f, 0.25f);

        [Header("Empty hall")]
        [SerializeField] private Color _warmLamp = new Color(1f, 0.72f, 0.42f);
        [SerializeField] private float _warmIntensity = 42f;
        [SerializeField] private Color _warmAmbient = new Color(0.36f, 0.26f, 0.18f);

        private Color _lampTint = Color.white;
        private Color _ambientTint = Color.white;

        /// <summary>The light of the floor; counts from the next change of the pile on.</summary>
        public void SetTint(Color lamp, Color ambient)
        {
            _lampTint = lamp;
            _ambientTint = ambient;
        }

        private void OnEnable() => GameEvents.PileProgressChanged += OnPileProgressChanged;

        private void OnDisable() => GameEvents.PileProgressChanged -= OnPileProgressChanged;

        // One gift of thousands changes too little to be seen, so no smoothing is needed.
        private void OnPileProgressChanged(int remaining, int total)
        {
            float warmth = 1f - (float)remaining / total;
            Color color = Color.Lerp(_coldLamp, _warmLamp, warmth) * _lampTint;
            float intensity = Mathf.Lerp(_coldIntensity, _warmIntensity, warmth);
            for (int i = 0; i < _lamps.Length; i++)
            {
                _lamps[i].color = color;
                _lamps[i].intensity = intensity;
            }

            RenderSettings.ambientLight = Color.Lerp(_coldAmbient, _warmAmbient, warmth) * _ambientTint;
        }
    }
}
