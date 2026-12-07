using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>How an elf moves. How often it opens a box belongs to its upgrade.</summary>
    [CreateAssetMenu(menuName = "Noel/Elf Config", fileName = "ElfConfig")]
    public sealed class ElfConfig : ScriptableObject
    {
        [SerializeField, Min(0.1f), Tooltip("Seconds it takes to slip in under the door.")]
        private float _arrivalDuration = 1.2f;

        [SerializeField, Min(0f), Tooltip("Seconds between two elves that come at the same time.")]
        private float _arrivalGap = 0.5f;

        [SerializeField, Min(0.1f), Tooltip("Metres per second when there is no hurry.")]
        private float _walkSpeed = 3.5f;

        [SerializeField, Min(0.1f), Tooltip("Metres per second it never exceeds, however short the time per box is.")]
        private float _maxSpeed = 7f;

        [SerializeField, Min(0.1f), Tooltip("Metres per second up and down the boxes.")]
        private float _climbSpeed = 5f;

        [SerializeField, Range(0.1f, 0.9f), Tooltip("Part of the time per box that may go into walking.")]
        private float _walkShare = 0.5f;

        [SerializeField, Min(0f), Tooltip("Metres between the elf and the middle of the box it opens.")]
        private float _standDistance = 0.45f;

        [SerializeField, Min(0f), Tooltip("Boxes closer to the player than this are left alone.")]
        private float _playerSpace = 1.8f;

        [SerializeField, Min(1), Tooltip("Boxes it compares before it goes to the nearest one.")]
        private int _tries = 12;

        [Header("Opening")]
        [SerializeField, Min(0.1f), Tooltip("Strokes of bare hands one of its strokes is worth.")]
        private float _strokePower = 2f;

        [SerializeField, Min(0.01f)] private float _strokeSeconds = 0.16f;

        public float ArrivalDuration => _arrivalDuration;
        public float ArrivalGap => _arrivalGap;
        public float WalkSpeed => _walkSpeed;
        public float MaxSpeed => _maxSpeed;
        public float ClimbSpeed => _climbSpeed;
        public float WalkShare => _walkShare;
        public float StandDistance => _standDistance;
        public float PlayerSpace => _playerSpace;
        public int Tries => _tries;
        public float StrokePower => _strokePower;
        public float StrokeSeconds => _strokeSeconds;
    }
}
