using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Makes the light of a fire restless.</summary>
    [RequireComponent(typeof(Light))]
    public sealed class FireFlicker : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float _amount = 0.35f;
        [SerializeField] private float _speed = 5f;

        private Light _light;
        private float _intensity;

        private void Awake()
        {
            _light = GetComponent<Light>();
            _intensity = _light.intensity;
        }

        private void Update() =>
            _light.intensity = _intensity * (1f - _amount * Mathf.PerlinNoise(Time.time * _speed, 0.3f));
    }
}
