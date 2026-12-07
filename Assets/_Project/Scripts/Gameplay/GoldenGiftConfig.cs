using UnityEngine;

namespace Noel.Gameplay
{
    [CreateAssetMenu(menuName = "Noel/Golden Gift Config", fileName = "GoldenGiftConfig")]
    public sealed class GoldenGiftConfig : ScriptableObject
    {
        [Header("Hiding place")]
        [SerializeField, Range(0.01f, 1f), Tooltip("It appears at the earliest when this share of the pile is left.")]
        private float _earliestShare = 0.15f;

        [SerializeField, Range(0.01f, 1f), Tooltip("It appears at the latest when this share of the pile is left.")]
        private float _latestShare = 0.04f;

        [SerializeField, Range(0f, 0.5f), Tooltip("Farthest distance from the middle, as a part of the radius of the pile.")]
        private float _spotRadius = 0.35f;

        [Header("Golden ribbon")]
        [SerializeField, Min(0)] private int _ribbonCount = 5;

        [Header("Opening")]
        [SerializeField, Min(1), Tooltip("Open commands it takes; no upgrade shortens this.")]
        private int _stepCount = 7;

        [SerializeField, Min(0f)] private float _stepDuration = 0.35f;

        [Header("Signs (0 = no ribbon found, 1 = all of them)")]
        [SerializeField, Tooltip("Intensity of the light above the hiding place.")]
        private AnimationCurve _glow = AnimationCurve.Linear(0f, 4f, 1f, 22f);

        [SerializeField, Tooltip("Glitter particles per second.")]
        private AnimationCurve _glitter = AnimationCurve.Linear(0f, 6f, 1f, 30f);

        [SerializeField, Tooltip("Metres around the hiding place in which the glitter rises.")]
        private AnimationCurve _searchRadius = AnimationCurve.Linear(0f, 3f, 1f, 0.5f);

        [SerializeField, Tooltip("Loudness of the bell; distance is added by the 3D sound.")]
        private AnimationCurve _bellVolume = AnimationCurve.Linear(0f, 0.35f, 1f, 0.9f);

        [SerializeField, Tooltip("Seconds between two rings of the bell.")]
        private AnimationCurve _bellInterval = AnimationCurve.Linear(0f, 6f, 1f, 2f);

        public float EarliestShare => _earliestShare;
        public float LatestShare => _latestShare;
        public float SpotRadius => _spotRadius;
        public int RibbonCount => _ribbonCount;
        public int StepCount => _stepCount;
        public float StepDuration => _stepDuration;
        public AnimationCurve Glow => _glow;
        public AnimationCurve Glitter => _glitter;
        public AnimationCurve SearchRadius => _searchRadius;
        public AnimationCurve BellVolume => _bellVolume;
        public AnimationCurve BellInterval => _bellInterval;
    }
}
