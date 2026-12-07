using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// The giant gift crashes down, loses its paper piece by piece where the player looks, and at the end its
    /// walls fall apart.
    /// </summary>
    public sealed class GiantGiftView : MonoBehaviour
    {
        [SerializeField] private GiantGift _gift;
        [SerializeField, Tooltip("The player's camera; set on the instance in the scene.")]
        private Transform _eye;

        [Header("Parts")]
        [SerializeField] private Transform _model;
        [SerializeField, Tooltip("They turn around the lower edge; their Z axis points outwards.")]
        private Transform[] _walls;
        [SerializeField] private Transform _lid;
        [SerializeField] private GameObject _ribbon;
        [SerializeField, Tooltip("Every one is a piece of paper that can be torn off.")]
        private Renderer[] _patches;

        [Header("Movement")]
        [SerializeField] private float _fallHeight = 10f;
        [SerializeField] private float _squash = 0.22f;
        [SerializeField, Min(0.01f)] private float _squashSeconds = 0.6f;
        [SerializeField] private float _hitSquash = 0.035f;
        [SerializeField, Range(0f, 1f), Tooltip("Progress at which the ribbon comes off.")]
        private float _ribbonProgress = 0.4f;
        [SerializeField, Min(0.01f)] private float _openSeconds = 0.8f;
        [SerializeField, Tooltip("Seconds the open walls lie around before they vanish.")]
        private float _restSeconds = 1.6f;
        [SerializeField] private float _lidFlight = 6f;

        [Header("Effects")]
        [SerializeField] private ParticleSystem _scraps;
        [SerializeField] private int _scrapsPerPatch = 7;
        [SerializeField] private ParticleSystem _confetti;
        [SerializeField] private int _confettiCount = 350;
        [SerializeField] private ParticleSystem _dust;
        [SerializeField] private int _dustCount = 70;
        [SerializeField, Tooltip("Golden sparks for the ribbon and the opening.")]
        private ParticleSystem _sparks;
        [SerializeField] private int _ribbonSparks = 70;
        [SerializeField] private int _openSparks = 260;
        [SerializeField, Tooltip("Sparks on every stroke, more as the gift gives way.")]
        private int _strokeSparks = 6;
        [SerializeField] private int _openDust = 90;
        [SerializeField, Tooltip("Lights up the hall for the ribbon and the opening.")]
        private Light _flash;
        [SerializeField] private float _flashIntensity = 6f;
        [SerializeField, Min(0.01f)] private float _flashSeconds = 0.7f;

        [Header("Sounds")]
        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioSource _tear;
        [SerializeField] private AudioClip _fallClip;
        [SerializeField] private AudioClip _landClip;
        [SerializeField] private AudioClip[] _tearClips;
        [SerializeField] private AudioClip _ribbonClip;
        [SerializeField] private AudioClip _openClip;
        [SerializeField] private AudioClip _winClip;
        [SerializeField, Tooltip("A dull knock under every tear.")]
        private AudioClip _thudClip;
        [SerializeField] private AudioClip _popClip;
        [SerializeField] private AudioClip _fanfareClip;
        [SerializeField] private AudioClip _boomClip;
        [SerializeField, Tooltip("Pitch of the tears from the first to the last stroke.")]
        private Vector2 _tearPitch = new Vector2(0.72f, 1.1f);

        private float[] _headings;
        private int _patchesLeft;
        private float _time;
        private float _swing = 1f;
        private float _swingSize;
        private float _flashLeft;

        private void Awake()
        {
            _patchesLeft = _patches.Length;
            _headings = new float[_walls.Length];
            for (int i = 0; i < _walls.Length; i++)
                _headings[i] = _walls[i].localEulerAngles.y;
        }

        private void OnEnable()
        {
            GameEvents.GiantGiftFell += OnFell;
            GameEvents.GiantGiftLanded += OnLanded;
            GameEvents.GiantGiftStepped += OnStepped;
            GameEvents.GiantGiftOpened += OnOpened;
            _model.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            GameEvents.GiantGiftFell -= OnFell;
            GameEvents.GiantGiftLanded -= OnLanded;
            GameEvents.GiantGiftStepped -= OnStepped;
            GameEvents.GiantGiftOpened -= OnOpened;
        }

        private void OnFell()
        {
            _time = 0f;
            _model.localPosition = Vector3.up * _fallHeight;
            _model.gameObject.SetActive(true);
            _audio.PlayOneShot(_fallClip);
        }

        private void OnLanded()
        {
            _model.localPosition = Vector3.zero;
            Swing(_squash);
            _dust.Emit(_dustCount);
            _audio.PlayOneShot(_landClip);
        }

        private void OnStepped(float progress)
        {
            // The gift gives way: every stroke is a little louder, higher and heavier than the one before.
            Swing(_hitSquash * (1f + progress));
            _tear.pitch = Mathf.Lerp(_tearPitch.x, _tearPitch.y, progress) * Random.Range(0.95f, 1.05f);
            _tear.PlayOneShot(_tearClips[Random.Range(0, _tearClips.Length)], 1f + 0.4f * progress);
            _tear.PlayOneShot(_thudClip, 0.35f + 0.35f * progress);
            _sparks.transform.position = _model.position + Vector3.up * Random.Range(0.6f, 1.8f);
            _sparks.Emit(Mathf.RoundToInt(_strokeSparks * (1f + 3f * progress)));
            if (progress >= _ribbonProgress && _ribbon.activeSelf)
            {
                _ribbon.SetActive(false);
                _audio.PlayOneShot(_ribbonClip);
                _audio.PlayOneShot(_popClip);
                _sparks.transform.position = _model.position + Vector3.up * 2.2f;
                _sparks.Emit(_ribbonSparks);
                Flash(0.6f);
                Swing(_squash * 0.5f);
            }

            int left = Mathf.FloorToInt(_patches.Length * (1f - progress));
            while (_patchesLeft > left)
                TearNearest();
        }

        /// <summary>The piece the player looks at, or the next one to it.</summary>
        private void TearNearest()
        {
            Vector3 eye = _eye.position;
            Vector3 look = _eye.forward;
            int best = 0;
            float bestScore = float.MaxValue;
            for (int i = 0; i < _patchesLeft; i++)
            {
                Vector3 offset = _patches[i].bounds.center - eye;
                float along = Vector3.Dot(offset, look);

                // What is far away is on the other side of the gift.
                float score = (offset - look * along).sqrMagnitude + offset.sqrMagnitude * 0.35f;
                if (score >= bestScore)
                    continue;

                bestScore = score;
                best = i;
            }

            // The ones that are gone move to the end of the list.
            Renderer patch = _patches[best];
            _patchesLeft--;
            _patches[best] = _patches[_patchesLeft];
            _patches[_patchesLeft] = patch;
            patch.enabled = false;
            _scraps.transform.position = patch.bounds.center;
            _scraps.Emit(_scrapsPerPatch);
        }

        private void OnOpened()
        {
            _time = 0f;
            _confetti.Emit(_confettiCount);
            _sparks.transform.position = _model.position + Vector3.up * 1.5f;
            _sparks.Emit(_openSparks);
            _dust.Emit(_openDust);
            Flash(1f);
            _audio.PlayOneShot(_boomClip);
            _audio.PlayOneShot(_openClip);
            _audio.PlayOneShot(_winClip);
            _audio.PlayOneShot(_fanfareClip);
        }

        private void Flash(float strength)
        {
            _flashLeft = strength;
            _flash.enabled = true;
        }

        private void Swing(float size)
        {
            _swing = 0f;
            _swingSize = size;
        }

        private void Update()
        {
            if (_flash.enabled)
            {
                _flashLeft = Mathf.Max(0f, _flashLeft - Time.deltaTime / _flashSeconds);
                _flash.intensity = _flashIntensity * _flashLeft * _flashLeft;
                _flash.enabled = _flashLeft > 0f;
            }

            if (!_model.gameObject.activeSelf)
                return;

            _time += Time.deltaTime;
            _swing = Mathf.Min(1f, _swing + Time.deltaTime / _squashSeconds);
            float squash = Ease.Wobble(_swing, 1.5f) * _swingSize;
            _model.localScale = new Vector3(1f + squash * 0.6f, 1f - squash, 1f + squash * 0.6f);

            if (_gift.State == GiantGiftState.Falling)
            {
                float t = Mathf.Clamp01(_time / _gift.FallSeconds);
                _model.localPosition = Vector3.up * (_fallHeight * (1f - t * t));
            }
            else if (_gift.State == GiantGiftState.Bursting || _gift.IsGone)
            {
                FallApart();
            }
        }

        private void FallApart()
        {
            float open = Mathf.Clamp01(_time / _openSeconds);
            float vanish = Mathf.Clamp01((_time - _openSeconds - _restSeconds) / 0.4f);
            float angle = 88f * open * open - Mathf.Abs(Ease.Wobble(Mathf.Clamp01((_time - _openSeconds) / 0.4f), 1f)) * 8f;
            for (int i = 0; i < _walls.Length; i++)
            {
                _walls[i].localRotation = Quaternion.Euler(0f, _headings[i], 0f) * Quaternion.Euler(angle, 0f, 0f);
                _walls[i].localScale = Vector3.one * Mathf.Max(0.001f, 1f - vanish);
            }

            _lid.localPosition += Vector3.up * (_lidFlight * Time.deltaTime);
            _lid.Rotate(200f * Time.deltaTime, 90f * Time.deltaTime, 0f);
            _lid.localScale = Vector3.one * Mathf.Max(0.001f, 1f - open);
            if (vanish >= 1f)
                _model.gameObject.SetActive(false);
        }
    }
}
