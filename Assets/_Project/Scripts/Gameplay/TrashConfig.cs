using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>The paper of the opened gifts: how it lies on the floor, how much the sack holds and what the stove makes of it.</summary>
    [CreateAssetMenu(menuName = "Noel/Trash Config")]
    public sealed class TrashConfig : ScriptableObject
    {
        [SerializeField, Min(1), Tooltip("Paper left by every gift opened by hand.")]
        private int _paperPerGift = 1;
        [SerializeField, Min(1), Tooltip("Only when every ball is on the floor, new paper goes onto the nearest one, up to this much.")]
        private int _heapSize = 3;
        [SerializeField, Min(0f), Tooltip("Metres around the opened gift in which its paper lands.")]
        private float _scatter = 0.45f;
        [SerializeField, Min(1), Tooltip("Balls of paper there can be at the same time.")]
        private int _maxHeaps = 120;
        [SerializeField, Min(0f), Tooltip("Seconds between two balls picked up while the command is held.")]
        private float _collectSeconds = 0.07f;

        [Header("Mess")]
        [SerializeField, Min(0), Tooltip("Paper on the floor from which walking gets slower.")]
        private int _messStart = 40;
        [SerializeField, Min(1), Tooltip("Paper on the floor at which walking is slowest.")]
        private int _messFull = 160;
        [SerializeField, Range(0.3f, 1f)] private float _slowestWalk = 0.75f;

        [Header("Stove")]
        [SerializeField, Tooltip("Its length is the most heat the stove can have.")]
        private BoostDefinition _heat;
        [SerializeField, Min(0.1f)] private float _secondsPerPaper = 2f;

        [Header("Sweeper elf")]
        [SerializeField, Min(1), Tooltip("Paper it gathers before it takes it to the fireplace.")]
        private int _sweeperCarry = 10;
        [SerializeField, Min(0.1f), Tooltip("Metres a second at the first level; the upgrade multiplies it.")]
        private float _sweeperSpeed = 2.2f;
        [SerializeField, Min(0.05f)] private float _sweeperPickSeconds = 0.5f;
        [SerializeField, Min(0.05f)] private float _sweeperBurnSeconds = 0.8f;
        [SerializeField, Min(0.05f)] private float _sweeperArriveSeconds = 0.6f;
        [SerializeField, Min(0.1f), Tooltip("Metres a second it climbs up or down the pile.")]
        private float _sweeperClimbSpeed = 1.5f;
        [SerializeField, Min(0f), Tooltip("Height above its feet from which it throws the paper into the fire.")]
        private float _sweeperThrowHeight = 0.5f;
        [SerializeField, Min(0.05f), Tooltip("Ground higher than this ahead of it is the pile, which it walks around.")]
        private float _sweeperStepHeight = 0.25f;
        [SerializeField, Min(0.1f)] private float _sweeperLookAhead = 0.6f;

        public int PaperPerGift => _paperPerGift;
        public int HeapSize => _heapSize;
        public float Scatter => _scatter;
        public float CollectSeconds => _collectSeconds;
        public int MaxHeaps => _maxHeaps;
        public BoostDefinition Heat => _heat;
        public float SecondsPerPaper => _secondsPerPaper;
        public int SweeperCarry => _sweeperCarry;
        public float SweeperSpeed => _sweeperSpeed;
        public float SweeperPickSeconds => _sweeperPickSeconds;
        public float SweeperBurnSeconds => _sweeperBurnSeconds;
        public float SweeperArriveSeconds => _sweeperArriveSeconds;
        public float SweeperClimbSpeed => _sweeperClimbSpeed;
        public float SweeperThrowHeight => _sweeperThrowHeight;
        public float SweeperStepHeight => _sweeperStepHeight;
        public float SweeperLookAhead => _sweeperLookAhead;

        /// <summary>The factor for the walking speed with so much paper on the floor.</summary>
        public float WalkFactor(int paperOnFloor) =>
            Mathf.Lerp(1f, _slowestWalk, Mathf.InverseLerp(_messStart, Mathf.Max(_messStart + 1, _messFull), paperOnFloor));

        public bool IsMessy(int paperOnFloor) => paperOnFloor >= _messStart && _messStart > 0;
    }
}
