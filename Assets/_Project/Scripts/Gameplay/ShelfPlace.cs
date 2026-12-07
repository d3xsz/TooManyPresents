using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>One place on the shelf; opening it puts the toy that waits for it there.</summary>
    public sealed class ShelfPlace : MonoBehaviour, IOpenable
    {
        [SerializeField] private ToyShelf _shelf;
        [SerializeField] private int _index;

        public int Index => _index;
        public ToyShelf Shelf => _shelf;
        public bool CanOpen => _shelf.IsWaiting(_index);

        public void Open() => _shelf.Put(_index);
    }
}
