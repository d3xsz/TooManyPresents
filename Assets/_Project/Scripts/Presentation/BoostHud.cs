using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>What is running right now, with a bar for the time that is left: the floor event and the boosts.</summary>
    public sealed class BoostHud : MonoBehaviour
    {
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private BoostSystem _boosts;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private FloorEventSystem _events;
        [SerializeField] private TextTable _texts;
        [SerializeField] private GameObject[] _rows;
        [SerializeField] private TMP_Text[] _names;
        [SerializeField] private TMP_Text[] _values;
        [SerializeField, Tooltip("They shrink from full width to nothing.")]
        private RectTransform[] _bars;

        private int[] _shown;

        /// <summary>An event that is nothing but a boost has no targets to count and shows up as that boost.</summary>
        private int EventRows => _events.IsRunning && _events.Count > 0 ? 1 : 0;

        private void Awake()
        {
            _shown = new int[_rows.Length];
            foreach (GameObject row in _rows)
                row.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.BoostStarted += OnBoostChanged;
            GameEvents.BoostEnded += OnBoostChanged;
            GameEvents.FloorEventStarted += OnEventChanged;
            GameEvents.FloorEventEnded += OnEventChanged;
        }

        private void OnDisable()
        {
            GameEvents.BoostStarted -= OnBoostChanged;
            GameEvents.BoostEnded -= OnBoostChanged;
            GameEvents.FloorEventStarted -= OnEventChanged;
            GameEvents.FloorEventEnded -= OnEventChanged;
        }

        private void Start() => Refresh();

        private void OnBoostChanged(BoostDefinition definition) => Refresh();

        private void OnEventChanged(FloorEventDefinition definition) => Refresh();

        private void Refresh()
        {
            int first = EventRows;
            for (int i = 0; i < _rows.Length; i++)
            {
                int boost = i - first;
                bool isUsed = boost < _boosts.Active.Count;
                _rows[i].SetActive(isUsed);
                _shown[i] = -1;
                if (isUsed)
                    _names[i].text = _texts.Get(boost < 0 ? _events.Event.NameKey : _boosts.Active[boost].Definition.NameKey);
            }
        }

        private void Update()
        {
            int first = EventRows;
            for (int i = 0; i < _rows.Length && i - first < _boosts.Active.Count; i++)
            {
                if (i < first)
                {
                    SetBar(i, _events.SecondsLeft / _events.Event.Seconds);
                    SetValue(i, _events.Caught, "{0} / {1}", _events.Count);
                    continue;
                }

                ActiveBoost boost = _boosts.Active[i - first];
                SetBar(i, boost.Left);
                SetValue(i, boost.Definition.Gifts > 0 ? boost.GiftsLeft : Mathf.CeilToInt(boost.SecondsLeft), "{0}", 0);
            }
        }

        private void SetBar(int row, float left) => _bars[row].anchorMax = new Vector2(Mathf.Clamp01(left), 1f);

        private void SetValue(int row, int value, string format, int total)
        {
            if (_shown[row] == value)
                return;

            _shown[row] = value;
            _values[row].SetText(format, (float)value, (float)total);
        }
    }
}
