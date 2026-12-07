using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The sweeper elf: once hired it gathers the paper balls on the floor and burns them in the fireplace.
    /// It waits in front of the fireplace, where it is placed in the scene.
    /// </summary>
    public sealed class TrashElf : MonoBehaviour
    {
        private const float TurnSpeed = 720f;
        private const float ReachDistance = 0.45f;

        [SerializeField] private TrashConfig _config;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private PaperTrash _trash;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private Stove _stove;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private GiftPile _pile;

        private GameStats _stats;
        private Vector3 _home;
        private Quaternion _homeTurn;
        private TrashHeap _target;
        private bool _isGoingHome;
        private int _carried;
        private float _timer;

        public ElfState State { get; private set; }
        public int Carried => _carried;
        public int MostCarried => _config.SweeperCarry;

        private float Speed => _stats.Get(StatId.SweeperSpeed);

        /// <summary>Called by GameBootstrap.</summary>
        public void Initialize(GameStats stats)
        {
            _stats = stats;
            _home = transform.position;
            _homeTurn = transform.rotation;
        }

        private void Update()
        {
            if (_stats == null)
                return;

            switch (State)
            {
                case ElfState.Away:
                    if (Speed > 0f)
                    {
                        State = ElfState.Arriving;
                        _timer = _config.SweeperArriveSeconds;
                    }
                    break;
                case ElfState.Arriving:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                        State = ElfState.Idle;
                    break;
                case ElfState.Idle:
                    ChooseWork();
                    break;
                case ElfState.Walking:
                    Walk();
                    break;
                case ElfState.Opening:
                    Work();
                    break;
            }
        }

        private void ChooseWork()
        {
            _target = Nearest();
            if (_target != null && _carried < _config.SweeperCarry)
            {
                _isGoingHome = false;
                State = ElfState.Walking;
            }
            else if (_carried > 0 || Flat(_home - transform.position).sqrMagnitude > ReachDistance * ReachDistance)
            {
                _isGoingHome = true;
                State = ElfState.Walking;
            }
            else
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, _homeTurn, TurnSpeed * Time.deltaTime);
            }
        }

        private void Walk()
        {
            if (!_isGoingHome && (_target == null || _target.Paper == 0))
            {
                State = ElfState.Idle;
                return;
            }

            Vector3 goal = _isGoingHome ? _home : _target.Place;
            Vector3 way = Flat(goal - transform.position);
            float step = _config.SweeperSpeed * Speed * Time.deltaTime;
            float stop = _isGoingHome ? 0f : ReachDistance;
            bool arrived = way.magnitude - stop <= step;
            Vector3 heading = arrived ? way.normalized : Around(way.normalized, goal);
            transform.position += arrived ? way - way.normalized * stop : heading * step;
            way = heading;
            Vector3 position = transform.position;
            position.y = Mathf.MoveTowards(position.y, _pile.GroundAt(position), _config.SweeperClimbSpeed * Time.deltaTime);
            transform.position = position;
            if (way.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(way), TurnSpeed * Time.deltaTime);

            if (!arrived)
                return;

            State = ElfState.Opening;
            _timer = (_isGoingHome ? _config.SweeperBurnSeconds : _config.SweeperPickSeconds) / Speed;
        }

        private void Work()
        {
            _timer -= Time.deltaTime;
            if (_timer > 0f)
                return;

            if (_isGoingHome)
            {
                if (_carried > 0)
                    _stove.Burn(_carried, transform.position + Vector3.up * _config.SweeperThrowHeight);
                _carried = 0;
            }
            else if (_target != null)
            {
                _carried += _trash.Pick(_target, _config.SweeperCarry - _carried);
            }

            State = ElfState.Idle;
        }

        /// <summary>It walks around the pile instead of over it, unless the paper lies up on the pile.</summary>
        private Vector3 Around(Vector3 heading, Vector3 goal)
        {
            Vector3 position = transform.position;
            float ground = _pile.GroundAt(position);
            if (_pile.GroundAt(goal) > ground + _config.SweeperStepHeight ||
                _pile.GroundAt(position + heading * _config.SweeperLookAhead) <= ground + _config.SweeperStepHeight)
                return heading;

            Vector3 outward = Flat(position - _pile.transform.position).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, outward);
            return Vector3.Dot(side, heading) >= 0f ? side : -side;
        }

        private TrashHeap Nearest()
        {
            TrashHeap nearest = null;
            float best = float.MaxValue;
            Vector3 position = transform.position;
            var heaps = _trash.Heaps;
            for (int i = 0; i < heaps.Count; i++)
            {
                TrashHeap heap = heaps[i];
                if (heap.Paper == 0)
                    continue;

                float distance = Flat(heap.Place - position).sqrMagnitude;
                if (distance < best)
                {
                    best = distance;
                    nearest = heap;
                }
            }

            return nearest;
        }

        private static Vector3 Flat(Vector3 vector) => new Vector3(vector.x, 0f, vector.z);
    }
}
