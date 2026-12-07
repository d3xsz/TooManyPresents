using Noel.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Noel.Gameplay
{
    /// <summary>
    /// Knows on which floor the player is and leads to the next one. Every floor is the same scene,
    /// loaded again with the pile and the looks of that floor.
    /// </summary>
    public sealed class FloorSystem : MonoBehaviour
    {
        [SerializeField] private FactoryConfig _config;
        [SerializeField] private AutoSave _autoSave;

        private GiftPile _pile;
        private bool _isLeaving;
        private int _openedBefore;

        public FactoryConfig Config => _config;
        public int Index { get; private set; }
        public FloorConfig Current => _config.Floors[Index];
        public FloorConfig Next => _config.Floors[Index + 1];
        public bool IsLast => Index == _config.Floors.Count - 1;

        /// <summary>The player has just jumped down and is still in the air.</summary>
        public bool IsArriving { get; private set; }

        /// <summary>Gifts opened in this game, on all floors.</summary>
        public int GiftsOpened => _openedBefore + _pile.Total - _pile.Remaining;

        /// <summary>Called by GameBootstrap before everything else; save is null for a new game.</summary>
        public void Initialize(SaveData save, GiftPile pile)
        {
            _pile = pile;
            if (save == null)
                return;

            Index = Mathf.Clamp(save.floor, 0, _config.Floors.Count - 1);
            IsArriving = save.arriving;
            _openedBefore = save.openedBefore;
        }

        /// <summary>Has to come last, because leaving replaces the pile in the save with the next one.</summary>
        public void Capture(SaveData save)
        {
            save.floor = Index;
            save.arriving = IsArriving;
            save.openedBefore = _openedBefore;
            if (!_isLeaving)
                return;

            save.floor = Index + 1;
            save.arriving = true;
            save.openedBefore = GiftsOpened;
            save.pile = string.Empty;
            save.giftsLeft = Next.Pile.TotalGifts;
            save.goldenSeed = 0;
            save.giantOpened = false;
            save.trash = System.Array.Empty<TrashSave>();
        }

        /// <summary>From now on the game goes on one floor below, also if the player quits during the fall.</summary>
        public void Leave()
        {
            if (IsLast || _isLeaving)
                return;

            _isLeaving = true;
            _autoSave.SaveNow();
        }

        public void LoadNext() => SceneManager.LoadScene(gameObject.scene.name);

        public void FinishArrival() => IsArriving = false;
    }
}
