using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>The one gift that ends the game. Takes more steps than any other and always all of them.</summary>
    public sealed class GoldenGift : MonoBehaviour, IOpenable
    {
        [SerializeField] private GoldenGiftConfig _config;
        [SerializeField] private Collider _collider;

        private int _step;
        private float _stepTimeLeft;
        private bool _openQueued;

        public bool CanOpen => _step < _config.StepCount;

        private void Update()
        {
            if (_stepTimeLeft <= 0f)
                return;

            _stepTimeLeft -= Time.deltaTime;
            if (_stepTimeLeft <= 0f && _openQueued)
            {
                _openQueued = false;
                Advance();
            }
        }

        public void Open()
        {
            if (!CanOpen)
                return;

            if (_stepTimeLeft > 0f)
                _openQueued = true;
            else
                Advance();
        }

        private void Advance()
        {
            _step++;
            _stepTimeLeft = _config.StepDuration;
            _collider.enabled = CanOpen;

            GameEvents.RaiseGoldenGiftStepped(_step, _config.StepCount);
            if (!CanOpen)
                GameEvents.RaiseGoldenGiftOpened();
        }
    }
}
