using System;
using System.Collections.Generic;
using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// The two hands around a held box and the tool in the right one. The left hand lies flat on the side
    /// of the box and moves with it. The tip of the tool, or of the finger, touches the front with every
    /// stroke. Both follow the size of the box, so they never reach into it.
    /// </summary>
    public sealed class ToolView : MonoBehaviour
    {
        [Serializable]
        private struct Tool
        {
            [Tooltip("What the right hand holds; empty for bare hands.")]
            public GameObject Model;

            [Tooltip("Turn towards each other around the local Y axis; may be empty.")]
            public Transform BladeA;
            public Transform BladeB;
            public Material HandMaterial;

            [Tooltip("The right hand as it holds this tool.")]
            public Mesh Hand;
            [Tooltip("How the right hand is turned, seen from the camera.")]
            public Vector3 HandAngles;
            [Tooltip("What touches the box, from the origin of the right hand.")]
            public Vector3 Tip;

            [Tooltip("Added to the sound of the paper; may be empty.")]
            public AudioClip Sound;
        }

        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private UpgradeSystem _upgrades;
        [SerializeField, Tooltip("Its level decides about the tool.")]
        private UpgradeDefinition _toolUpgrade;
        [SerializeField, Tooltip("One per level of the upgrade, starting with level 0.")]
        private Tool[] _tools;
        [SerializeField] private GiftHands _hands;
        [SerializeField] private MeshRenderer _leftHand;
        [SerializeField] private MeshRenderer _rightHand;
        [SerializeField] private MeshFilter _rightMesh;
        [SerializeField] private AudioSource _audio;
        [SerializeField, Tooltip("A box leaves the pile.")]
        private AudioClip _fetchClip;

        [Header("Coming and going")]
        [SerializeField] private float _showSeconds = 0.15f;
        [SerializeField] private Vector3 _hiddenOffset = new Vector3(0f, -0.2f, -0.05f);

        [Header("Left hand")]
        [SerializeField, Range(0f, 1f), Tooltip("Where it lies on the side of the box, from bottom to top.")]
        private float _holdHeight = 0.42f;
        [SerializeField, Tooltip("Metres from the front edge of the box to the palm, so the sleeve stays in front of it.")]
        private float _holdDepth = 0.028f;
        [SerializeField, Tooltip("How far the fingers point up.")]
        private float _holdSlope = 0.25f;
        [SerializeField, Tooltip("Metres the hands are open while the box is on its way.")]
        private float _spread = 0.05f;
        [SerializeField, Min(0.01f)] private float _gripSeconds = 0.08f;

        [Header("Stroke, in parts of the box from its middle and its bottom")]
        [SerializeField] private float _strokeSeconds = 0.16f;
        [SerializeField] private Vector2 _restPoint = new Vector2(0.3f, 1.1f);
        [SerializeField] private Vector2 _hitPoint = new Vector2(-0.2f, 0.7f);
        [SerializeField, Tooltip("Distance of the tip from the front while it waits and when it hits.")]
        private Vector2 _tipDistance = new Vector2(0.14f, 0.03f);
        [SerializeField] private float _swingAngle = 12f;
        [SerializeField] private float _bladeAngle = 22f;

        private readonly List<Material> _materials = new List<Material>();
        private readonly List<Vector3> _rightPoints = new List<Vector3>();
        private GiftBoxView _box;
        private Bounds _bounds;
        private Vector3 _size;

        // The box as the hands last saw it, from the camera.
        private Matrix4x4 _frame = Matrix4x4.identity;
        private float _grip;
        private float _leftVisible;
        private float _rightVisible;
        private int _level;
        private float _stroke = 1f;

        private void Awake()
        {
            ShowTool(_upgrades.Service.LevelOf(_toolUpgrade));
            _leftHand.gameObject.SetActive(false);
            _rightHand.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.HandsChanged += OnHandsChanged;
            GameEvents.GiftOpenStepped += OnGiftOpenStepped;
            GameEvents.UpgradePurchased += OnUpgradePurchased;
        }

        private void OnDisable()
        {
            GameEvents.HandsChanged -= OnHandsChanged;
            GameEvents.GiftOpenStepped -= OnGiftOpenStepped;
            GameEvents.UpgradePurchased -= OnUpgradePurchased;
        }

        private void OnHandsChanged(HandsState state)
        {
            if (state != HandsState.Fetching)
                return;

            _audio.PlayOneShot(_fetchClip);
            _hands.Box.TryGetComponent(out _box);
            _size = _hands.Box.Shape.Size;
            _bounds = _hands.Box.Shape.Mesh.bounds;
            _grip = 0f;
        }

        private void OnUpgradePurchased(UpgradeDefinition definition, int newLevel)
        {
            if (definition == _toolUpgrade)
                ShowTool(newLevel);
        }

        private void OnGiftOpenStepped(GiftBox box, int step, int totalSteps)
        {
            if (!box.IsHeld)
                return;

            _stroke = 0f;
            if (_tools[_level].Sound != null)
                _audio.PlayOneShot(_tools[_level].Sound);
        }

        private void ShowTool(int level)
        {
            _level = Mathf.Min(level, _tools.Length - 1);
            for (int i = 0; i < _tools.Length; i++)
            {
                if (_tools[i].Model != null)
                    _tools[i].Model.SetActive(i == _level);
            }

            _rightMesh.sharedMesh = _tools[_level].Hand;
            _rightMesh.sharedMesh.GetVertices(_rightPoints);
            SetGlove(_leftHand);
            SetGlove(_rightHand);
        }

        /// <summary>The first material is that of the hand, the others belong to the sleeve.</summary>
        private void SetGlove(Renderer hand)
        {
            hand.GetSharedMaterials(_materials);
            _materials[0] = _tools[_level].HandMaterial;
            hand.SetSharedMaterials(_materials);
        }

        // After the player has moved and the box has been posed.
        private void LateUpdate()
        {
            HandsState state = _hands.State;
            bool isWorking = state == HandsState.Fetching || state == HandsState.Opening;
            bool isLeftVisible = Show(_leftHand, ref _leftVisible, isWorking || state == HandsState.ShowingToy);
            bool isRightVisible = Show(_rightHand, ref _rightVisible, isWorking);
            if (!isLeftVisible && !isRightVisible)
                return;

            if (state == HandsState.Fetching)
                _frame = transform.worldToLocalMatrix * _hands.HeldMatrix;
            else if (state != HandsState.Empty)
                _frame = transform.worldToLocalMatrix * _box.Visual.localToWorldMatrix;

            if (state != HandsState.Fetching)
                _grip = Mathf.MoveTowards(_grip, 1f, Time.deltaTime / _gripSeconds);
            PoseLeft();
            PoseRight();
        }

        private bool Show(Renderer hand, ref float visible, bool isWanted)
        {
            visible = Mathf.MoveTowards(visible, isWanted ? 1f : 0f, Time.deltaTime / _showSeconds);
            if (hand.gameObject.activeSelf != visible > 0f)
                hand.gameObject.SetActive(visible > 0f);
            return visible > 0f;
        }

        private void PoseLeft()
        {
            Quaternion turn = _frame.rotation;
            float scale = _frame.lossyScale.x;
            Vector3 outwards = turn * Vector3.left;
            Vector3 fingers = turn * new Vector3(0f, _holdSlope, 1f);
            Vector3 position = _frame.MultiplyPoint3x4(
                new Vector3(_bounds.min.x, _size.y * _holdHeight, _size.z * -0.5f + _holdDepth / scale));
            _leftHand.transform.localPosition = position + outwards * ((1f - _grip) * _spread) + Hidden(_leftVisible);
            _leftHand.transform.localRotation = Quaternion.LookRotation(fingers, outwards);
        }

        private void PoseRight()
        {
            _stroke = Mathf.Min(1f, _stroke + Time.deltaTime / _strokeSeconds);
            float swing = Mathf.Sin(Mathf.Sqrt(_stroke) * Mathf.PI);
            Tool tool = _tools[_level];

            Vector2 point = Vector2.Lerp(_restPoint, _hitPoint, swing);
            float distance = Mathf.Lerp(_tipDistance.x, _tipDistance.y, swing);
            Vector3 tip = _frame.MultiplyPoint3x4(new Vector3(_size.x * point.x, _size.y * point.y, _bounds.min.z - distance));
            Quaternion turn = Quaternion.Euler(0f, 0f, swing * _swingAngle) * Quaternion.Euler(tool.HandAngles);
            Vector3 position = KeepOutside(tip - turn * tool.Tip, turn);
            _rightHand.transform.localPosition = position + Vector3.right * ((1f - _grip) * _spread) + Hidden(_rightVisible);
            _rightHand.transform.localRotation = turn;

            if (tool.BladeA == null)
                return;

            float open = _bladeAngle * (1f - swing);
            tool.BladeA.localRotation = Quaternion.Euler(0f, open, 0f);
            tool.BladeB.localRotation = Quaternion.Euler(0f, -open, 0f);
        }

        /// <summary>Pulls the right hand off the front of the box as far as its deepest point is inside.</summary>
        private Vector3 KeepOutside(Vector3 position, Quaternion turn)
        {
            Matrix4x4 toBox = _frame.inverse * Matrix4x4.TRS(position, turn, Vector3.one);
            Vector3 half = _size * 0.5f;
            float depth = 0f;
            for (int i = 0; i < _rightPoints.Count; i++)
            {
                Vector3 point = toBox.MultiplyPoint3x4(_rightPoints[i]);
                if (Mathf.Abs(point.x) < half.x && point.y > 0f && point.y < _size.y && Mathf.Abs(point.z) < half.z)
                    depth = Mathf.Max(depth, point.z + half.z);
            }

            return position - _frame.MultiplyVector(Vector3.forward * depth);
        }

        private Vector3 Hidden(float visible) => _hiddenOffset * (1f - Ease.OutCubic(visible));
    }
}
