using UnityEngine;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>A bar that glides to its new length. Sleeps while nothing changes.</summary>
    public sealed class UiBar : MonoBehaviour
    {
        [SerializeField, Tooltip("Stretched from the left edge of its parent.")]
        private Image _fill;
        [SerializeField] private float _speed = 10f;

        private float _shown;
        private float _target;

        public Color Color
        {
            set => _fill.color = value;
        }

        /// <summary>From 0 (empty) to 1 (full).</summary>
        public void Show(float part)
        {
            _target = Mathf.Clamp01(part);
            if (!Mathf.Approximately(_target, _shown))
                enabled = true;
        }

        private void OnDisable() => Apply(_target);

        private void Update()
        {
            Apply(Mathf.Lerp(_shown, _target, 1f - Mathf.Exp(-_speed * Time.unscaledDeltaTime)));
            if (Mathf.Abs(_target - _shown) < 0.002f)
                enabled = false;
        }

        private void Apply(float part)
        {
            _shown = part;
            _fill.rectTransform.anchorMax = new Vector2(part, 1f);
        }
    }
}
