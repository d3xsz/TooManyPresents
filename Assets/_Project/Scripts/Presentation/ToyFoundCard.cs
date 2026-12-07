using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>
    /// A toy that is new to the collection jumps up in the middle of the view, turning, with its name and a
    /// jingle, so that the player cannot miss it.
    /// </summary>
    public sealed class ToyFoundCard : MonoBehaviour
    {
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private ToyShelf _shelf;
        [SerializeField, Tooltip("The player's camera; set on the instance in the scene.")]
        private Transform _eye;
        [SerializeField] private TextTable _texts;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private UiPunch _punch;
        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioClip _newClip;
        [SerializeField] private AudioClip _goldenClip;
        [SerializeField] private Material _gold;

        [Header("Set")]
        [SerializeField, Tooltip("The set the toy belongs to and how full it is.")]
        private TMP_Text _set;
        [SerializeField, Tooltip("One picture for every toy of the set; the new one pops in.")]
        private Image[] _setIcons = new Image[0];
        [SerializeField] private Color _shadow = new Color(0.1f, 0.07f, 0.05f, 0.6f);
        [SerializeField] private Color _goldTint = new Color(1f, 0.85f, 0.35f);

        [Header("Burst")]
        [SerializeField] private ParticleSystem _burst;
        [SerializeField] private int _burstCount = 80;
        [SerializeField] private AudioClip _popClip;

        [Header("Toy")]
        [SerializeField, Tooltip("Where the toy turns, in front of the eye: right, up, forward.")]
        private Vector3 _place = new Vector3(0f, 0.13f, 0.6f);
        [SerializeField] private float _size = 0.13f;
        [SerializeField] private float _turnSpeed = 160f;
        [SerializeField, Min(0.1f)] private float _seconds = 3.6f;
        [SerializeField, Min(0.01f)] private float _popSeconds = 0.35f;

        private ToyType _toy;
        private bool _isGolden;
        private float _time;
        private Material[] _golds = new Material[0];
        private int _newIcon = -1;
        private bool _hasBurst;

        private void Awake() => Show(false);

        private void OnEnable() => GameEvents.ToyFound += OnToyFound;

        private void OnDisable() => GameEvents.ToyFound -= OnToyFound;

        private void OnToyFound(int place, bool isGolden)
        {
            _toy = _shelf.Config.Toys[place];
            _isGolden = isGolden;
            _time = 0f;
            _title.text = _texts.Get(isGolden ? "found.golden" : "found.new");
            _name.text = string.Format(_texts.Get("found.name"), _texts.Get(_toy.NameKey));
            Show(true);
            _punch.enabled = true;
            _audio.PlayOneShot(isGolden ? _goldenClip : _newClip);
            _audio.PlayOneShot(_popClip);
            _hasBurst = false;
            FillSet(place);
            if (_golds.Length < _toy.Materials.Length)
            {
                _golds = new Material[_toy.Materials.Length];
                for (int i = 0; i < _golds.Length; i++)
                    _golds[i] = _gold;
            }
        }

        private void LateUpdate()
        {
            if (_toy == null)
                return;

            _time += Time.deltaTime;
            if (_time >= _seconds)
            {
                _toy = null;
                Show(false);
                return;
            }

            float grow = Ease.OutBack(Mathf.Clamp01(_time / _popSeconds));
            if (_newIcon >= 0)
            {
                // The new toy lands in its set a moment after it shows.
                float pop = Mathf.Clamp01((_time - _popSeconds) / _popSeconds);
                _setIcons[_newIcon].rectTransform.localScale = Vector3.one * Ease.OutBack(pop) * (1f + Ease.Wobble(pop, 1f) * 0.25f);
            }

            float shrink = Mathf.Clamp01((_seconds - _time) / _popSeconds);
            Vector3 position = _eye.position + _eye.right * _place.x + _eye.up * _place.y + _eye.forward * _place.z;
            Quaternion turn = _eye.rotation * Quaternion.Euler(0f, 180f + _time * _turnSpeed, 0f);
            Matrix4x4 matrix = Matrix4x4.TRS(position, turn, Vector3.one * (_size * grow * shrink));
            if (!_hasBurst)
            {
                _hasBurst = true;
                _burst.transform.position = position;
                _burst.Emit(_burstCount);
            }

            Material[] materials = _isGolden ? _golds : _toy.Materials;
            for (int i = 0; i < _toy.Materials.Length; i++)
                Graphics.RenderMesh(new RenderParams(materials[i]) { receiveShadows = false }, _toy.Mesh, i, matrix);
        }

        private void FillSet(int place)
        {
            ShelfConfig config = _shelf.Config;
            int set = place / config.SetSize;
            int start = set * config.SetSize;
            int found = 0;
            _newIcon = -1;
            for (int i = 0; i < _setIcons.Length; i++)
            {
                int other = start + i;
                bool exists = i < config.SetSize && other < config.Toys.Count;
                _setIcons[i].enabled = exists;
                if (!exists)
                    continue;

                bool isKnown = _shelf.IsFound(other) || _shelf.IsWaiting(other);
                bool isGolden = _shelf.IsGolden(other) || _shelf.IsGoldenWaiting(other);
                if (isKnown)
                    found++;
                _setIcons[i].sprite = config.Toys[other].Icon;
                _setIcons[i].color = !isKnown ? _shadow : isGolden ? _goldTint : Color.white;
                _setIcons[i].rectTransform.localScale = Vector3.one;
                if (other == place)
                    _newIcon = i;
            }

            _set.text = string.Format(_texts.Get("found.set"), _texts.Get(config.Sets[set].NameKey), found, config.SetSize);
        }

        private void Show(bool isShown)
        {
            _title.enabled = isShown;
            _name.enabled = isShown;
            _set.enabled = isShown;
            for (int i = 0; i < _setIcons.Length; i++)
                _setIcons[i].gameObject.SetActive(isShown);
        }
    }
}
