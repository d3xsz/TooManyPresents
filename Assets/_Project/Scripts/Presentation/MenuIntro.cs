using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// Brings the main menu to life: the picture drifts slowly closer, the title drops in with a bounce and then
    /// breathes, and the signs slide in one after another each time they appear.
    /// </summary>
    public sealed class MenuIntro : MonoBehaviour
    {
        [SerializeField] private RectTransform _background;
        [SerializeField] private RectTransform _logo;
        [SerializeField] private RectTransform[] _signs;
        [SerializeField, Min(0f)] private float _driftScale = 0.05f;
        [SerializeField, Min(1f)] private float _driftSeconds = 24f;
        [SerializeField, Min(0.1f)] private float _logoDropSeconds = 0.9f;
        [SerializeField] private float _logoDropHeight = 520f;
        [SerializeField, Min(0f)] private float _logoBreath = 0.025f;
        [SerializeField, Min(0.1f)] private float _signSeconds = 0.45f;
        [SerializeField, Min(0f)] private float _signGap = 0.09f;
        [SerializeField] private float _signSlide = 700f;

        private Vector2 _logoHome;
        private Vector2[] _signHomes;
        private float _time;
        private float _signTime;
        private bool _wereSignsShown;

        private void Awake()
        {
            _logoHome = _logo.anchoredPosition;
            _signHomes = new Vector2[_signs.Length];
            for (int i = 0; i < _signs.Length; i++)
                _signHomes[i] = _signs[i].anchoredPosition;
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _time += dt;

            float drift = 1f + _driftScale * (0.5f - 0.5f * Mathf.Cos(_time * Mathf.PI * 2f / _driftSeconds));
            _background.localScale = new Vector3(drift, drift, 1f);

            float drop = Mathf.Clamp01(_time / _logoDropSeconds);
            _logo.anchoredPosition = _logoHome + new Vector2(0f, _logoDropHeight * (1f - Bounce(drop)));
            float breath = 1f + _logoBreath * Mathf.Sin(_time * 2.2f);
            _logo.localScale = new Vector3(breath, breath, 1f);
            _logo.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(_time * 1.3f) * 1.2f);

            AnimateSigns(dt);
        }

        private void AnimateSigns(float dt)
        {
            // The signs share a parent that the menu hides and shows; each showing starts the slide again.
            bool shown = _signs.Length > 0 && _signs[0].parent.gameObject.activeInHierarchy;
            if (shown && !_wereSignsShown)
                _signTime = 0f;
            _wereSignsShown = shown;
            if (!shown)
                return;

            _signTime += dt;
            int order = 0;
            for (int i = 0; i < _signs.Length; i++)
            {
                if (!_signs[i].gameObject.activeSelf)
                    continue;

                float t = Mathf.Clamp01((_signTime - order * _signGap) / _signSeconds);
                order++;
                _signs[i].anchoredPosition = _signHomes[i] + new Vector2(_signSlide * (1f - BackOut(t)), 0f);
            }
        }

        // Falls, then bounces twice on landing.
        private static float Bounce(float t)
        {
            if (t < 0.6f)
                return t * t / 0.36f;
            if (t < 0.85f)
            {
                float u = (t - 0.725f) / 0.125f;
                return 1f - 0.08f * (1f - u * u);
            }

            float v = (t - 0.925f) / 0.075f;
            return 1f - 0.025f * (1f - v * v);
        }

        // Overshoots a little before settling.
        private static float BackOut(float t)
        {
            const float s = 1.7f;
            t -= 1f;
            return t * t * ((s + 1f) * t + s) + 1f;
        }
    }
}
