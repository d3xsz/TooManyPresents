using System.Collections.Generic;
using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The collection. The first toy of every kind, and later its golden one, waits with the player until it is
    /// put onto its place on the shelf. Every toy there makes all toys worth a little more; a full row (a set)
    /// brings a lasting bonus of its own.
    /// </summary>
    public sealed class ToyShelf : MonoBehaviour
    {
        [SerializeField] private ShelfConfig _config;

        [Header("Set on the instance in the scene")]
        [SerializeField, Tooltip("Toys fly from here to the shelf.")]
        private Transform _player;

        private bool[] _isFound;
        private bool[] _isGolden;
        private bool[] _isWaiting;
        private bool[] _isGoldenWaiting;
        private readonly List<BoostChange> _setChanges = new List<BoostChange>(16);
        private BoostSystem _boosts;
        private GiftBox _goldenBox;

        public ShelfConfig Config => _config;

        /// <summary>Toys on the shelf.</summary>
        public int Found { get; private set; }
        public int Golden { get; private set; }

        /// <summary>Toys found that still wait to be put on the shelf.</summary>
        public int Waiting { get; private set; }
        public int SetsDone { get; private set; }
        public float Bonus => Found * _config.ToyBonus + Golden * _config.GoldenBonus;

        public bool IsFound(int place) => _isFound[place];

        public bool IsGolden(int place) => _isGolden[place];

        /// <summary>A new toy or a golden one waits for this place.</summary>
        public bool IsWaiting(int place) => _isWaiting[place] || _isGoldenWaiting[place];

        /// <summary>The toy that waits for this place is golden.</summary>
        public bool IsGoldenWaiting(int place) => _isGoldenWaiting[place];

        public bool IsSetDone(int set)
        {
            int start = set * _config.SetSize;
            for (int i = start; i < start + _config.SetSize && i < _isFound.Length; i++)
            {
                if (!_isFound[i])
                    return false;
            }

            return true;
        }

        /// <summary>Called by GameBootstrap after the boosts; save is null for a new game.</summary>
        public void Initialize(SaveData save, BoostSystem boosts)
        {
            _boosts = boosts;
            int count = _config.Toys.Count;
            _isFound = new bool[count];
            _isGolden = new bool[count];
            _isWaiting = new bool[count];
            _isGoldenWaiting = new bool[count];
            if (save != null)
            {
                Load(save.shelf, _isFound);
                Load(save.goldenShelf, _isGolden);
                Load(save.shelfWaiting, _isWaiting);
                Load(save.goldenWaiting, _isGoldenWaiting);
            }

            for (int i = 0; i < count; i++)
            {
                _isFound[i] |= _isGolden[i];
                _isWaiting[i] &= !_isFound[i];
                _isGoldenWaiting[i] &= !_isGolden[i];
                Found += _isFound[i] ? 1 : 0;
                Golden += _isGolden[i] ? 1 : 0;
                Waiting += IsWaiting(i) ? 1 : 0;
            }

            Apply();
        }

        public void Capture(SaveData save)
        {
            save.shelf = IdsOf(_isFound);
            save.goldenShelf = IdsOf(_isGolden);
            save.shelfWaiting = IdsOf(_isWaiting);
            save.goldenWaiting = IdsOf(_isGoldenWaiting);
        }

        /// <summary>Puts the toy that waits for this place onto the shelf.</summary>
        public void Put(int place)
        {
            if (!IsWaiting(place))
                return;

            Waiting--;
            bool wasFound = _isFound[place];
            if (!wasFound)
                Found++;
            _isFound[place] = true;
            _isWaiting[place] = false;
            if (_isGoldenWaiting[place])
            {
                _isGoldenWaiting[place] = false;
                _isGolden[place] = true;
                Golden++;
            }

            int set = _config.SetOf(place);
            bool isSetNew = !wasFound && set < _config.Sets.Count && IsSetDone(set);
            Apply();
            Vector3 from = _player != null ? _player.position + Vector3.up * 1.3f : transform.position;
            GameEvents.RaiseToyShelved(place, from);
            if (isSetNew)
                GameEvents.RaiseShelfSetCompleted(set);
        }

        private void OnEnable()
        {
            GameEvents.GoldenToyFound += OnGoldenToyFound;
            GameEvents.GiftOpened += OnGiftOpened;
        }

        private void OnDisable()
        {
            GameEvents.GoldenToyFound -= OnGoldenToyFound;
            GameEvents.GiftOpened -= OnGiftOpened;
        }

        // GiftOpened for the same box follows at once.
        private void OnGoldenToyFound(GiftBox box) => _goldenBox = box;

        private void OnGiftOpened(GiftBox box, ToyType toy, double value)
        {
            bool isGolden = box == _goldenBox;
            _goldenBox = null;
            int place = _config.IndexOf(toy);
            if (place < 0)
                return;

            bool isNew = !_isFound[place] && !_isWaiting[place];
            bool isNewGolden = isGolden && !_isGolden[place] && !_isGoldenWaiting[place];
            if (!isNew && !isNewGolden)
                return;

            if (!IsWaiting(place))
                Waiting++;
            _isWaiting[place] |= !_isFound[place];
            _isGoldenWaiting[place] |= isNewGolden;
            GameEvents.RaiseToyFound(place, isNewGolden);
        }

        private void Apply()
        {
            _setChanges.Clear();
            SetsDone = 0;
            for (int set = 0; set < _config.Sets.Count; set++)
            {
                if (!IsSetDone(set))
                    continue;

                SetsDone++;
                BoostChange[] changes = _config.Sets[set].Changes;
                if (changes != null)
                    _setChanges.AddRange(changes);
            }

            _boosts.SetShelf(1f + Bonus, _setChanges);
        }

        private void Load(string[] ids, bool[] places)
        {
            if (ids == null)
                return;

            foreach (string id in ids)
            {
                for (int i = 0; i < places.Length; i++)
                    places[i] |= _config.Toys[i].Id == id;
            }
        }

        private string[] IdsOf(bool[] places)
        {
            var ids = new List<string>();
            for (int i = 0; i < places.Length; i++)
            {
                if (places[i])
                    ids.Add(_config.Toys[i].Id);
            }

            return ids.ToArray();
        }
    }
}
