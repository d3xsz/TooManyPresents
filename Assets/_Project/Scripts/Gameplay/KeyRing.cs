using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The keys for locked boxes. On floors that have locked boxes they turn up in other gifts, whoever opens those.
    /// </summary>
    public sealed class KeyRing : MonoBehaviour
    {
        [SerializeField] private SpecialGiftsConfig _config;

        private GiftPile _pile;
        private int _giftsUntilKey;
        private bool _hasLocks;

        public int Count { get; private set; }

        /// <summary>Called by GameBootstrap once the pile is ready; save is null for a new game.</summary>
        public void Initialize(SaveData save, GiftPile pile)
        {
            _pile = pile;
            _hasLocks = false;
            foreach (GiftBoxType type in pile.Config.Types)
                _hasLocks |= type.NeedsKey;
            Count = save != null ? save.keys : 0;
            _giftsUntilKey = save != null && save.giftsUntilKey > 0 ? save.giftsUntilKey : RollGifts();
        }

        /// <summary>The key of a locked box that is still closed in the hands goes back, like the box itself.</summary>
        public void Capture(SaveData save, GiftBox heldBox)
        {
            // While the scene is being left the box may already be destroyed, but its state is still there.
            bool isKeyInUse = heldBox is { IsOpened: false } && heldBox.Type.NeedsKey;
            save.keys = Count + (isKeyInUse ? 1 : 0);
            save.giftsUntilKey = _giftsUntilKey;
        }

        public void Publish() => GameEvents.RaiseKeysChanged(Count);

        public void Add(int keys)
        {
            if (keys <= 0)
                return;

            Count += keys;
            Publish();
        }

        public bool TrySpend(int keys)
        {
            if (Count < keys)
                return false;

            Count -= keys;
            Publish();
            return true;
        }

        public bool TryUse()
        {
            // No other gift is left that could hold a key, so the last locks open by themselves.
            if (Count == 0)
                return _pile.HasOnlyLockedBoxes();

            Count--;
            Publish();
            return true;
        }

        private void OnEnable() => GameEvents.GiftUnwrapped += OnGiftUnwrapped;

        private void OnDisable() => GameEvents.GiftUnwrapped -= OnGiftUnwrapped;

        private void OnGiftUnwrapped(GiftBox box)
        {
            if (!_hasLocks || --_giftsUntilKey > 0)
                return;

            _giftsUntilKey = RollGifts();
            Count++;
            GameEvents.RaiseKeyFound(box);
            Publish();
        }

        private int RollGifts() => Random.Range(_config.GiftsPerKey.x, _config.GiftsPerKey.y + 1);
    }
}
