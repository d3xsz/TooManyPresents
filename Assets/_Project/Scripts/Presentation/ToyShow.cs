using System.Collections.Generic;
using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// Draws every toy that is not in a box: rising out of the held box, jumping into the bag and flying
    /// into the grinder. The toys are drawn directly, so there are no objects to create or pool.
    /// </summary>
    public sealed class ToyShow : MonoBehaviour
    {
        private struct Flight
        {
            public ToyType Toy;
            public Vector3 From;
            public float Size;
            public float Time;
            public bool IsToBag;
        }

        [SerializeField] private GiftHands _hands;
        [SerializeField, Tooltip("Where a held box stands.")]
        private Transform _anchor;
        [SerializeField, Tooltip("Where toys vanish into the bag, at the edge of the view.")]
        private Transform _bag;
        [SerializeField, Tooltip("The opening of the grinder; set on the instance in the scene.")]
        private Transform _grinderMouth;

        [Header("In the hands")]
        [SerializeField] private float _heldSize = 0.125f;
        [SerializeField] private float _riseSeconds = 0.25f;
        [SerializeField] private Vector3 _restOffset = new Vector3(0f, 0.115f, -0.06f);
        [SerializeField] private float _turnSpeed = 110f;

        [Header("Flying")]
        [SerializeField] private float _bagSeconds = 0.28f;
        [SerializeField] private float _throwSeconds = 0.55f;
        [SerializeField] private float _throwHeight = 1.4f;
        [SerializeField, Tooltip("Longest side of a toy in the hall in metres.")]
        private float _hallSize = 0.32f;
        [SerializeField] private float _spin = 540f;

        private readonly List<Flight> _flights = new List<Flight>(64);
        private float _shown;

        public int FlightCount => _flights.Count;

        private void OnEnable()
        {
            GameEvents.ToyCollected += OnToyCollected;
            GameEvents.ToyThrown += OnToyThrown;
            GameEvents.HandsChanged += OnHandsChanged;
        }

        private void OnDisable()
        {
            GameEvents.ToyCollected -= OnToyCollected;
            GameEvents.ToyThrown -= OnToyThrown;
            GameEvents.HandsChanged -= OnHandsChanged;
        }

        private void OnHandsChanged(HandsState state)
        {
            if (state == HandsState.ShowingToy)
                _shown = 0f;
        }

        // A flight into the bag is measured from the camera, so it does not fall behind a running player.
        private void OnToyCollected(ToyType toy, double value) => _flights.Add(new Flight
        {
            Toy = toy,
            From = _anchor.localPosition + _restOffset,
            Size = _heldSize,
            IsToBag = true
        });

        private void OnToyThrown(ToyType toy, Vector3 from) => _flights.Add(new Flight
        {
            Toy = toy,
            From = from,
            Size = _hallSize
        });

        // After the player has moved and turned.
        private void LateUpdate()
        {
            if (_hands.State == HandsState.ShowingToy && _hands.Toy != null)
                DrawHeld(_hands.Toy);

            for (int i = _flights.Count - 1; i >= 0; i--)
            {
                Flight flight = _flights[i];
                flight.Time += Time.deltaTime / (flight.IsToBag ? _bagSeconds : _throwSeconds);
                _flights[i] = flight;
                if (flight.Time >= 1f)
                    _flights.RemoveAt(i);
                else if (flight.IsToBag)
                    DrawToBag(flight);
                else
                    DrawToGrinder(flight);
            }
        }

        private void DrawHeld(ToyType toy)
        {
            _shown = Mathf.Min(1f, _shown + Time.deltaTime / _riseSeconds);
            float eased = Ease.OutBack(_shown);
            Vector3 position = _anchor.TransformPoint(Vector3.LerpUnclamped(Vector3.zero, _restOffset, eased));
            Quaternion turn = _anchor.rotation * Quaternion.Euler(0f, 160f + Time.time * _turnSpeed % 360f, 0f);
            DrawToy(toy, position, turn, _heldSize * Mathf.Max(0.05f, eased));
        }

        private void DrawToBag(in Flight flight)
        {
            float t = flight.Time * flight.Time;
            Transform head = _anchor.parent;
            Vector3 position = Vector3.Lerp(flight.From, _bag.localPosition, t);
            position.y += Mathf.Sin(flight.Time * Mathf.PI) * 0.04f;
            Quaternion turn = head.rotation * Quaternion.Euler(0f, 160f, -flight.Time * 200f);
            DrawToy(flight.Toy, head.TransformPoint(position), turn, flight.Size * (1f - 0.6f * t));
        }

        private void DrawToGrinder(in Flight flight)
        {
            float t = flight.Time;
            Vector3 position = Vector3.Lerp(flight.From, _grinderMouth.position, t);
            position.y += Mathf.Sin(t * Mathf.PI) * _throwHeight;

            // It leaves the hands small, because it is close to the eye there.
            float size = flight.Size * Mathf.Clamp01(0.3f + t * 3f);
            DrawToy(flight.Toy, position, Quaternion.Euler(t * _spin, t * _spin * 0.7f, 0f), size);
        }

        private void DrawToy(ToyType toy, Vector3 position, Quaternion rotation, float size)
        {
            Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, Vector3.one * size);
            for (int i = 0; i < toy.Materials.Length; i++)
                Graphics.RenderMesh(new RenderParams(toy.Materials[i]) { receiveShadows = false }, toy.Mesh, i, matrix);
        }
    }
}
