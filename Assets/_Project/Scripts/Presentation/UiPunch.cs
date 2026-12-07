using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>A quick bounce for UI that has just changed. Sleeps while nothing happens.</summary>
    public sealed class UiPunch : MonoBehaviour
    {
        [SerializeField] private float _duration = 0.25f;
        [SerializeField] private float _strength = 0.18f;

        private float _time;

        public void Play()
        {
            _time = 0f;
            enabled = true;
        }

        private void OnDisable() => transform.localScale = Vector3.one;

        private void Update()
        {
            _time += Time.deltaTime;
            if (_time >= _duration)
            {
                enabled = false;
                return;
            }

            float swing = Ease.Wobble(_time / _duration, 1f) * _strength;
            transform.localScale = Vector3.one * (1f + swing);
        }
    }
}
