using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>The gift as big as a room that ends every floor but the last.</summary>
    [CreateAssetMenu(menuName = "Noel/Giant Gift Config", fileName = "GiantGiftConfig")]
    public sealed class GiantGiftConfig : ScriptableObject
    {
        [Header("Coming")]
        [SerializeField, Min(0f), Tooltip("It waits until the player is this far from the middle.")]
        private float _playerSpace = 2f;
        [SerializeField, Min(0.1f)] private float _fallSeconds = 1.1f;

        [Header("Opening")]
        [SerializeField, Min(1), Tooltip("Strokes of bare hands on the first floor.")]
        private int _strokeCount = 90;
        [SerializeField, Min(1), Tooltip("Even the best tools need this many strokes.")]
        private int _minStrokes = 24;
        [SerializeField, Min(0.01f), Tooltip("Seconds between two strokes at the least.")]
        private float _strokeSeconds = 0.13f;

        [Header("Inside")]
        [SerializeField, Min(1), Tooltip("Toys that fly into the grinder.")]
        private int _toys = 100;
        [SerializeField, Min(0.1f), Tooltip("Every one is worth so many average toys of the floor.")]
        private float _toysWorth = 3f;
        [SerializeField, Min(0)] private int _keys;
        [SerializeField, Min(0.1f), Tooltip("Seconds in which all toys fly out.")]
        private float _burstSeconds = 2.4f;

        public float PlayerSpace => _playerSpace;
        public float FallSeconds => _fallSeconds;
        public float StrokeSeconds => _strokeSeconds;
        public int Toys => _toys;
        public float ToysWorth => _toysWorth;
        public int Keys => _keys;
        public float BurstSeconds => _burstSeconds;

        /// <summary>The part of the gift one stroke opens.</summary>
        public float ShareOfStroke(float power) => Mathf.Min(power / _strokeCount, 1f / _minStrokes);
    }
}
