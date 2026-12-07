using UnityEngine;

namespace Noel.Gameplay
{
    [CreateAssetMenu(menuName = "Noel/Blast Config", fileName = "BlastConfig")]
    public sealed class BlastConfig : ScriptableObject
    {
        [SerializeField, Min(1), Tooltip("Boxes a blast out of the hands opens without upgrades.")]
        private int _baseCount = 2;

        [SerializeField, Min(0.001f), Tooltip("Seconds between two boxes of a blast.")]
        private float _secondsPerBox = 0.04f;

        [SerializeField, Min(1), Tooltip("Boxes that may be out of the pile at once; a blast waits for room. Keep it below the pool.")]
        private int _maxOut = 30;

        public int BaseCount => _baseCount;
        public float SecondsPerBox => _secondsPerBox;
        public int MaxOut => _maxOut;
    }
}
