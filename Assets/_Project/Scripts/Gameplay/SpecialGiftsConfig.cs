using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>The rules of locked boxes and of boxes that run away. Which boxes do that is in their types.</summary>
    [CreateAssetMenu(menuName = "Noel/Special Gifts Config", fileName = "SpecialGiftsConfig")]
    public sealed class SpecialGiftsConfig : ScriptableObject
    {
        [Header("Keys")]
        [SerializeField, Tooltip("Gifts opened by anybody between two keys, at the least and at the most.")]
        private Vector2Int _giftsPerKey = new Vector2Int(70, 110);

        [Header("Running away")]
        [SerializeField, Min(0f), Tooltip("Seconds between the player's look and the jump.")]
        private float _reactionSeconds = 0.35f;

        [SerializeField, Tooltip("How far it jumps in metres, at the least and at the most.")]
        private Vector2 _hopDistance = new Vector2(1.4f, 3f);

        [SerializeField, Min(0f), Tooltip("It never lands closer to the player than this.")]
        private float _playerSpace = 1.5f;

        [SerializeField, Min(1), Tooltip("Places it looks at before it gives up until the next try.")]
        private int _tries = 40;

        public Vector2Int GiftsPerKey => _giftsPerKey;
        public float ReactionSeconds => _reactionSeconds;
        public Vector2 HopDistance => _hopDistance;
        public float PlayerSpace => _playerSpace;
        public int Tries => _tries;
    }
}
