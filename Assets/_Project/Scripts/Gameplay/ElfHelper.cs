using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// A helper that climbs the pile, opens boxes and throws their toys straight into the grinder. It
    /// keeps its distance from the player and leaves special boxes alone.
    /// </summary>
    public sealed class ElfHelper : MonoBehaviour
    {
        private const float TurnSpeed = 720f;

        [SerializeField] private ElfConfig _config;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private GiftPile _pile;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private ToyGrinder _grinder;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private Transform _player;
        [SerializeField, Tooltip("Where it starts, hidden behind the door.")]
        private Vector3 _entryStart = new Vector3(0f, 0f, 15.8f);
        [SerializeField, Tooltip("Where it has come through under the door.")]
        private Vector3 _entryEnd = new Vector3(0f, 0f, 13.6f);

        private GameStats _stats;
        private int _number;
        private float _untilNextBox;
        private float _arrivalTime;
        private float _speed;
        private float _untilStroke;
        private PileCell _target;
        private Vector3 _targetPosition;
        private GiftBox _box;

        public ElfState State { get; private set; }

        private float SecondsPerBox => _stats.Get(StatId.ElfSeconds);
        private bool IsHired => SecondsPerBox > 0f && _number < _stats.GetInt(StatId.ElfCount);

        /// <summary>Called by GameBootstrap. The number says as which elf it comes.</summary>
        public void Initialize(GameStats stats, int number)
        {
            _stats = stats;
            _number = number;
        }

        private void OnEnable() => GameEvents.GiftOpened += OnGiftOpened;

        private void OnDisable() => GameEvents.GiftOpened -= OnGiftOpened;

        private void Update()
        {
            _untilNextBox -= Time.deltaTime;
            switch (State)
            {
                case ElfState.Away:
                    if (IsHired)
                        Come();
                    break;
                case ElfState.Arriving:
                    Arrive();
                    break;
                case ElfState.Idle:
                    StayOnGround();
                    if (_untilNextBox <= 0f && _grinder.HasRoom)
                        ChooseBox();
                    break;
                case ElfState.Walking:
                    Walk();
                    break;
                case ElfState.Opening:
                    StayOnGround();
                    TurnTo(_targetPosition - transform.position);
                    Open();
                    break;
            }
        }

        private void Come()
        {
            State = ElfState.Arriving;
            _arrivalTime = -_number * _config.ArrivalGap;
            _untilNextBox = 0f;
            transform.SetPositionAndRotation(_entryStart, Quaternion.LookRotation(_entryEnd - _entryStart));
        }

        private void Arrive()
        {
            _arrivalTime += Time.deltaTime;
            float t = Mathf.Clamp01(_arrivalTime / _config.ArrivalDuration);
            transform.position = Vector3.Lerp(_entryStart, _entryEnd, t);
            if (t >= 1f)
                State = ElfState.Idle;
        }

        private void ChooseBox()
        {
            _target = _pile.FindCellForHelper(transform.position, _config.PlayerSpace, _config.Tries);
            if (!_target.IsValid)
                return;

            _targetPosition = _pile.PositionOf(_target);
            _untilNextBox = SecondsPerBox;
            float distance = Flat(StandingPoint() - transform.position).magnitude;
            _speed = Mathf.Clamp(distance / (SecondsPerBox * _config.WalkShare), _config.WalkSpeed, _config.MaxSpeed);
            State = ElfState.Walking;
        }

        private void Walk()
        {
            Vector3 way = Flat(StandingPoint() - transform.position);
            float step = _speed * Time.deltaTime;
            bool arrived = way.magnitude <= step;
            transform.position += arrived ? way : way.normalized * step;
            StayOnGround();

            TurnTo(way);
            if (arrived)
                TakeBox();
        }

        /// <summary>Somebody may have changed the column on the way, so it takes what is there now.</summary>
        private void TakeBox()
        {
            _target = _pile.HelperCell(_target.Column);
            if (!_target.IsValid)
            {
                _untilNextBox = 0f;
                State = ElfState.Idle;
                return;
            }

            _box = _pile.Take(_target);
            _box.Prepare(_config.StrokePower, false);
            _targetPosition = _box.transform.position;
            _untilStroke = _config.StrokeSeconds;
            State = ElfState.Opening;
        }

        private void Open()
        {
            _untilStroke -= Time.deltaTime;
            if (_untilStroke > 0f)
                return;

            _untilStroke += _config.StrokeSeconds;
            _box.Stroke();
            if (!_box.IsOpened)
                return;

            _box = null;
            State = ElfState.Idle;
        }

        // A toy is never lost: the machine takes it even if it has filled up in the meantime.
        private void OnGiftOpened(GiftBox box, ToyType toy, double value)
        {
            if (box == _box)
                _grinder.Throw(toy, value, box.Center);
        }

        /// <summary>On the outer side of the box, where the player can see the elf at work.</summary>
        private Vector3 StandingPoint()
        {
            Vector3 outwards = Flat(_targetPosition - _pile.transform.position).normalized;
            return _targetPosition + outwards * _config.StandDistance;
        }

        private void StayOnGround()
        {
            Vector3 position = transform.position;
            position.y = Mathf.MoveTowards(position.y, _pile.GroundAt(position), _config.ClimbSpeed * Time.deltaTime);
            transform.position = position;
        }

        private void TurnTo(Vector3 direction)
        {
            direction = Flat(direction);
            if (direction.sqrMagnitude < 0.0001f)
                return;

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, Quaternion.LookRotation(direction), TurnSpeed * Time.deltaTime);
        }

        private static Vector3 Flat(Vector3 vector) => new Vector3(vector.x, 0f, vector.z);
    }
}
