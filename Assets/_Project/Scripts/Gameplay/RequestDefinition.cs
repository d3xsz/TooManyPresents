using UnityEngine;

namespace Noel.Gameplay
{
    public enum RequestKind
    {
        /// <summary>Toys of one kind, whoever opens their gifts. The amount follows from how rare it is.</summary>
        FindToy = 0,
        ReachCombo = 1,
        OpenByHand = 2,
        CatchRunners = 3,
        OpenLocked = 4,
        BlastGifts = 5,
        FindGolden = 6,

        /// <summary>Toys in one load of the grinder; the amount is percent of what it can take.</summary>
        GrindLoad = 7,
        BuyUpgrades = 8
    }

    /// <summary>A wish the elves may have. A new one is a new asset.</summary>
    [CreateAssetMenu(menuName = "Noel/Request", fileName = "Request")]
    public sealed class RequestDefinition : ScriptableObject
    {
        [SerializeField, Tooltip("Stable key for saves and for the text request.<id>, with {0} amount and {1} toy.")]
        private string _id;
        [SerializeField] private RequestKind _kind;
        [SerializeField, Tooltip("At the least and at the most. For FindToy: gifts it takes on average.")]
        private Vector2Int _amount = Vector2Int.one;
        [SerializeField, Min(1), Tooltip("Amounts are rounded to this.")]
        private int _step = 1;

        [Header("When")]
        [SerializeField, Min(0), Tooltip("0 is the first floor.")]
        private int _firstFloor;
        [SerializeField, Tooltip("Only while the stat below is above 0.")]
        private bool _hasNeed;
        [SerializeField] private StatId _need;

        [Header("Reward: one of the two")]
        [SerializeField, Tooltip("At the least and at the most.")]
        private Vector2Int _keys = new Vector2Int(1, 2);
        [SerializeField, Min(0f), Tooltip("Joy of so many average toys.")]
        private float _toysWorth = 60f;

        public string Id => _id;
        public string TextKey => "request." + _id;
        public RequestKind Kind => _kind;
        public Vector2Int Amount => _amount;
        public int Step => _step;
        public Vector2Int Keys => _keys;
        public float ToysWorth => _toysWorth;

        public bool IsPossible(GameStats stats, int floor) => floor >= _firstFloor && (!_hasNeed || stats.Get(_need) > 0f);
    }
}
