using UnityEngine;

namespace Noel.Gameplay
{
    public enum TargetPath
    {
        /// <summary>Circles around the pile, up and down in the air.</summary>
        Fly = 0,

        /// <summary>Runs around the pile on the floor and turns back now and then.</summary>
        Run = 1,

        /// <summary>Stays where it is.</summary>
        Stand = 2,

        /// <summary>Comes down from the ceiling and lies on the floor for the rest of the time.</summary>
        Fall = 3
    }

    /// <summary>
    /// Something that happens on a floor every few minutes: things to catch or to break, a boost, or both.
    /// </summary>
    [CreateAssetMenu(menuName = "Noel/Floor Event", fileName = "FloorEvent")]
    public sealed class FloorEventDefinition : ScriptableObject
    {
        [SerializeField, Tooltip("Key of the texts event.<id>.name and event.<id>.start.")]
        private string _id;

        [Header("Time")]
        [SerializeField, Min(1f)] private float _seconds = 35f;
        [SerializeField, Tooltip("Seconds between two of them, at the least and at the most.")]
        private Vector2 _pause = new Vector2(150f, 240f);
        [SerializeField, Min(0f), Tooltip("Seconds before the first one on the floor.")]
        private float _firstPause = 120f;

        [Header("Things to catch")]
        [SerializeField] private EventTarget _target;
        [SerializeField, Min(0)] private int _count = 8;
        [SerializeField] private TargetPath _path;
        [SerializeField, Tooltip("Metres outside the pile, at the least and at the most.")]
        private Vector2 _distance = new Vector2(0.7f, 1.6f);
        [SerializeField, Tooltip("Metres above the floor, at the least and at the most.")]
        private Vector2 _height = new Vector2(1.1f, 2f);
        [SerializeField, Min(0f), Tooltip("Metres per second.")]
        private float _speed = 1.5f;
        [SerializeField, Min(1), Tooltip("Clicks it takes.")]
        private int _hits = 1;

        [Header("Reward")]
        [SerializeField, Min(0f), Tooltip("Every target pays the Joy of so many average toys at once.")]
        private float _toysWorth = 10f;
        [SerializeField, Min(0), Tooltip("A caught target dives into the pile and blasts open so many gifts.")]
        private int _blastCount = 12;
        [SerializeField, Min(0.05f), Tooltip("How long its dive into the pile takes.")]
        private float _diveSeconds = 0.6f;
        [SerializeField, Min(0), Tooltip("For all of them.")]
        private int _keysForAll;
        [SerializeField, Tooltip("Runs for the whole event; optional.")]
        private BoostDefinition _boost;
        [SerializeField, Tooltip("The reward for catching every target; optional.")]
        private BoostDefinition _allBoost;
        [SerializeField, Tooltip("What it costs when targets are left at the end; optional.")]
        private BoostDefinition _missBoost;

        public string Id => _id;
        public string NameKey => $"event.{_id}.name";
        public string StartKey => $"event.{_id}.start";
        public float Seconds => _seconds;
        public Vector2 Pause => _pause;
        public float FirstPause => _firstPause;
        public EventTarget Target => _target;
        public int Count => _target != null ? _count : 0;
        public TargetPath Path => _path;
        public Vector2 Distance => _distance;
        public Vector2 Height => _height;
        public float Speed => _speed;
        public int Hits => _hits;
        public float ToysWorth => _toysWorth;
        public int KeysForAll => _keysForAll;
        public int BlastCount => _blastCount;
        public float DiveSeconds => _diveSeconds;
        public BoostDefinition Boost => _boost;
        public BoostDefinition AllBoost => _allBoost;
        public BoostDefinition MissBoost => _missBoost;
    }
}
