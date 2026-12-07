namespace Noel.Gameplay
{
    /// <summary>A short time in which every box is worth more.</summary>
    public sealed class SnowstormController
    {
        private readonly float _duration;
        private readonly float _activeMultiplier;

        private float _secondsLeft;

        public SnowstormController(float duration, float multiplier)
        {
            _duration = duration;
            _activeMultiplier = multiplier;
        }

        /// <summary>Seconds added to every storm that starts from now on.</summary>
        public float ExtraSeconds { get; set; }

        /// <summary>Factor for the multiplier.</summary>
        public float Power { get; set; } = 1f;

        public bool IsActive => _secondsLeft > 0f;
        public float Multiplier => IsActive ? _activeMultiplier * Power : 1f;

        /// <summary>Starting again during a storm refills its time instead of adding to it.</summary>
        public void Begin()
        {
            _secondsLeft = _duration + ExtraSeconds;
            GameEvents.RaiseSnowstormStarted(_secondsLeft);
        }

        public void Tick(float deltaTime)
        {
            if (!IsActive)
                return;

            _secondsLeft -= deltaTime;
            if (!IsActive)
                GameEvents.RaiseSnowstormEnded();
        }
    }
}
