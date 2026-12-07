using System.Collections.Generic;
using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// Tells in one line what has just happened in the hall: floor events, cards, wishes that came true, new
    /// toys on the shelf and the giant gift. News wait for each other; small news are left out when it is busy.
    /// </summary>
    public sealed class NewsBanner : MonoBehaviour
    {
        private const int MaxWaiting = 3;

        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private ToyShelf _shelf;
        [SerializeField] private TextTable _texts;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private UiPunch _punch;
        [SerializeField] private float _seconds = 3.5f;
        [SerializeField] private float _fadeSeconds = 0.6f;
        [SerializeField, Tooltip("News wait this long while the card of a starting floor event is on screen.")]
        private float _eventStartHold = 3.3f;
        [SerializeField, Tooltip("And this long for the result card of one.")]
        private float _eventResultHold = 4.6f;

        private readonly Queue<string> _waiting = new Queue<string>();
        private float _time;
        private float _holdLeft;

        private void Awake() => _label.enabled = false;

        private void OnEnable()
        {
            GameEvents.BoostStarted += OnBoostStarted;
            GameEvents.RequestDone += OnRequestDone;
            GameEvents.ShelfSetCompleted += OnShelfSetCompleted;
            GameEvents.GiantGiftFell += OnGiantGiftFell;
            GameEvents.GiantGiftOpened += OnGiantGiftOpened;
            GameEvents.TrashMessChanged += OnTrashMessChanged;
            GameEvents.SackRefused += OnSackRefused;
            GameEvents.StoveRefused += OnStoveRefused;
            GameEvents.FloorEventStarted += OnFloorEventStarted;
            GameEvents.FloorEventScored += OnFloorEventScored;
        }

        private void OnDisable()
        {
            GameEvents.BoostStarted -= OnBoostStarted;
            GameEvents.RequestDone -= OnRequestDone;
            GameEvents.ShelfSetCompleted -= OnShelfSetCompleted;
            GameEvents.GiantGiftFell -= OnGiantGiftFell;
            GameEvents.GiantGiftOpened -= OnGiantGiftOpened;
            GameEvents.TrashMessChanged -= OnTrashMessChanged;
            GameEvents.SackRefused -= OnSackRefused;
            GameEvents.StoveRefused -= OnStoveRefused;
            GameEvents.FloorEventStarted -= OnFloorEventStarted;
            GameEvents.FloorEventScored -= OnFloorEventScored;
        }

        // The event card takes this place for a while; what it says already is not told again.
        private void OnFloorEventStarted(FloorEventDefinition definition) => Hold(_eventStartHold);

        private void OnFloorEventScored(int caught, int count, double joy) => Hold(_eventResultHold);

        private void Hold(float seconds)
        {
            _holdLeft = seconds;
            _label.enabled = false;
        }

        // The boost of a floor event has no text of its own.
        private void OnBoostStarted(BoostDefinition definition)
        {
            string text = _texts.Get(definition.TextKey);
            if (text != definition.TextKey && _holdLeft <= 0f)
                Tell(text);
        }


        private void OnRequestDone(int place) => Tell(_texts.Get("request.done"));

        private void OnShelfSetCompleted(int set)
        {
            ShelfSet done = _shelf.Config.Sets[set];
            Tell(string.Format(_texts.Get("shelf.set_done"), _texts.Get(done.NameKey), _texts.Get(done.TextKey)));
        }

        private void OnGiantGiftFell() => Tell(_texts.Get("giant.fell"));

        private void OnGiantGiftOpened() => Tell(_texts.Get("giant.opened"));

        private void OnTrashMessChanged(bool isMessy)
        {
            if (isMessy)
                Tell(_texts.Get("trash.messy"));
        }

        private void OnSackRefused() => Tell(_texts.Get("trash.sack_full"));

        private void OnStoveRefused() => Tell(_texts.Get("trash.sack_empty"));

        private void Tell(string text)
        {
            if (_waiting.Count >= MaxWaiting || _label.enabled && _label.text == text)
                return;

            _waiting.Enqueue(text);
            if (!_label.enabled && _holdLeft <= 0f)
                ShowNext();
        }

        private void ShowNext()
        {
            _label.text = _waiting.Dequeue();
            _label.alpha = 1f;
            _label.enabled = true;
            _time = 0f;
            _punch.Play();
        }

        private void Update()
        {
            if (_holdLeft > 0f)
            {
                _holdLeft -= Time.deltaTime;
                if (_holdLeft <= 0f && _waiting.Count > 0)
                    ShowNext();
                return;
            }

            if (!_label.enabled)
                return;

            _time += Time.deltaTime;
            _label.alpha = Mathf.Clamp01((_seconds - _time) / _fadeSeconds);
            if (_time < _seconds)
                return;

            _label.enabled = false;
            if (_waiting.Count > 0)
                ShowNext();
        }
    }
}
