using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The book beside the shelf. Its first page tells how the collection works, every page after it holds one
    /// set. Two pages show at a time; while it is open the player only turns pages or closes it.
    /// </summary>
    public sealed class CollectionBook : MonoBehaviour, IOpenable
    {
        [SerializeField] private ToyShelf _shelf;

        public ToyShelf Shelf => _shelf;
        public bool IsOpen { get; private set; }
        public bool CanOpen => !IsOpen;

        /// <summary>The two pages in view: 0 is the first page and the first set.</summary>
        public int Spread { get; private set; }

        public int Spreads => (_shelf.Config.Sets.Count + 2) / 2;

        public void Open()
        {
            if (IsOpen)
                return;

            IsOpen = true;
            GameEvents.RaiseCollectionBookToggled(true);
            GameEvents.RaiseCollectionBookTurned(Spread, 0);
        }

        public void Close()
        {
            if (!IsOpen)
                return;

            IsOpen = false;
            GameEvents.RaiseCollectionBookToggled(false);
        }

        /// <summary>Forwards with a positive direction, back with a negative one; stops at the covers.</summary>
        public void Turn(int direction)
        {
            int spread = Mathf.Clamp(Spread + (direction > 0 ? 1 : -1), 0, Spreads - 1);
            if (!IsOpen || direction == 0 || spread == Spread)
                return;

            Spread = spread;
            GameEvents.RaiseCollectionBookTurned(Spread, direction);
        }

        private void OnDisable() => Close();
    }
}
