using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The lid of the chimney that leads one floor down. It lies on the floor under the middle of the
    /// pile and can be opened once nearly all gifts are gone, none stands on it, and the giant gift that
    /// then falls onto it has been opened.
    /// </summary>
    public sealed class ChimneyHatch : MonoBehaviour, IOpenable
    {
        [SerializeField, Range(0f, 0.5f), Tooltip("It unlocks when this share of the pile is left; 0 when every gift of the floor must be opened.")]
        private float _unlockShare;
        [SerializeField, Min(0.1f), Tooltip("Metres around the middle that must be free of gifts.")]
        private float _freeRadius = 1.2f;
        [SerializeField] private GiantGift _giant;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private GiftPile _pile;

        public bool IsUnlocked { get; private set; }
        public bool IsOpened { get; private set; }

        /// <summary>Also while it is locked, so that the player learns what is missing.</summary>
        public bool CanOpen => !IsOpened;

        /// <summary>Nothing is in the way any more, not even the giant gift.</summary>
        public bool IsFree => GiftsMissing == 0 && _giant.IsGone && !IsCovered();

        /// <summary>Gifts that still have to be opened before it unlocks.</summary>
        public int GiftsMissing => Mathf.Max(0, _pile.Remaining - Mathf.CeilToInt(_pile.Total * _unlockShare));

        /// <summary>Called by GameBootstrap; the last floor has no way down.</summary>
        public void Initialize(bool isLastFloor) => gameObject.SetActive(!isLastFloor);

        public void Open()
        {
            if (IsOpened)
                return;

            if (!IsFree)
            {
                GameEvents.RaiseHatchRefused(GiftsMissing);
                return;
            }

            IsOpened = true;
            GameEvents.RaiseHatchOpened();
        }

        private void OnEnable() => GameEvents.PileProgressChanged += OnPileProgressChanged;

        private void OnDisable() => GameEvents.PileProgressChanged -= OnPileProgressChanged;

        private void OnPileProgressChanged(int remaining, int total)
        {
            if (IsUnlocked || GiftsMissing > 0)
                return;

            IsUnlocked = true;
            GameEvents.RaiseHatchUnlocked();
        }

        /// <summary>Gifts stand where the giant one has to land.</summary>
        public bool IsCovered()
        {
            PileGrid grid = _pile.Grid;
            Vector3 center = transform.position - _pile.transform.position;
            for (int column = 0; column < grid.ColumnCount; column++)
            {
                Vector3 offset = grid.PositionOf(column) - center;
                offset.y = 0f;
                if (grid.HeightOf(column) > 0 && offset.sqrMagnitude < _freeRadius * _freeRadius)
                    return true;
            }

            return false;
        }
    }
}
