using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>One page of the collection book that holds a set: its name, its reward, a stamp once it is full and its toys.</summary>
    public sealed class BookPageView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _reward;
        [SerializeField] private GameObject _stamp;
        [SerializeField] private BookToySlot[] _slots;

        public int Slots => _slots.Length;

        public void Show(string title, string reward, bool isDone)
        {
            _title.text = title;
            _reward.text = reward;
            _stamp.SetActive(isDone);
        }

        public BookToySlot Slot(int index) => _slots[index];

        public void HideSlot(int index) => _slots[index].gameObject.SetActive(false);

        public void ShowSlot(int index) => _slots[index].gameObject.SetActive(true);
    }
}
