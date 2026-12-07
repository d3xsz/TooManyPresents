using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Thick snow around the player during a snowstorm, so it is seen from anywhere in the hall.</summary>
    public sealed class SnowstormSnow : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _snow;
        [SerializeField, Tooltip("Where the snow starts, seen from the player.")]
        private Vector3 _offset = new Vector3(0f, 6f, 0f);

        [Header("Set on the instance in the scene")]
        [SerializeField] private Transform _player;

        private void OnEnable()
        {
            GameEvents.SnowstormStarted += OnSnowstormStarted;
            GameEvents.SnowstormEnded += OnSnowstormEnded;
        }

        private void OnDisable()
        {
            GameEvents.SnowstormStarted -= OnSnowstormStarted;
            GameEvents.SnowstormEnded -= OnSnowstormEnded;
        }

        private void OnSnowstormStarted(float duration)
        {
            Follow();
            _snow.Play();
        }

        // Flakes in the air still fall to the ground.
        private void OnSnowstormEnded() => _snow.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        private void LateUpdate()
        {
            if (_snow.isEmitting)
                Follow();
        }

        private void Follow() => _snow.transform.position = _player.position + _offset;
    }
}
