using UnityEngine;

namespace Noel.Gameplay
{
    [CreateAssetMenu(menuName = "Noel/Grinder Config", fileName = "GrinderConfig")]
    public sealed class GrinderConfig : ScriptableObject
    {
        [SerializeField, Min(1), Tooltip("It does not start with fewer toys. Once the pile is gone it takes whatever is left.")]
        private int _minToys = 20;

        [SerializeField, Min(0f), Tooltip("A load pays this part more for every toy above the minimum.")]
        private float _bonusPerExtraToy = 0.004f;

        [SerializeField, Min(0f), Tooltip("Seconds it waits for more toys before it starts with a load that is not full.")]
        private float _waitSeconds = 1f;

        [Header("Emptying the bag")]
        [SerializeField, Min(0.001f), Tooltip("Seconds between the first two toys.")]
        private float _firstThrowSeconds = 0.14f;

        [SerializeField, Range(0.5f, 1f), Tooltip("Every throw is quicker than the one before it by this factor.")]
        private float _throwAcceleration = 0.93f;

        [SerializeField, Min(0.001f)] private float _fastestThrowSeconds = 0.01f;

        [SerializeField, Min(0.1f), Tooltip("Metres the player may step back before the emptying stops.")]
        private float _leaveDistance = 1.5f;

        [SerializeField, Min(0.1f), Tooltip("With the upgrade, the bag empties by itself this close to the grinder.")]
        private float _autoFeedDistance = 2.6f;

        [SerializeField, Min(0.1f), Tooltip("Seconds a toy rides on the conveyor belt before it drops into the grinder.")]
        private float _conveyorRideSeconds = 2.5f;

        [SerializeField, Min(0.5f), Tooltip("Bundles of toys put on the belt every second; the upgrade's rate is spread over them.")]
        private float _conveyorBundlesPerSecond = 4f;

        public int MinToys => _minToys;
        public float WaitSeconds => _waitSeconds;
        public float FirstThrowSeconds => _firstThrowSeconds;
        public float ThrowAcceleration => _throwAcceleration;
        public float FastestThrowSeconds => _fastestThrowSeconds;
        public float LeaveDistance => _leaveDistance;
        public float AutoFeedDistance => _autoFeedDistance;
        public float ConveyorRideSeconds => _conveyorRideSeconds;
        public float ConveyorBundlesPerSecond => _conveyorBundlesPerSecond;

        public float LoadBonus(int toys, float factor = 1f) =>
            1f + Mathf.Max(0, toys - _minToys) * _bonusPerExtraToy * factor;
    }
}
