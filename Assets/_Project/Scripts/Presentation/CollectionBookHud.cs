using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>
    /// The open collection book: two pages at a time. The first page tells how the collection works, every
    /// page after it shows one set with a picture of every toy; the ones not found yet are dark shapes.
    /// </summary>
    public sealed class CollectionBookHud : MonoBehaviour
    {
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private CollectionBook _book;
        [SerializeField] private TextTable _texts;
        [SerializeField] private GameObject _panel;

        [Header("Pages")]
        [SerializeField] private RectTransform _left;
        [SerializeField] private RectTransform _right;
        [SerializeField, Tooltip("The first page, on the left of the first spread.")]
        private GameObject _intro;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _count;
        [SerializeField] private TMP_Text _about;
        [SerializeField] private BookPageView _leftSet;
        [SerializeField] private BookPageView _rightSet;
        [SerializeField] private TMP_Text _leftNumber;
        [SerializeField] private TMP_Text _rightNumber;
        [SerializeField] private Button _previous;
        [SerializeField] private Button _next;
        [SerializeField] private Button _close;

        [Header("Feel")]
        [SerializeField] private UiPunch _punch;
        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioClip _openClip;
        [SerializeField] private AudioClip[] _turnClips = new AudioClip[0];
        [SerializeField, Min(0.01f)] private float _turnSeconds = 0.22f;

        [Header("Colors")]
        [SerializeField] private Color _ink = new Color(0.27f, 0.16f, 0.08f);
        [SerializeField] private Color _goldInk = new Color(0.7f, 0.45f, 0.02f);
        [SerializeField] private Color _unknownInk = new Color(0.55f, 0.47f, 0.38f);
        [SerializeField] private Color _shadow = new Color(0.1f, 0.07f, 0.05f, 0.6f);
        [SerializeField] private Color _goldTint = new Color(1f, 0.85f, 0.35f);
        [SerializeField] private Color _frame = new Color(0.9f, 0.83f, 0.68f);
        [SerializeField] private Color _waitingFrame = new Color(0.62f, 0.86f, 0.5f);
        [SerializeField] private Color _goldFrame = new Color(1f, 0.78f, 0.25f);

        private RectTransform _turning;
        private float _turnTime = float.MaxValue;
        private int _clip;

        private void Awake()
        {
            _panel.SetActive(false);
            _previous.onClick.AddListener(() => _book.Turn(-1));
            _next.onClick.AddListener(() => _book.Turn(1));
            _close.onClick.AddListener(_book.Close);
        }

        private void OnEnable()
        {
            GameEvents.CollectionBookToggled += OnToggled;
            GameEvents.CollectionBookTurned += OnTurned;
        }

        private void OnDisable()
        {
            GameEvents.CollectionBookToggled -= OnToggled;
            GameEvents.CollectionBookTurned -= OnTurned;
        }

        private void OnToggled(bool isOpen)
        {
            _panel.SetActive(isOpen);
            if (!isOpen)
                return;

            _punch.Play();
            _audio.PlayOneShot(_openClip);
        }

        private void OnTurned(int spread, int direction)
        {
            Fill(spread);
            if (direction == 0)
                return;

            // The page that comes over unfolds from the spine.
            _turning = direction > 0 ? _right : _left;
            _turnTime = 0f;
            if (_turnClips.Length > 0)
            {
                _clip = (_clip + 1) % _turnClips.Length;
                _audio.PlayOneShot(_turnClips[_clip]);
            }
        }

        private void Update()
        {
            if (_turning == null)
                return;

            _turnTime += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(_turnTime / _turnSeconds);
            _turning.localScale = new Vector3(Ease.OutBack(t), 1f, 1f);
            if (t >= 1f)
            {
                _turning.localScale = Vector3.one;
                _turning = null;
            }
        }

        private void Fill(int spread)
        {
            ToyShelf shelf = _book.Shelf;
            ShelfConfig config = shelf.Config;
            int leftPage = spread * 2;
            _intro.SetActive(leftPage == 0);
            _title.text = _texts.Get("book.title");
            _count.text = string.Format(_texts.Get("shelf.count"), shelf.Found, config.Toys.Count, shelf.Golden,
                Mathf.RoundToInt(shelf.Bonus * 100f));
            _about.text = _texts.Get("book.about");
            FillSet(_leftSet, leftPage - 1);
            FillSet(_rightSet, leftPage);
            _leftNumber.text = (leftPage + 1).ToString();
            _rightNumber.text = leftPage < config.Sets.Count ? (leftPage + 2).ToString() : string.Empty;
            _previous.gameObject.SetActive(spread > 0);
            _next.gameObject.SetActive(spread < _book.Spreads - 1);
        }

        private void FillSet(BookPageView page, int set)
        {
            ToyShelf shelf = _book.Shelf;
            ShelfConfig config = shelf.Config;
            bool exists = set >= 0 && set < config.Sets.Count;
            page.gameObject.SetActive(exists);
            if (!exists)
                return;

            page.Show(_texts.Get(config.Sets[set].NameKey), _texts.Get(config.Sets[set].TextKey), shelf.IsSetDone(set));
            int start = set * config.SetSize;
            for (int i = 0; i < page.Slots; i++)
            {
                int place = start + i;
                if (i >= config.SetSize || place >= config.Toys.Count)
                {
                    page.HideSlot(i);
                    continue;
                }

                page.ShowSlot(i);
                ToyType toy = config.Toys[place];
                string name = _texts.Get(toy.NameKey);
                bool isWaiting = shelf.IsWaiting(place);
                if (shelf.IsGolden(place) || shelf.IsGoldenWaiting(place))
                    page.Slot(i).Show(toy.Icon, _goldTint, _goldFrame, string.Format(_texts.Get("book.golden"), name), _goldInk, isWaiting);
                else if (shelf.IsFound(place) || isWaiting)
                    page.Slot(i).Show(toy.Icon, Color.white, isWaiting ? _waitingFrame : _frame, name, _ink, isWaiting);
                else
                    page.Slot(i).Show(toy.Icon, _shadow, _frame, _texts.Get("book.unknown"), _unknownInk, false);
            }
        }
    }
}
