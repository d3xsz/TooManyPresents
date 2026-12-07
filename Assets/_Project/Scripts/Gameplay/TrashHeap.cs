using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>A crumpled ball of torn paper on the floor. Looking at it and opening puts it into the sack; holding picks up one after the other.</summary>
    public sealed class TrashHeap : MonoBehaviour, IOpenable
    {
        [SerializeField] private Collider _collider;

        private PaperTrash _trash;
        private Collider _player;

        public int Paper { get; private set; }

        /// <summary>Kept apart from the transform, which is gone while the scene closes and saves.</summary>
        public Vector3 Place { get; private set; }
        public PaperTrash Trash => _trash;
        public bool CanOpen => Paper > 0;
        public bool CanHold => true;

        /// <summary>Called once by PaperTrash; the player walks through it.</summary>
        public void Initialize(PaperTrash trash, Collider player)
        {
            _trash = trash;
            _player = player;
            gameObject.SetActive(false);
        }

        public void Open() => _trash.Collect(this);

        internal void MoveTo(Vector3 place, float turn)
        {
            Place = place;
            transform.SetPositionAndRotation(place, Quaternion.Euler(0f, turn, 0f));
        }

        internal void Set(int paper)
        {
            Paper = paper;
            bool isThere = paper > 0;
            if (isThere != gameObject.activeSelf)
                gameObject.SetActive(isThere);

            // Switching a collider off forgets which ones it ignores.
            if (isThere && _player != null)
                Physics.IgnoreCollision(_player, _collider);
            GameEvents.RaiseTrashHeapChanged(this);
        }
    }
}
