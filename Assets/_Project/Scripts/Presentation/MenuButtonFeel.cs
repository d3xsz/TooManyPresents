using UnityEngine;
using UnityEngine.EventSystems;

namespace Noel.Presentation
{
    /// <summary>
    /// A menu sign that answers the hand: it swells and tilts with a jingle when pointed at or selected, squashes when
    /// pressed and springs back. Runs on unscaled time, so it works in the paused game too.
    /// </summary>
    public sealed class MenuButtonFeel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
        IPointerUpHandler, ISelectHandler, IDeselectHandler
    {
        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioClip _hoverClip;
        [SerializeField] private AudioClip _pressClip;
        [SerializeField, Min(1f)] private float _hoverScale = 1.08f;
        [SerializeField, Range(0f, 1f)] private float _pressScale = 0.92f;
        [SerializeField] private float _hoverTilt = -2.5f;
        [SerializeField, Min(0f)] private float _wobble = 3f;
        [SerializeField, Min(0.1f)] private float _speed = 14f;

        private bool _isPointed;
        private bool _isSelected;
        private bool _isPressed;
        private float _wobbleTime;
        private float _scale = 1f;
        private float _tilt;
        private float _enabledAt;

        // A sign selected this soon after it appears was chosen by the menu, not by the player.
        private const float QuietSeconds = 0.3f;

        private bool IsLit => _isPointed || _isSelected;

        // The hand moves the selection, so only one sign is lit at a time; the first sign the menu selects for the
        // keyboard stays quiet until the hand reaches it.
        public void OnPointerEnter(PointerEventData eventData)
        {
            _isPointed = true;
            EventSystem events = EventSystem.current;
            if (events == null || events.currentSelectedGameObject == gameObject)
                Pulse(true);
            else
                events.SetSelectedGameObject(gameObject);
        }

        public void OnPointerExit(PointerEventData eventData) => _isPointed = _isPressed = false;

        public void OnSelect(BaseEventData eventData)
        {
            _isSelected = true;
            Pulse(Time.unscaledTime - _enabledAt > QuietSeconds);
        }

        public void OnDeselect(BaseEventData eventData) => _isSelected = false;

        public void OnPointerDown(PointerEventData eventData)
        {
            _isPressed = true;
            Play(_pressClip, 1f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isPressed = false;
            _scale = _hoverScale * 1.06f;
        }

        private void OnEnable() => _enabledAt = Time.unscaledTime;

        private void OnDisable()
        {
            _isPointed = _isSelected = _isPressed = false;
            _scale = 1f;
            _tilt = 0f;
            transform.localScale = Vector3.one;
            transform.localRotation = Quaternion.identity;
        }

        private void Pulse(bool withSound)
        {
            _wobbleTime = 0.5f;
            if (withSound)
                Play(_hoverClip, Random.Range(0.95f, 1.12f));
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            float targetScale = _isPressed ? _pressScale : IsLit ? _hoverScale : 1f;
            float targetTilt = IsLit ? _hoverTilt : 0f;
            float blend = 1f - Mathf.Exp(-_speed * dt);
            _scale = Mathf.Lerp(_scale, targetScale, blend);
            _tilt = Mathf.Lerp(_tilt, targetTilt, blend);

            // A short shake when the hand arrives, dying out.
            float shake = 0f;
            if (_wobbleTime > 0f)
            {
                _wobbleTime -= dt;
                shake = Mathf.Sin(_wobbleTime * 40f) * _wobble * _wobbleTime * 2f;
            }

            transform.localScale = new Vector3(_scale, _scale, 1f);
            transform.localRotation = Quaternion.Euler(0f, 0f, _tilt + shake);
        }

        private void Play(AudioClip clip, float pitch)
        {
            if (_audio == null || clip == null)
                return;

            _audio.pitch = pitch;
            _audio.PlayOneShot(clip);
        }
    }
}
