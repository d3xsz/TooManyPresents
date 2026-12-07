using System.Collections.Generic;
using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// Balls of paper that fly into the sack one after the other, each a little higher in pitch, and out of the
    /// sack into the fire, where every one makes the flames jump.
    /// </summary>
    public sealed class TrashFeedback : MonoBehaviour
    {
        private struct Flight
        {
            public Vector3 From;
            public float Time;
            public float Seconds;
            public int Look;
            public bool IsToFire;
            public bool IsFromSack;
        }

        [Header("Set on the instance in the scene")]
        [SerializeField] private Transform _eye;
        [SerializeField] private Transform _fire;
        [SerializeField] private StoveView _stove;

        [Header("Looks")]
        [SerializeField] private Mesh[] _meshes;
        [SerializeField] private Material[] _materials;

        [Header("Picking up")]
        [SerializeField] private ParticleSystem _scraps;
        [SerializeField] private int _scrapsPerPaper = 6;
        [SerializeField] private float _collectSeconds = 0.28f;
        [SerializeField, Tooltip("Where the sack is, seen from the eye.")]
        private Vector3 _sackPoint = new Vector3(0.25f, -0.45f, 0.35f);
        [SerializeField] private AudioSource[] _pops;
        [SerializeField, Tooltip("A soft rustle of paper into the sack; one of them, at a slightly random pitch.")]
        private AudioClip[] _crumpleClips;
        [SerializeField] private float _crumpleVolume = 0.8f;
        [SerializeField] private AudioClip _refuseClip;
        [SerializeField, Tooltip("Semitones a streak of picks rises at most, half a semitone a pick.")]
        private float _mostRise = 3f;
        [SerializeField, Tooltip("Without a pick for this long the notes start from below again.")]
        private float _streakPause = 0.9f;

        [Header("Throwing into the fire")]
        [SerializeField] private float _throwSeconds = 0.45f;
        [SerializeField] private float _throwGap = 0.05f;
        [SerializeField, Min(1)] private int _mostThrown = 24;
        [SerializeField] private float _throwHeight = 0.9f;

        private readonly List<Flight> _flights = new List<Flight>(64);
        private int _streak;
        private float _lastPick = -10f;
        private int _nextPop;
        private int _landed;

        private void OnEnable()
        {
            GameEvents.TrashCollected += OnTrashCollected;
            GameEvents.SackRefused += OnSackRefused;
            GameEvents.StoveFed += OnStoveFed;
        }

        private void OnDisable()
        {
            GameEvents.TrashCollected -= OnTrashCollected;
            GameEvents.SackRefused -= OnSackRefused;
            GameEvents.StoveFed -= OnStoveFed;
        }

        private void OnTrashCollected(Vector3 place, int paper)
        {
            _scraps.transform.position = place + Vector3.up * 0.12f;
            _scraps.Emit(6 + paper * _scrapsPerPaper);
            _flights.Add(new Flight { From = place + Vector3.up * 0.1f, Seconds = _collectSeconds, Look = Random.Range(0, _meshes.Length) });

            _streak = Time.time - _lastPick > _streakPause ? 0 : _streak + 1;
            _lastPick = Time.time;
            AudioSource pop = _pops[_nextPop];
            _nextPop = (_nextPop + 1) % _pops.Length;
            pop.pitch = Random.Range(0.94f, 1.06f) * Mathf.Pow(2f, Mathf.Min(_streak * 0.5f, _mostRise) / 12f);
            pop.PlayOneShot(_crumpleClips[Random.Range(0, _crumpleClips.Length)], _crumpleVolume);
        }

        private void OnSackRefused()
        {
            AudioSource pop = _pops[0];
            pop.pitch = 1f;
            pop.PlayOneShot(_refuseClip);
        }

        private void OnStoveFed(int paper, bool byPlayer, Vector3 from)
        {
            int thrown = Mathf.Min(paper, _mostThrown);
            _landed = 0;
            for (int i = 0; i < thrown; i++)
            {
                // Each one starts a little later, so they leave the sack in a stream.
                _flights.Add(new Flight { From = from, Time = -i * _throwGap / _throwSeconds, Seconds = _throwSeconds, Look = i % _meshes.Length, IsToFire = true, IsFromSack = byPlayer });
            }
        }

        private void Update()
        {
            Vector3 sack = _eye.TransformPoint(_sackPoint);
            for (int i = _flights.Count - 1; i >= 0; i--)
            {
                Flight flight = _flights[i];
                flight.Time += Time.deltaTime / flight.Seconds;
                _flights[i] = flight;
                if (flight.Time >= 1f)
                {
                    _flights.RemoveAt(i);
                    if (flight.IsToFire)
                        _stove.Flare(++_landed);
                    continue;
                }

                if (flight.Time < 0f)
                    continue;

                Vector3 from = flight.IsFromSack ? sack : flight.From;
                Vector3 to = flight.IsToFire ? _fire.position : sack;
                float t = flight.IsToFire ? flight.Time : Ease.OutCubic(flight.Time);
                Vector3 position = Vector3.Lerp(from, to, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * (flight.IsToFire ? _throwHeight : 0.3f));
                float size = flight.IsToFire ? 1f : 1f - 0.6f * flight.Time;
                Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.Euler(t * 540f, t * 720f, 0f), Vector3.one * size);
                Graphics.RenderMesh(new RenderParams(_materials[flight.Look]), _meshes[flight.Look], 0, matrix);
            }
        }
    }
}
