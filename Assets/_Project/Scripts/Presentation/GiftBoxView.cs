using System.Collections.Generic;
using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// Dresses and animates one box outside the pile. The ribbon goes first, then every stroke rips
    /// pieces of paper off the cardboard. The last strokes pull the flaps up, until the box bursts open
    /// and light shines out of it. A held box leans towards the player and stays until its toy is taken.
    /// </summary>
    public sealed class GiftBoxView : MonoBehaviour
    {
        private const float Idle = -1f;

        [Header("Parts")]
        [SerializeField] private GiftBox _box;
        [SerializeField] private Transform _visual;
        [SerializeField, Tooltip("The whole wrapped box as it lay in the pile, until the first stroke.")]
        private MeshFilter _closed;
        [SerializeField, Tooltip("The cardboard box with everything that belongs to it.")]
        private Transform _carton;
        [SerializeField, Tooltip("Their origin is the hinge: front, back, left, right.")]
        private Transform[] _flaps;
        [SerializeField] private Transform _tape;
        [SerializeField, Tooltip("Grows out of the box along its Y axis.")]
        private Transform _light;
        [SerializeField] private MeshFilter _ribbon;
        [SerializeField, Tooltip("Pieces of wrapping paper in the order in which they are ripped off.")]
        private Renderer[] _paper;

        [Header("Every stroke")]
        [SerializeField] private float _punchDuration = 0.16f;
        [SerializeField] private float _punchSquash = 0.16f;
        [SerializeField] private float _punchTilt = 9f;

        [Header("Ribbon")]
        [SerializeField] private float _ribbonDuration = 0.3f;
        [SerializeField] private float _ribbonRise = 0.6f;
        [SerializeField] private float _ribbonSpin = 220f;

        [Header("Paper")]
        [SerializeField] private float _ripDuration = 0.4f;
        [SerializeField, Tooltip("Box sizes a piece flies away from its side.")]
        private float _ripDistance = 1.1f;
        [SerializeField] private float _ripFall = 1.4f;
        [SerializeField] private float _ripSpin = 260f;

        [Header("Flaps")]
        [SerializeField] private float _flapDuration = 0.3f;
        [SerializeField, Tooltip("Degrees every flap turns until the box is open, in their order.")]
        private float[] _flapAngles = { 168f, 165f, 138f, 134f };
        [SerializeField, Tooltip("How long every flap waits for the ones above it, as a part of the way.")]
        private float[] _flapDelays = { 0f, 0.05f, 0.2f, 0.2f };
        [SerializeField, Range(0f, 1f), Tooltip("How far the flaps are up before the last stroke.")]
        private float _flapPeek = 0.35f;
        [SerializeField, Tooltip("Height of the light of an open box, in box sizes.")]
        private float _lightHeight = 1.5f;

        [Header("An open box in the hands")]
        [SerializeField, Tooltip("Degrees it leans towards the player, who then looks into it.")]
        private float _lean = 28f;
        [SerializeField, Tooltip("Box sizes it sinks to make room for the toy.")]
        private float _sink = 0.55f;

        [Header("Empty box")]
        [SerializeField, Tooltip("Boxes nobody holds wait for this part of the flap movement.")]
        private float _leaveAt = 0.6f;
        [SerializeField] private float _leaveDuration = 0.35f;
        [SerializeField, Tooltip("How far it falls, in box sizes.")]
        private float _fall = 1.4f;

        private static readonly int BaseMapTiling = Shader.PropertyToID("_BaseMap_ST");
        private static readonly List<Material> Slots = new List<Material>(3);

        private MeshRenderer _closedRenderer;
        private MeshRenderer _ribbonRenderer;
        private MaterialPropertyBlock _tiling;
        private Vector3 _size = Vector3.one;
        private Vector3[] _paperPositions;
        private Quaternion[] _paperRotations;
        private Vector3[] _paperScales;
        private float[] _ripTimes;
        private Quaternion[] _flapRotations;
        private int _ripped;
        private float _punch;
        private float _ribbonTime;
        private float _tapeTime;
        private float _flapTime;
        private float _flapFrom;
        private float _flapTo;
        private float _openness;
        private float _leaveTime;

        /// <summary>The box with its wobble and lean. Width, height and depth are those of its shape.</summary>
        public Transform Visual => _visual;

        /// <summary>Pieces of paper that are off after a step.</summary>
        public static int RippedAfter(int step, int totalSteps, int pieces)
        {
            int last = LastPaperStep(totalSteps);
            return step >= last ? pieces : Mathf.CeilToInt(pieces * (step - 1f) / (last - 1f));
        }

        /// <summary>How far the flaps are up after a step: 0 is closed, 1 the open box.</summary>
        public static float OpennessAfter(int step, int totalSteps, float peek)
        {
            if (step >= totalSteps)
                return 1f;

            int last = LastPaperStep(totalSteps);
            return step <= last ? 0f : peek * (step - last) / (totalSteps - 1 - last);
        }

        /// <summary>Rips off the last piece of paper. A quarter of the strokes comes after it, for the flaps.</summary>
        private static int LastPaperStep(int totalSteps) =>
            totalSteps <= 2 ? totalSteps : totalSteps - 1 - totalSteps / 4;

        private void Awake()
        {
            _closedRenderer = _closed.GetComponent<MeshRenderer>();
            _ribbonRenderer = _ribbon.GetComponent<MeshRenderer>();
            _tiling = new MaterialPropertyBlock();
            _flapRotations = new Quaternion[_flaps.Length];
            for (int i = 0; i < _flaps.Length; i++)
                _flapRotations[i] = _flaps[i].localRotation;
            _ripTimes = new float[_paper.Length];
            _paperPositions = new Vector3[_paper.Length];
            _paperRotations = new Quaternion[_paper.Length];
            _paperScales = new Vector3[_paper.Length];
            for (int i = 0; i < _paper.Length; i++)
            {
                Transform piece = _paper[i].transform;
                _paperPositions[i] = piece.localPosition;
                _paperRotations[i] = piece.localRotation;
                _paperScales[i] = piece.localScale;
            }
        }

        private void OnEnable()
        {
            GameEvents.GiftOpenStepped += OnGiftOpenStepped;
            ResetPose();
        }

        private void OnDisable() => GameEvents.GiftOpenStepped -= OnGiftOpenStepped;

        private void ResetPose()
        {
            _ripped = 0;
            _punch = Idle;
            _ribbonTime = Idle;
            _tapeTime = Idle;
            _flapTime = Idle;
            _flapTo = 0f;
            _leaveTime = Idle;

            _size = _box.Type == null ? Vector3.one : _box.Shape.Size;
            _carton.localPosition = Vector3.zero;
            _carton.localScale = _size;
            _paper[0].transform.parent.localScale = _size;
            ShowParts(false);
            _tape.gameObject.SetActive(true);
            _tape.localPosition = Vector3.zero;
            _tape.localRotation = Quaternion.identity;
            PoseFlaps(0f);
            PoseBox();
            Transform ribbon = _ribbon.transform;
            ribbon.localPosition = Vector3.zero;
            ribbon.localRotation = Quaternion.identity;
            ribbon.localScale = Vector3.one;

            // The pool enables every box once before it has a type.
            if (_box.Type == null)
                return;

            for (int i = 0; i < _paper.Length; i++)
            {
                _ripTimes[i] = Idle;
                Transform piece = _paper[i].transform;
                piece.gameObject.SetActive(true);
                piece.localPosition = _paperPositions[i];
                piece.localRotation = _paperRotations[i];
                piece.localScale = _paperScales[i];
                _paper[i].sharedMaterial = _box.Look.Wrap;
                TilePaper(i);
            }

            _closed.sharedMesh = _box.Shape.Mesh;
            SetMaterials(_closedRenderer, _box.Look.Wrap, _box.Look.Ribbon, _box.Look.Ribbon);
            _ribbon.sharedMesh = _box.Shape.RibbonMesh;
            SetMaterials(_ribbonRenderer, _box.Look.Ribbon, _box.Look.Wrap);
        }

        /// <summary>Before the first stroke the box is one piece, so it looks just like in the pile.</summary>
        private void ShowParts(bool isVisible)
        {
            _closed.gameObject.SetActive(!isVisible);
            _ribbon.gameObject.SetActive(isVisible);
            _carton.gameObject.SetActive(isVisible);
            _paper[0].transform.parent.gameObject.SetActive(isVisible);
        }

        /// <summary>Keeps the pattern of the paper as large on every side as it is on the closed box.</summary>
        private void TilePaper(int index)
        {
            Vector3 right = _paperRotations[index] * Vector3.right;
            Vector3 up = _paperRotations[index] * Vector3.up;
            _tiling.SetVector(BaseMapTiling, new Vector4(
                Mathf.Abs(Vector3.Dot(right, _size)), Mathf.Abs(Vector3.Dot(up, _size)), 0f, 0f));
            _paper[index].SetPropertyBlock(_tiling);
        }

        private static void SetMaterials(Renderer renderer, Material first, Material second, Material third = null)
        {
            Slots.Clear();
            Slots.Add(first);
            Slots.Add(second);
            if (third != null)
                Slots.Add(third);
            renderer.SetSharedMaterials(Slots);
        }

        private void OnGiftOpenStepped(GiftBox box, int step, int totalSteps)
        {
            if (box != _box)
                return;

            _punch = 0f;
            if (_ribbonTime < 0f)
            {
                _ribbonTime = 0f;
                ShowParts(true);
            }

            float openness = OpennessAfter(step, totalSteps, _flapPeek);
            if (openness > _flapTo)
            {
                _flapFrom = _openness;
                _flapTo = openness;
                _flapTime = 0f;
                if (_tapeTime < 0f)
                    _tapeTime = 0f;
            }

            int ripped = RippedAfter(step, totalSteps, _paper.Length);
            for (; _ripped < ripped; _ripped++)
                _ripTimes[_ripped] = 0f;
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            bool isPunched = Advance(ref _punch, _punchDuration, deltaTime);
            bool isOpening = Advance(ref _flapTime, _flapDuration, deltaTime);
            if (isOpening)
                PoseFlaps(Mathf.LerpUnclamped(_flapFrom, _flapTo, Ease.OutBack(_flapTime)));
            if (isPunched || isOpening)
                PoseBox();
            if (Advance(ref _ribbonTime, _ribbonDuration, deltaTime))
                PoseRibbon(_ribbonTime);
            if (Advance(ref _tapeTime, _ripDuration, deltaTime))
                PoseTape(_tapeTime);
            if (_leaveTime < 0f && CanLeave())
                _leaveTime = 0f;
            if (Advance(ref _leaveTime, _leaveDuration, deltaTime))
                PoseLeaving(_leaveTime);
            for (int i = 0; i < _ripped; i++)
            {
                if (Advance(ref _ripTimes[i], _ripDuration, deltaTime))
                    PosePaper(i, _ripTimes[i]);
            }
        }

        /// <summary>Moves a 0..1 clock forward; returns whether it still ran.</summary>
        private static bool Advance(ref float clock, float duration, float deltaTime)
        {
            if (clock < 0f || clock >= 1f)
                return false;

            clock = Mathf.Min(1f, clock + deltaTime / duration);
            return true;
        }

        private bool CanLeave() => _box.IsOpened && !_box.IsKept && (_box.IsHeld || _flapTime >= _leaveAt);

        /// <summary>The whole box: the shake of the stroke, and how it leans towards the player.</summary>
        private void PoseBox()
        {
            float wobble = _punch < 0f ? 0f : Ease.Wobble(_punch, 1f);
            float squash = wobble * _punchSquash;

            // Every stroke pulls to the other side.
            float side = _box.Step % 2 == 0 ? 1f : -1f;
            float tilt = wobble * _punchTilt * side;
            float lean = _box.IsHeld ? _openness : 0f;
            Quaternion leaning = Quaternion.Euler(-lean * _lean, 0f, 0f);

            // The opening of every box ends at the same place, right below the toy.
            Vector3 level = (leaning * Vector3.up - Vector3.up * 0.5f) * (lean * (1f - _size.y));
            _visual.localPosition = level + Vector3.down * (lean * lean * _sink);
            _visual.localRotation = Quaternion.Euler(-lean * _lean, -tilt, tilt);
            _visual.localScale = new Vector3(1f + squash, 1f - squash, 1f + squash);
        }

        private void PoseRibbon(float t)
        {
            _ribbon.gameObject.SetActive(t < 1f);
            Transform ribbon = _ribbon.transform;
            ribbon.localPosition = new Vector3(0f, Ease.OutCubic(t) * _ribbonRise, 0f);
            ribbon.localRotation = Quaternion.Euler(0f, t * _ribbonSpin, 0f);
            ribbon.localScale = Vector3.one * ((1f + 0.3f * Mathf.Sin(t * Mathf.PI)) * (1f - t * t));
        }

        private void PosePaper(int index, float t)
        {
            Transform piece = _paper[index].transform;
            piece.gameObject.SetActive(t < 1f);

            Vector3 start = _paperPositions[index];
            Vector3 outwards = (start - new Vector3(0f, 0.5f, 0f)).normalized;
            float side = index % 2 == 0 ? 1f : -1f;
            piece.localPosition = start + outwards * (Ease.OutCubic(t) * _ripDistance) + Vector3.down * (t * t * _ripFall);
            piece.localRotation = Quaternion.Euler(t * _ripSpin, side * t * _ripSpin * 0.6f, side * t * _ripSpin) * _paperRotations[index];
            piece.localScale = _paperScales[index] * (1f - t * t * t);
        }

        /// <summary>Goes a little past 1, so the flaps swing when the box bursts open.</summary>
        private void PoseFlaps(float openness)
        {
            _openness = openness;
            for (int i = 0; i < _flaps.Length; i++)
            {
                float part = Mathf.Max(0f, (openness - _flapDelays[i]) / (1f - _flapDelays[i]));
                _flaps[i].localRotation = _flapRotations[i] * Quaternion.Euler(-part * _flapAngles[i], 0f, 0f);
            }

            _light.gameObject.SetActive(openness > 0f);
            _light.localScale = new Vector3(1f, openness * _lightHeight, 1f);
        }

        private void PoseTape(float t)
        {
            _tape.gameObject.SetActive(t < 1f);
            _tape.localPosition = new Vector3(Ease.OutCubic(t) * _ripDistance, t * _ribbonRise - t * t * _ripFall, 0f);
            _tape.localRotation = Quaternion.Euler(t * _ripSpin * 0.4f, 0f, -t * _ripSpin);
        }

        private void PoseLeaving(float t)
        {
            _carton.gameObject.SetActive(t < 1f);
            _carton.localPosition = Vector3.down * (t * t * _fall);
            _carton.localScale = _size * (1f - t * t);
        }
    }
}
