using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// Sound and particles for every opening step. All boxes share the same few particle systems
    /// and audio sources, so nothing is created while playing.
    /// </summary>
    public sealed class GiftFeedback : MonoBehaviour
    {
        [Header("Particles")]
        [SerializeField] private ParticleSystem _paper;
        [SerializeField] private ParticleSystem _ribbon;
        [SerializeField, Tooltip("Small versions for the box in the player's hands, which is very close to the eye.")]
        private ParticleSystem _heldPaper;
        [SerializeField] private ParticleSystem _heldRibbon;
        [SerializeField] private int _hitPaperCount = 6;
        [SerializeField] private int _openPaperCount = 30;
        [SerializeField] private int _ribbonCount = 14;
        [SerializeField, Tooltip("Extra paper per point of combo multiplier above 1.")]
        private float _paperPerMultiplier = 0.12f;

        [Header("Confetti")]
        [SerializeField] private ParticleSystem _confetti;
        [SerializeField, Tooltip("Thrown up when a snowstorm starts.")]
        private int _stormStartConfetti = 160;
        [SerializeField, Tooltip("Added to every box opened during a snowstorm.")]
        private int _stormBoxConfetti = 30;

        [Header("Sound")]
        [SerializeField, Tooltip("Used in turn, so quick sounds can overlap.")]
        private AudioSource[] _sources;
        [SerializeField, Tooltip("The lid pops off.")]
        private AudioClip _openClip;
        [SerializeField] private AudioClip _ribbonClip;
        [SerializeField] private AudioClip[] _tearClips;
        [SerializeField, Tooltip("Pitch added over the whole box, so the opening builds up.")]
        private float _pitchClimb = 0.35f;
        [SerializeField] private float _randomPitch = 0.06f;

        private int _nextSource;
        private float _comboMultiplier = 1f;
        private bool _isStorm;
        private Vector3 _lastOpenedCenter;

        private void OnEnable()
        {
            GameEvents.GiftOpenStepped += OnGiftOpenStepped;
            GameEvents.ComboChanged += OnComboChanged;
            GameEvents.SnowstormStarted += OnSnowstormStarted;
            GameEvents.SnowstormEnded += OnSnowstormEnded;
        }

        private void OnDisable()
        {
            GameEvents.GiftOpenStepped -= OnGiftOpenStepped;
            GameEvents.ComboChanged -= OnComboChanged;
            GameEvents.SnowstormStarted -= OnSnowstormStarted;
            GameEvents.SnowstormEnded -= OnSnowstormEnded;
        }

        private void OnComboChanged(int count, float multiplier) => _comboMultiplier = multiplier;

        // The star box has just been opened, so the confetti flies out of it.
        private void OnSnowstormStarted(float duration)
        {
            _isStorm = true;
            EmitConfetti(_lastOpenedCenter, _stormStartConfetti);
        }

        private void OnSnowstormEnded() => _isStorm = false;

        private void OnGiftOpenStepped(GiftBox box, int step, int totalSteps)
        {
            GiftBoxType type = box.Type;
            Vector3 center = box.Center;
            Color wrap = box.Look.Wrap.color;
            Color ribbonColor = box.Look.Ribbon.color;
            ParticleSystem paper = box.IsHeld ? _heldPaper : _paper;
            ParticleSystem ribbon = box.IsHeld ? _heldRibbon : _ribbon;

            // The last strokes sound alike for short and for long boxes.
            float pitch = 1f + _pitchClimb * step / totalSteps;

            switch (box.State)
            {
                case GiftBoxState.RibbonCut:
                    Play(_ribbonClip, center, pitch);
                    Emit(ribbon, center, ribbonColor, _ribbonCount);
                    break;

                case GiftBoxState.Torn:
                    Play(_tearClips[Random.Range(0, _tearClips.Length)], center, pitch);
                    Emit(paper, center, wrap, _hitPaperCount);
                    break;

                case GiftBoxState.Opened:
                    Play(_openClip, center, 1f);
                    Emit(paper, center, wrap, OpenPaperCount(box));
                    if (totalSteps == 1)
                        Emit(ribbon, center, ribbonColor, _ribbonCount);
                    if (type.OpenJingle != null)
                        Play(type.OpenJingle, center, 1f);
                    if (_isStorm)
                        EmitConfetti(box.BurstPoint, _stormBoxConfetti);
                    _lastOpenedCenter = box.BurstPoint;
                    break;
            }
        }

        private int OpenPaperCount(GiftBox box)
        {
            float combo = box.IsHeld ? 1f + (_comboMultiplier - 1f) * _paperPerMultiplier : 1f;
            return Mathf.RoundToInt(_openPaperCount * combo);
        }

        // Without a start colour every piece takes a random one from the particle system.
        private void EmitConfetti(Vector3 position, int count) =>
            _confetti.Emit(new ParticleSystem.EmitParams { position = position, applyShapeToPosition = true }, count);

        private static void Emit(ParticleSystem system, Vector3 position, Color color, int count)
        {
            var parameters = new ParticleSystem.EmitParams
            {
                position = position,
                applyShapeToPosition = true,
                startColor = color
            };
            system.Emit(parameters, count);
        }

        private void Play(AudioClip clip, Vector3 position, float pitch)
        {
            AudioSource source = _sources[_nextSource];
            _nextSource = (_nextSource + 1) % _sources.Length;

            source.transform.position = position;
            source.pitch = pitch + Random.Range(-_randomPitch, _randomPitch);
            source.clip = clip;
            source.Play();
        }
    }
}
