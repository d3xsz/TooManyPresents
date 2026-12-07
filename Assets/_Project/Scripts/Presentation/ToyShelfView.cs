using System.Collections.Generic;
using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// Shows the collection: dark shapes for toys nobody has found yet, then the toy itself, then a golden
    /// one. New ones fly through the hall to their place.
    /// </summary>
    public sealed class ToyShelfView : MonoBehaviour
    {
        private struct Flight
        {
            public int Place;
            public Vector3 From;
            public float Time;
        }

        [SerializeField] private ToyShelf _shelf;
        [SerializeField] private TextTable _texts;
        [SerializeField, Tooltip("One for every toy, in the order of the config.")]
        private MeshRenderer[] _places;
        [SerializeField] private Material _unknown;
        [SerializeField] private Material _gold;
        [SerializeField, Tooltip("A place where a found toy waits to be put.")]
        private Material _waiting;
        [SerializeField, Tooltip("The name of every set, beside its row.")]
        private TMP_Text[] _setLabels;
        [SerializeField] private Color _setColor = Color.white;
        [SerializeField] private Color _setDoneColor = new Color(1f, 0.8f, 0.3f);
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _count;

        [Header("Flying")]
        [SerializeField, Min(0.01f)] private float _flySeconds = 1.3f;
        [SerializeField] private float _flyHeight = 2.5f;
        [SerializeField] private float _turnSpeed = 35f;
        [SerializeField, Min(0.01f)] private float _popSeconds = 0.5f;

        [Header("Effects")]
        [SerializeField] private ParticleSystem _sparkle;
        [SerializeField] private int _sparkleCount = 45;
        [SerializeField, Tooltip("Sparkles a second behind a flying toy.")]
        private float _trailRate = 60f;
        [SerializeField] private int _arriveConfetti = 40;
        [SerializeField] private int _setConfetti = 300;
        [SerializeField, Tooltip("How much bigger a toy jumps when it lands on the shelf.")]
        private float _landPop = 1f;
        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioClip _foundClip;
        [SerializeField] private AudioClip _goldenClip;
        [SerializeField] private AudioClip _setClip;
        [SerializeField, Tooltip("A bright note when a toy lands on its place.")]
        private AudioClip _landClip;
        [SerializeField] private ParticleSystem _confetti;
        [SerializeField, Tooltip("Speed and size of the pulse of a waiting place.")]
        private Vector2 _waitingPulse = new Vector2(4f, 0.12f);

        private readonly List<Flight> _flights = new List<Flight>(8);
        private Material[][] _goldSets;
        private Material[][] _unknownSets;
        private Material[][] _waitingSets;
        private float[] _pops;
        private float _size;
        private float _trail;

        private void Awake()
        {
            int count = _places.Length;
            _goldSets = new Material[count][];
            _unknownSets = new Material[count][];
            _waitingSets = new Material[count][];
            _pops = new float[count];
            _size = _places[0].transform.localScale.x;
            _title.text = _texts.Get("shelf.title");
            for (int i = 0; i < count; i++)
            {
                int materials = _shelf.Config.Toys[i].Materials.Length;
                _goldSets[i] = Fill(_gold, materials);
                _unknownSets[i] = Fill(_unknown, materials);
                _waitingSets[i] = Fill(_waiting, materials);
                _pops[i] = 1f;
            }
        }

        private void Start()
        {
            for (int i = 0; i < _places.Length; i++)
                Dress(i);
            ShowCount();
            for (int set = 0; set < _setLabels.Length; set++)
            {
                _setLabels[set].text = _texts.Get(_shelf.Config.Sets[set].NameKey);
                _setLabels[set].color = _shelf.IsSetDone(set) ? _setDoneColor : _setColor;
            }
        }

        private void OnEnable()
        {
            GameEvents.ToyShelved += OnToyShelved;
            GameEvents.ToyFound += OnToyFound;
            GameEvents.ShelfSetCompleted += OnShelfSetCompleted;
        }

        private void OnDisable()
        {
            GameEvents.ToyShelved -= OnToyShelved;
            GameEvents.ToyFound -= OnToyFound;
            GameEvents.ShelfSetCompleted -= OnShelfSetCompleted;
        }

        // Its place stays empty until it has flown there.
        private void OnToyShelved(int place, Vector3 from)
        {
            _places[place].sharedMaterials = _unknownSets[place];
            _places[place].enabled = false;
            _flights.Add(new Flight { Place = place, From = from });
        }

        private void OnToyFound(int place, bool isGolden) => Dress(place);

        private void OnShelfSetCompleted(int set)
        {
            _setLabels[set].color = _setDoneColor;
            int start = set * _shelf.Config.SetSize;
            for (int i = start; i < start + _shelf.Config.SetSize && i < _places.Length; i++)
            {
                _sparkle.transform.position = _places[i].transform.position;
                _sparkle.Emit(_sparkleCount);
            }

            _confetti.transform.position = _places[start].transform.parent.TransformPoint(0f, _places[start].transform.localPosition.y + 0.3f, 0.6f);
            _confetti.Emit(_setConfetti);
            _audio.PlayOneShot(_setClip);
        }

        private void Update()
        {
            for (int i = 0; i < _places.Length; i++)
            {
                _pops[i] = Mathf.Min(1f, _pops[i] + Time.deltaTime / _popSeconds);
                Transform toy = _places[i].transform;
                float pulse = _shelf.IsWaiting(i) ? (0.5f + 0.5f * Mathf.Sin(Time.time * _waitingPulse.x + i)) * _waitingPulse.y : 0f;
                toy.localScale = Vector3.one * (_size * (1f + Ease.Wobble(_pops[i], 1f) * _landPop + pulse));
                if (_shelf.IsGolden(i))
                    toy.localRotation = Quaternion.Euler(0f, Time.time * _turnSpeed % 360f, 0f);
            }

            for (int i = _flights.Count - 1; i >= 0; i--)
            {
                Flight flight = _flights[i];
                flight.Time += Time.deltaTime / _flySeconds;
                _flights[i] = flight;
                if (flight.Time < 1f)
                    Draw(flight);
                else
                    Arrive(i);
            }
        }

        private void Draw(in Flight flight)
        {
            float t = Mathf.SmoothStep(0f, 1f, flight.Time);
            Vector3 position = Vector3.Lerp(flight.From, _places[flight.Place].transform.position, t);
            position.y += Mathf.Sin(t * Mathf.PI) * _flyHeight;
            ToyType toy = _shelf.Config.Toys[flight.Place];
            Material[] materials = _shelf.IsGolden(flight.Place) ? _goldSets[flight.Place] : toy.Materials;
            Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.Euler(0f, t * 720f, 0f), Vector3.one * _size);
            for (int i = 0; i < materials.Length; i++)
                Graphics.RenderMesh(new RenderParams(materials[i]), toy.Mesh, i, matrix);

            // A trail of sparkles shows the way to the shelf.
            _trail += _trailRate * Time.deltaTime;
            if (_trail < 1f)
                return;

            _sparkle.transform.position = position;
            _sparkle.Emit((int)_trail);
            _trail -= (int)_trail;
        }

        private void Arrive(int index)
        {
            int place = _flights[index].Place;
            _flights.RemoveAt(index);
            _places[place].enabled = true;
            Dress(place);
            ShowCount();
            _pops[place] = 0f;
            _sparkle.transform.position = _places[place].transform.position;
            _sparkle.Emit(_sparkleCount);
            _confetti.transform.position = _places[place].transform.position + Vector3.up * 0.2f;
            _confetti.Emit(_arriveConfetti);
            _audio.PlayOneShot(_shelf.IsGolden(place) ? _goldenClip : _foundClip);
            _audio.PlayOneShot(_landClip);
        }

        private void Dress(int place) => _places[place].sharedMaterials =
            _shelf.IsWaiting(place) ? _waitingSets[place]
            : _shelf.IsGolden(place) ? _goldSets[place]
            : _shelf.IsFound(place) ? _shelf.Config.Toys[place].Materials
            : _unknownSets[place];

        private void ShowCount() => _count.text = string.Format(_texts.Get("shelf.count"),
            _shelf.Found, _places.Length, _shelf.Golden, Mathf.RoundToInt(_shelf.Bonus * 100f));

        private static Material[] Fill(Material material, int count)
        {
            var materials = new Material[count];
            for (int i = 0; i < count; i++)
                materials[i] = material;
            return materials;
        }
    }
}
