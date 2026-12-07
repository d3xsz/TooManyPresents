using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Lets the model of an event target flutter or hop on its way and shrink with every hit.</summary>
    public sealed class EventTargetView : MonoBehaviour
    {
        [SerializeField] private EventTarget _target;
        [SerializeField] private Transform _model;
        [SerializeField, Tooltip("Degrees it leans from side to side while it moves.")]
        private float _lean = 14f;
        [SerializeField, Tooltip("Metres it hops while it moves.")]
        private float _hop;
        [SerializeField] private float _speed = 7f;
        [SerializeField, Tooltip("Degrees per second.")]
        private float _spin;
        [SerializeField, Range(0f, 1f), Tooltip("How much smaller it is before the last hit.")]
        private float _shrink = 0.35f;
        [SerializeField, Min(0.01f)] private float _appearSeconds = 0.4f;
        [SerializeField, Tooltip("Degrees per second while it dives into the pile.")]
        private float _tumbleSpeed = 900f;

        private float _age;
        private float _punch = 1f;

        private void OnEnable()
        {
            GameEvents.EventTargetHit += OnHit;
            _age = 0f;
            _punch = 1f;
        }

        private void OnDisable() => GameEvents.EventTargetHit -= OnHit;

        private void OnHit(EventTarget target)
        {
            if (target == _target)
                _punch = 0f;
        }

        private void Update()
        {
            _age += Time.deltaTime;
            _punch = Mathf.Min(1f, _punch + Time.deltaTime / 0.3f);
            float step = _target.IsMoving ? Mathf.Sin(_age * _speed) : 0f;
            int hits = _target.Event.Hits;
            float damage = hits > 1 ? 1f - (_target.HitsLeft - 1f) / (hits - 1f) : 0f;
            float size = Ease.OutBack(Mathf.Clamp01(_age / _appearSeconds)) * (1f - damage * _shrink) * (1f + Ease.Wobble(_punch, 1f) * 0.2f);
            _model.localPosition = Vector3.up * (Mathf.Abs(step) * _hop);
            // It tumbles on its way into the pile.
            float tumble = _target.IsDiving ? _age * _tumbleSpeed % 360f : 0f;
            _model.localRotation = Quaternion.Euler(tumble, _age * _spin % 360f, step * _lean);
            _model.localScale = Vector3.one * Mathf.Max(0.01f, size);
        }
    }
}
