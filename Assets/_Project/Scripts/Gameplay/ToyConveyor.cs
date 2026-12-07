using Noel.Core;
using System.Collections.Generic;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The belt beside the grinder: with the upgrade it empties the bag into the grinder, in bundles at the rate of
    /// ConveyorRate. It starts once the bag is full and runs until the bag is empty, so the loads stay big.
    /// Toys on the belt are saved as loaded in the grinder.
    /// </summary>
    public sealed class ToyConveyor : MonoBehaviour
    {
        public struct Ride
        {
            public ToyType Toy;
            public int Count;
            public double Value;
            public float Time;
        }

        [SerializeField] private GrinderConfig _config;
        [SerializeField, Tooltip("Where the toys leave the belt.")]
        private Transform _end;

        private readonly List<Ride> _rides = new List<Ride>(32);
        private GameStats _stats;
        private ToyBag _bag;
        private ToyGrinder _grinder;
        private float _untilNext;
        private float _owed;
        private int _onBelt;
        private bool _isEmptying;

        public int RideCount => _rides.Count;
        public bool IsRunning => _stats != null && _stats.Get(StatId.ConveyorRate) > 0f;

        public Ride GetRide(int index) => _rides[index];

        /// <summary>Called by GameBootstrap.</summary>
        public void Initialize(GameStats stats, ToyBag bag, ToyGrinder grinder)
        {
            _stats = stats;
            _bag = bag;
            _grinder = grinder;
        }

        /// <summary>Called after the grinder's own capture.</summary>
        public void Capture(SaveData save)
        {
            for (int i = 0; i < _rides.Count; i++)
            {
                save.grinderToys += _rides[i].Count;
                save.grinderValue += _rides[i].Value;
            }
        }

        private void Update()
        {
            if (_stats == null)
                return;

            for (int i = _rides.Count - 1; i >= 0; i--)
            {
                Ride ride = _rides[i];
                ride.Time += Time.deltaTime / _config.ConveyorRideSeconds;
                if (ride.Time < 1f)
                {
                    _rides[i] = ride;
                    continue;
                }

                _rides.RemoveAt(i);
                _onBelt -= ride.Count;
                _grinder.Load(ride.Toy, ride.Count, ride.Value, _end.position);
            }

            float rate = _stats.Get(StatId.ConveyorRate);
            int room = _grinder.Capacity - _grinder.Loaded - _onBelt;
            if (rate <= 0f || _bag.Count == 0)
            {
                _isEmptying = false;
                _owed = 0f;
                return;
            }

            // A busy grinder that is full makes the belt wait.
            _isEmptying |= _bag.Count >= _bag.Capacity;
            if (!_isEmptying || room <= 0)
                return;

            _isEmptying = true;
            _untilNext -= Time.deltaTime;
            if (_untilNext > 0f)
                return;

            float gap = 1f / _config.ConveyorBundlesPerSecond;
            _untilNext += gap;
            _owed += rate * gap;
            int count = Mathf.Min((int)_owed, room);
            if (count <= 0)
                return;

            _owed -= count;
            var bundle = new Ride();
            for (int i = 0; i < count && _bag.TryTake(out ToyType toy, out double value); i++)
            {
                bundle.Toy ??= toy;
                bundle.Count++;
                bundle.Value += value;
            }

            _onBelt += bundle.Count;
            _rides.Add(bundle);
        }
    }
}
