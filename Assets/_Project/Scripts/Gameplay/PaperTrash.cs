using System.Collections.Generic;
using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The paper of the gifts opened by hand falls to the floor in heaps. The player collects it into the sack
    /// and empties the sack into the stove. Much paper on the floor slows walking down.
    /// </summary>
    public sealed class PaperTrash : MonoBehaviour
    {
        [SerializeField] private TrashConfig _config;
        [SerializeField] private TrashHeap _heapPrefab;

        [Header("Set on the instance in the scene")]
        [SerializeField] private Transform _player;
        [SerializeField] private Collider _playerCollider;

        private TrashHeap[] _heaps;
        private BoostSystem _boosts;
        private GameStats _stats;
        private float _walkFactor = 1f;
        private bool _isMessy;
        private float _nextCollect;

        public TrashConfig Config => _config;
        public int OnFloor { get; private set; }
        public int InSack { get; private set; }
        public int Capacity => Mathf.RoundToInt(_stats.Get(StatId.SackCapacity));
        public bool IsSackFull => InSack >= Capacity;
        public IReadOnlyList<TrashHeap> Heaps => _heaps;

        /// <summary>Called by GameBootstrap once the boosts are ready; save is null for a new game.</summary>
        public void Initialize(SaveData save, BoostSystem boosts, GameStats stats)
        {
            _stats = stats;
            _boosts = boosts;
            _heaps = new TrashHeap[_config.MaxHeaps];
            for (int i = 0; i < _heaps.Length; i++)
            {
                _heaps[i] = Instantiate(_heapPrefab, transform);
                _heaps[i].name = "Heap_" + i;
                _heaps[i].Initialize(this, _playerCollider);
            }

            if (save == null)
                return;

            InSack = Mathf.Min(save.sack, Capacity);
            for (int i = 0; i < save.trash.Length && i < _heaps.Length; i++)
            {
                TrashSave saved = save.trash[i];
                _heaps[i].MoveTo(new Vector3(saved.x, saved.y, saved.z), i * 47f);
                _heaps[i].Set(saved.paper);
                OnFloor += saved.paper;
            }

            UpdateMess();
        }

        public void Capture(SaveData save)
        {
            var trash = new List<TrashSave>();
            foreach (TrashHeap heap in _heaps)
            {
                if (heap.Paper <= 0)
                    continue;

                Vector3 place = heap.Place;
                trash.Add(new TrashSave { x = place.x, y = place.y, z = place.z, paper = heap.Paper });
            }

            save.trash = trash.ToArray();
            save.sack = InSack;
        }

        public void Publish()
        {
            // Upgrades may come before the trash is ready.
            if (_stats != null)
                GameEvents.RaiseTrashChanged(OnFloor, InSack, Capacity);
        }

        /// <summary>Puts as much of the ball into the sack as fits.</summary>
        public void Collect(TrashHeap heap)
        {
            if (Time.time < _nextCollect)
                return;

            _nextCollect = Time.time + _config.CollectSeconds;
            if (!Take(heap))
            {
                GameEvents.RaiseSackRefused();
                return;
            }

            // The paper magnet brings the balls around it too.
            float sweep = _stats.Get(StatId.TrashSweep);
            if (sweep > 0f)
            {
                Vector3 center = heap.Place;
                foreach (TrashHeap other in _heaps)
                {
                    if (other.Paper > 0 && (other.Place - center).sqrMagnitude <= sweep * sweep && !Take(other))
                        break;
                }
            }

            UpdateMess();
            Publish();
        }

        private bool Take(TrashHeap heap)
        {
            int paper = Mathf.Min(heap.Paper, Capacity - InSack);
            if (paper <= 0)
                return false;

            heap.Set(heap.Paper - paper);
            InSack += paper;
            OnFloor -= paper;
            GameEvents.RaiseTrashCollected(heap.Place, paper);
            return true;
        }

        /// <summary>The sweeper elf takes up to most paper of a ball, without the sack.</summary>
        public int Pick(TrashHeap heap, int most)
        {
            int paper = Mathf.Min(heap.Paper, most);
            if (paper <= 0)
                return 0;

            heap.Set(heap.Paper - paper);
            OnFloor -= paper;
            UpdateMess();
            Publish();
            return paper;
        }

        /// <summary>Empties the sack and tells how much paper was in it.</summary>
        public int EmptySack()
        {
            int paper = InSack;
            InSack = 0;
            if (paper > 0)
                Publish();
            return paper;
        }

        /// <summary>Drops paper as if a gift had been opened there: a ball for every paper.</summary>
        public void Drop(Vector3 place, int paper)
        {
            float floor = _player.position.y;
            while (paper > 0)
            {
                Vector2 shift = Random.insideUnitCircle * _config.Scatter;
                var landing = new Vector3(place.x + shift.x, floor, place.z + shift.y);
                TrashHeap heap = FindHeap(landing);
                int added = Mathf.Max(1, Mathf.Min(paper, _config.HeapSize - heap.Paper));
                if (heap.Paper == 0)
                    heap.MoveTo(landing, Random.Range(0f, 360f));

                heap.Set(heap.Paper + added);
                OnFloor += added;
                paper -= added;
            }

            UpdateMess();
            Publish();
        }

        private void OnEnable()
        {
            GameEvents.GiftOpened += OnGiftOpened;
            GameEvents.StatsChanged += Publish;
        }

        private void OnDisable()
        {
            GameEvents.GiftOpened -= OnGiftOpened;
            GameEvents.StatsChanged -= Publish;
        }

        private void OnGiftOpened(GiftBox box, ToyType toy, double value)
        {
            if (box.IsHeld)
                Drop(box.BurstPoint, _config.PaperPerGift);
        }

        // A free ball, otherwise the nearest one with room, otherwise the nearest one.
        private TrashHeap FindHeap(Vector3 place)
        {
            TrashHeap nearest = null, nearestWithRoom = null;
            float nearestDistance = float.MaxValue, roomDistance = float.MaxValue;
            foreach (TrashHeap heap in _heaps)
            {
                if (heap.Paper == 0)
                    return heap;

                float distance = (heap.Place - place).sqrMagnitude;
                if (heap.Paper < _config.HeapSize && distance < roomDistance)
                {
                    roomDistance = distance;
                    nearestWithRoom = heap;
                }

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = heap;
                }
            }

            return nearestWithRoom != null ? nearestWithRoom : nearest;
        }

        private void UpdateMess()
        {
            float factor = _config.WalkFactor(OnFloor);
            if (Mathf.Abs(factor - _walkFactor) > 0.005f || factor == 1f && _walkFactor != 1f)
            {
                _walkFactor = factor;
                _boosts.SetWalkFactor(factor);
            }

            bool isMessy = _config.IsMessy(OnFloor);
            if (isMessy == _isMessy)
                return;

            _isMessy = isMessy;
            GameEvents.RaiseTrashMessChanged(isMessy);
        }
    }
}
