using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>One toy on a page of the collection book: its picture in a frame, its name and a note while it waits for the shelf.</summary>
    public sealed class BookToySlot : MonoBehaviour
    {
        [SerializeField] private Image _frame;
        [SerializeField] private Image _picture;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private GameObject _note;

        public void Show(Sprite picture, Color pictureColor, Color frameColor, string name, Color nameColor, bool isWaiting)
        {
            _picture.sprite = picture;
            _picture.enabled = picture != null;
            _picture.color = pictureColor;
            _frame.color = frameColor;
            _name.text = name;
            _name.color = nameColor;
            _note.SetActive(isWaiting);
        }
    }
}
