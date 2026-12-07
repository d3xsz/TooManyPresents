using UnityEngine;
using UnityEngine.EventSystems;

namespace Noel.Presentation
{
    /// <summary>The mouse wheel makes the upgrade tree bigger and smaller around the cursor.</summary>
    public sealed class TreeZoom : MonoBehaviour, IScrollHandler
    {
        [SerializeField] private RectTransform _content;
        [SerializeField] private float _smallest = 0.4f;
        [SerializeField] private float _biggest = 1.2f;
        [SerializeField] private float _step = 1.12f;

        public void OnScroll(PointerEventData data)
        {
            if (data.scrollDelta.y == 0f ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, data.position,
                    data.enterEventCamera, out Vector2 cursor))
                return;

            float old = _content.localScale.x;
            float scale = Mathf.Clamp(data.scrollDelta.y > 0f ? old * _step : old / _step, _smallest, _biggest);
            _content.anchoredPosition = cursor + (_content.anchoredPosition - cursor) * (scale / old);
            _content.localScale = Vector3.one * scale;
        }
    }
}
