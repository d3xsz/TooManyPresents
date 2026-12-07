using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>The magic door. What lies behind it only exists once it opens.</summary>
    public sealed class FactoryDoor : MonoBehaviour
    {
        [SerializeField] private Transform _leftHinge;
        [SerializeField] private Transform _rightHinge;
        [SerializeField] private GameObject _outside;
        [SerializeField] private AudioSource _audio;
        [SerializeField] private float _openAngle = 88f;
        [SerializeField] private float _openDuration = 3.5f;

        private float _time;

        private void Awake()
        {
            _outside.SetActive(false);
            enabled = false;
        }

        public void Open()
        {
            _time = 0f;
            _outside.SetActive(true);
            _audio.Play();
            enabled = true;
        }

        /// <summary>For a game whose ending has been seen before.</summary>
        public void StandOpen()
        {
            _outside.SetActive(true);
            Pose(1f);
        }

        private void Update()
        {
            _time += Time.deltaTime;
            Pose(Mathf.SmoothStep(0f, 1f, _time / _openDuration));
            if (_time >= _openDuration)
                enabled = false;
        }

        private void Pose(float open)
        {
            _leftHinge.localRotation = Quaternion.Euler(0f, -open * _openAngle, 0f);
            _rightHinge.localRotation = Quaternion.Euler(0f, open * _openAngle, 0f);
        }
    }
}
