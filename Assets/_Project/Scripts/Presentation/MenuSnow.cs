using UnityEngine;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>Soft snowflakes drifting down over the menu; a fixed set of images, reused as they fall out.</summary>
    public sealed class MenuSnow : MonoBehaviour
    {
        [SerializeField] private RectTransform _area;
        [SerializeField] private Image[] _flakes;
        [SerializeField] private Vector2 _sizeRange = new Vector2(8f, 26f);
        [SerializeField] private Vector2 _fallRange = new Vector2(40f, 120f);
        [SerializeField, Min(0f)] private float _sway = 40f;

        private float[] _speeds;
        private float[] _phases;
        private float[] _homesX;

        private void Awake()
        {
            _speeds = new float[_flakes.Length];
            _phases = new float[_flakes.Length];
            _homesX = new float[_flakes.Length];
            for (int i = 0; i < _flakes.Length; i++)
                Spawn(i, Random.Range(0f, 1f));
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            float bottom = -_area.rect.height * 0.5f - 40f;
            for (int i = 0; i < _flakes.Length; i++)
            {
                RectTransform flake = _flakes[i].rectTransform;
                Vector2 at = flake.anchoredPosition;
                _phases[i] += dt;
                at.y -= _speeds[i] * dt;
                at.x = _homesX[i] + Mathf.Sin(_phases[i] * 0.9f) * _sway;
                flake.anchoredPosition = at;
                if (at.y < bottom)
                    Spawn(i, 0f);
            }
        }

        // Height 0 puts the flake just above the top edge, 1 anywhere down the screen.
        private void Spawn(int i, float height)
        {
            Rect rect = _area.rect;
            float size = Random.Range(_sizeRange.x, _sizeRange.y);
            _speeds[i] = Random.Range(_fallRange.x, _fallRange.y) * (size / _sizeRange.y + 0.3f);
            _phases[i] = Random.Range(0f, 10f);
            _homesX[i] = Random.Range(rect.xMin, rect.xMax);
            RectTransform flake = _flakes[i].rectTransform;
            flake.sizeDelta = new Vector2(size, size);
            flake.anchoredPosition = new Vector2(_homesX[i], rect.yMax + 30f - height * rect.height);
            Color color = _flakes[i].color;
            color.a = Mathf.Lerp(0.35f, 0.9f, size / _sizeRange.y);
            _flakes[i].color = color;
        }
    }
}
