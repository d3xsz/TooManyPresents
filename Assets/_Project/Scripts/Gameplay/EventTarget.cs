using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>Something to catch or to break during a floor event. It moves by itself around the pile.</summary>
    public sealed class EventTarget : MonoBehaviour, IOpenable
    {
        private const float StartHeight = 9f;
        private const float BobMetres = 0.18f;

        [SerializeField] private Collider _collider;

        private FloorEventDefinition _event;
        private Vector2 _orbit;
        private Vector3 _center;
        private Collider _player;
        private float _angle;
        private float _direction;
        private float _height;
        private float _age;
        private float _untilTurn;
        private Vector3 _diveFrom;
        private Vector3 _diveTo;
        private float _dive = -1f;

        public int HitsLeft { get; private set; }
        public FloorEventDefinition Event => _event;
        public Vector3 Center => _collider.bounds.center;

        /// <summary>False for one that stands or has reached the floor.</summary>
        public bool IsMoving { get; private set; }
        public bool CanOpen => HitsLeft > 0 && !IsDiving;

        /// <summary>Caught and on its way into the pile.</summary>
        public bool IsDiving => _dive >= 0f;

        /// <summary>Flies in an arc to the given point and lands there; it is gone after that.</summary>
        public void Dive(Vector3 to)
        {
            _diveFrom = transform.position;
            _diveTo = to;
            _dive = 0f;
            IsMoving = true;
        }

        /// <summary>Takes it away at once, unless it is diving: that one finishes its dive.</summary>
        public void Hide()
        {
            if (!IsDiving)
                gameObject.SetActive(false);
        }

        /// <summary>Called when the scene starts; the player can walk through it.</summary>
        public void Initialize(Collider player)
        {
            _player = player;
            gameObject.SetActive(false);
        }

        /// <summary>Starts at its own place around the pile; the share is from 0 to 1.</summary>
        public void Launch(FloorEventDefinition definition, Vector3 center, Vector2 pile, float share)
        {
            _event = definition;
            _center = center;
            _orbit = pile + Vector2.one * Random.Range(definition.Distance.x, definition.Distance.y);
            _angle = share * 2f * Mathf.PI;
            _direction = Random.value < 0.5f ? -1f : 1f;
            _height = Random.Range(definition.Height.x, definition.Height.y);
            _age = 0f;
            _untilTurn = Random.Range(2f, 5f);
            _dive = -1f;
            HitsLeft = definition.Hits;
            gameObject.SetActive(true);

            // Switching a collider off forgets which ones it ignores.
            Physics.IgnoreCollision(_player, _collider);
            Move(0f);
        }

        public void Open()
        {
            if (!CanOpen)
                return;

            HitsLeft--;
            GameEvents.RaiseEventTargetHit(this);

            // Nobody sent it anywhere: it simply goes.
            if (HitsLeft == 0 && !IsDiving)
                gameObject.SetActive(false);
        }

        private void Update()
        {
            if (IsDiving)
                Fall(Time.deltaTime);
            else
                Move(Time.deltaTime);
        }

        // Up a little first, then down hard, like something thrown.
        private void Fall(float deltaTime)
        {
            _dive = Mathf.Min(1f, _dive + deltaTime / _event.DiveSeconds);
            float t = _dive * _dive;
            Vector3 position = Vector3.Lerp(_diveFrom, _diveTo, t);
            position.y += Mathf.Sin(_dive * Mathf.PI) * 1.2f * (1f - t);
            Vector3 way = position - transform.position;
            transform.position = position;
            if (way.sqrMagnitude > 0.000001f)
                transform.rotation = Quaternion.LookRotation(way);
            if (_dive < 1f)
                return;

            _dive = -1f;
            gameObject.SetActive(false);
            GameEvents.RaiseEventTargetLanded(this, _diveTo);
        }

        private void Move(float deltaTime)
        {
            _age += deltaTime;
            TargetPath path = _event.Path;
            Vector3 old = transform.position;
            float y = _height;
            IsMoving = path == TargetPath.Fly || path == TargetPath.Run;
            if (IsMoving)
            {
                _untilTurn -= deltaTime;
                if (path == TargetPath.Run && _untilTurn <= 0f)
                {
                    _direction = -_direction;
                    _untilTurn = Random.Range(2f, 5f);
                }

                _angle += _direction * _event.Speed * deltaTime / Mathf.Max(_orbit.x, _orbit.y);
            }

            if (path == TargetPath.Fly)
                y += Mathf.Sin(_age * 2.3f + _angle) * BobMetres;
            if (path == TargetPath.Fall)
            {
                y = Mathf.Max(_height, StartHeight - _age * _event.Speed);
                IsMoving = y > _height;
            }

            transform.position = _center + new Vector3(Mathf.Sin(_angle) * _orbit.x, y, Mathf.Cos(_angle) * _orbit.y);
            Vector3 way = transform.position - old;
            way.y = 0f;
            if (path == TargetPath.Stand || path == TargetPath.Fall)
                transform.rotation = Quaternion.LookRotation(new Vector3(Mathf.Sin(_angle), 0f, Mathf.Cos(_angle)));
            else if (deltaTime > 0f && way.sqrMagnitude > 0.000001f)
                transform.rotation = Quaternion.LookRotation(way);
        }
    }
}
