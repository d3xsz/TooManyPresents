using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// One line that tells what to do next. The simple hints stop after the first gifts; that the bag
    /// is full, the grinder is ready for toys or a box is special is always said.
    /// </summary>
    public sealed class HandsHint : MonoBehaviour
    {
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private GiftHands _hands;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private FloorSystem _floors;
        [SerializeField] private TextTable _texts;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private UiPunch _punch;
        [SerializeField, Tooltip("Gifts after which the simple hints are no longer needed.")]
        private int _lessons = 12;

        private string _key;
        private bool _isLookingAtPile;
        private bool _isLookingAtLock;
        private bool _isLookingAtRunner;
        private bool _hasKey;
        private IOpenable _openable;
        private string _openableKey;
        private bool _isBagFull;
        private int _opened;

        private void OnEnable()
        {
            GameEvents.PileFocused += OnPileFocused;
            GameEvents.OpenableFocused += OnOpenableFocused;
            GameEvents.TrashChanged += OnTrashChanged;
            GameEvents.CollectionBookToggled += OnBookToggled;
            GameEvents.HandsChanged += OnHandsChanged;
            GameEvents.BagChanged += OnBagChanged;
            GameEvents.BagRefused += OnRefused;
            GameEvents.LockRefused += OnRefused;
            GameEvents.KeysChanged += OnKeysChanged;
            GameEvents.PileProgressChanged += OnPileProgressChanged;
            GameEvents.UpgradePurchased += OnUpgradePurchased;
            Refresh();
        }

        private void OnDisable()
        {
            GameEvents.PileFocused -= OnPileFocused;
            GameEvents.OpenableFocused -= OnOpenableFocused;
            GameEvents.TrashChanged -= OnTrashChanged;
            GameEvents.CollectionBookToggled -= OnBookToggled;
            GameEvents.HandsChanged -= OnHandsChanged;
            GameEvents.BagChanged -= OnBagChanged;
            GameEvents.BagRefused -= OnRefused;
            GameEvents.LockRefused -= OnRefused;
            GameEvents.KeysChanged -= OnKeysChanged;
            GameEvents.PileProgressChanged -= OnPileProgressChanged;
            GameEvents.UpgradePurchased -= OnUpgradePurchased;
        }

        private void OnPileFocused(PileCell cell)
        {
            GiftBoxType type = cell.IsValid ? _hands.Pile.TypeAt(cell) : null;
            _isLookingAtPile = cell.IsValid;
            _isLookingAtLock = cell.IsValid && type.NeedsKey;
            _isLookingAtRunner = cell.IsValid && type.Hops > 0;
            Refresh();
        }

        private void OnOpenableFocused(IOpenable openable)
        {
            _openable = openable;
            _openableKey = KeyOf(openable);
            Refresh();
        }

        // A full or empty sack changes what the paper and the stove ask for.
        private void OnTrashChanged(int onFloor, int inSack, int capacity)
        {
            if (_openable is TrashHeap || _openable is Stove)
                OnOpenableFocused(_openable);
        }

        private void OnBookToggled(bool isOpen)
        {
            if (_openable is CollectionBook)
                OnOpenableFocused(_openable);
        }

        private static string KeyOf(IOpenable openable)
        {
            switch (openable)
            {
                case ToyGrinder _: return "hint.grinder";
                case ChimneyHatch hatch when hatch.IsUnlocked: return hatch.IsFree ? "hint.hatch" : "hatch.covered";
                case SlotMachine _: return "hint.slot";
                case SlotBetButton _: return "hint.slot_bet";
                case RequestNote _: return "hint.request";
                case GiantGift giant: return giant.CanHold ? "hint.giant_hold" : "hint.giant";
                case CollectionBook book: return book.IsOpen ? "hint.book_close" : "hint.book";
                case ShelfPlace place: return place.Shelf.IsGoldenWaiting(place.Index) ? "hint.shelf_golden" : "hint.shelf_put";
                case TrashHeap heap: return heap.Trash.IsSackFull ? "hint.sack_full" : "hint.trash";
                case Stove stove: return stove.HasPaper ? "hint.stove" : "hint.stove_empty";
                case EventTarget target: return target.Event.Hits > 1 ? "hint.target_break" : "hint.target_catch";
                default: return null;
            }
        }

        private void OnHandsChanged(HandsState state) => Refresh();

        private void OnBagChanged(int count, int capacity)
        {
            _isBagFull = count >= capacity;
            Refresh();
        }

        private void OnRefused() => _punch.Play();

        private void OnKeysChanged(int count)
        {
            _hasKey = count > 0;
            Refresh();
        }

        private void OnPileProgressChanged(int remaining, int total) => _opened = total - remaining;

        private void OnUpgradePurchased(UpgradeDefinition definition, int newLevel) => Refresh();

        private void Refresh()
        {
            string key = FindKey();
            if (key == _key)
                return;

            _key = key;
            _label.enabled = key != null;
            if (key != null)
                _label.text = _texts.Get(key);
        }

        private string FindKey()
        {
            if (_openableKey != null)
                return _openableKey;

            bool isLearning = _floors.Index == 0 && _opened < _lessons;
            switch (_hands.State)
            {
                case HandsState.Opening when isLearning:
                    return _hands.CanHold ? "hint.hold" : "hint.tear";
                case HandsState.ShowingToy when isLearning:
                    return "hint.collect";
                case HandsState.Empty when _isBagFull:
                    return "hint.bag_full";
                case HandsState.Empty when _isLookingAtLock:
                    return _hasKey ? "hint.unlock" : "hint.locked";
                case HandsState.Empty when _isLookingAtRunner:
                    return "hint.runner";
                case HandsState.Empty when isLearning && _isLookingAtPile:
                    return "hint.take";
                default:
                    return null;
            }
        }
    }
}
