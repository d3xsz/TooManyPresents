using System;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The single event hub. Gameplay raises, Presentation listens.
    /// Subscribe in OnEnable and unsubscribe in OnDisable.
    /// </summary>
    public static class GameEvents
    {
        /// <summary>The openable the player now looks at, or null.</summary>
        public static event Action<IOpenable> OpenableFocused;

        /// <summary>box, step, totalSteps</summary>
        public static event Action<GiftBox, int, int> GiftOpenStepped;

        /// <summary>The box of the pile the player now looks at, or PileCell.None.</summary>
        public static event Action<PileCell> PileFocused;

        /// <summary>A box has left the pile; the ones above it fall one place.</summary>
        public static event Action<PileCell> PileBoxTaken;

        /// <summary>from, to: a box has rolled from the top of one column onto another.</summary>
        public static event Action<PileCell, PileCell> PileBoxRolled;

        public static event Action<HandsState> HandsChanged;

        /// <summary>A box has just been opened; the economy answers with GiftOpened.</summary>
        public static event Action<GiftBox> GiftUnwrapped;

        /// <summary>The player has opened this box and there is a smaller one in it.</summary>
        public static event Action<GiftBox> InnerBoxFound;

        /// <summary>from, to: a box the player looked at has jumped away.</summary>
        public static event Action<PileCell, PileCell> GiftRanAway;

        /// <summary>A key was in this box.</summary>
        public static event Action<GiftBox> KeyFound;

        /// <summary>keys the player has</summary>
        public static event Action<int> KeysChanged;

        /// <summary>The player wanted a locked box, but has no key.</summary>
        public static event Action LockRefused;

        /// <summary>box, the toy in it, what that toy is worth with all multipliers</summary>
        public static event Action<GiftBox, ToyType, double> GiftOpened;

        /// <summary>The box holds a golden toy; GiftOpened for it follows at once.</summary>
        public static event Action<GiftBox> GoldenToyFound;

        /// <summary>where, boxes: a box has blown up and opens so many of its neighbours.</summary>
        public static event Action<Vector3, int> GiftBlasted;

        /// <summary>The player has put the toy into the bag.</summary>
        public static event Action<ToyType, double> ToyCollected;

        /// <summary>toys, capacity</summary>
        public static event Action<int, int> BagChanged;

        /// <summary>The player wanted another box, but the bag is full.</summary>
        public static event Action BagRefused;

        /// <summary>toy, where it starts; it counts for the grinder right away.</summary>
        public static event Action<ToyType, Vector3> ToyThrown;

        /// <summary>toys waiting in the grinder, capacity</summary>
        public static event Action<int, int> GrinderChanged;

        /// <summary>toys, duration in seconds</summary>
        public static event Action<int, float> GrindStarted;

        /// <summary>toys, Joy</summary>
        public static event Action<int, double> GrindFinished;

        /// <summary>id, newValue, delta</summary>
        public static event Action<CurrencyId, double, double> CurrencyChanged;

        /// <summary>count, multiplier</summary>
        public static event Action<int, float> ComboChanged;

        /// <summary>duration in seconds</summary>
        public static event Action<float> SnowstormStarted;

        public static event Action SnowstormEnded;

        /// <summary>definition, newLevel</summary>
        public static event Action<UpgradeDefinition, int> UpgradePurchased;

        /// <summary>isOpen</summary>
        public static event Action<bool> ShopToggled;

        /// <summary>remaining, total</summary>
        public static event Action<int, int> PileProgressChanged;

        /// <summary>Enough gifts are gone to open the hatch to the next floor, just now or since an earlier session.</summary>
        public static event Action HatchUnlocked;

        /// <summary>The place of the bet in the config.</summary>
        public static event Action<int> SlotBetChosen;

        /// <summary>The bet is paid and the reels turn; the result is already in there.</summary>
        public static event Action<SlotSpin> SlotSpun;

        /// <summary>The last reel stands still and the win is paid.</summary>
        public static event Action<SlotSpin> SlotFinished;

        /// <summary>Not enough Joy for the smallest bet.</summary>
        public static event Action SlotRefused;

        /// <summary>gifts missing; 0 when only the gifts on top of the hatch are in the way</summary>
        public static event Action<int> HatchRefused;

        public static event Action HatchOpened;

        /// <summary>collected, total; also raised once at the start with the saved number</summary>
        public static event Action<int, int> GoldenRibbonCollected;

        /// <summary>The Golden Gift lies open on the pile, just now or since an earlier session.</summary>
        public static event Action GoldenGiftAppeared;

        /// <summary>step, totalSteps</summary>
        public static event Action<int, int> GoldenGiftStepped;

        public static event Action GoldenGiftOpened;

        /// <summary>A lucky box held a second toy; it goes straight to the grinder.</summary>
        public static event Action<GiftBox, ToyType, double> BonusToyFound;

        /// <summary>The player wants to play the whole game again from the start.</summary>
        public static event Action RestartRequested;
        public static event Action<bool> PauseToggled;

        /// <summary>Boosts have changed the stats; upgrades have an event of their own.</summary>
        public static event Action StatsChanged;

        public static event Action<BoostDefinition> BoostStarted;

        public static event Action<BoostDefinition> BoostEnded;

        /// <summary>The three cards are on offer, just now or since an earlier session.</summary>

        /// <summary>The player does not have enough keys for the chest.</summary>


        /// <summary>The giant gift of the floor begins to fall onto the hatch.</summary>
        public static event Action GiantGiftFell;

        public static event Action GiantGiftLanded;

        /// <summary>from 0 to 1</summary>
        public static event Action<float> GiantGiftStepped;

        public static event Action GiantGiftOpened;

        /// <summary>place on the shelf, where the toy starts; it is new there or now golden</summary>
        public static event Action<int, Vector3> ToyShelved;

        /// <summary>A toy for this place of the shelf has turned up; true when it is a golden one.</summary>
        public static event Action<int, bool> ToyFound;

        public static event Action<int> ShelfSetCompleted;
        public static event Action<bool> CollectionBookToggled;
        public static event Action<int, int> CollectionBookTurned;

        /// <summary>A wish on the board has come, gone or made progress.</summary>
        public static event Action<int> RequestChanged;

        /// <summary>It has come true; the reward waits at the board.</summary>
        public static event Action<int> RequestDone;

        public static event Action<int> RequestClaimed;

        public static event Action<FloorEventDefinition> FloorEventStarted;

        public static event Action<FloorEventDefinition> FloorEventEnded;

        /// <summary>The player has hit it; without any hits left it is caught.</summary>
        public static event Action<EventTarget> EventTargetHit;
        public static event Action<EventTarget, Vector3> EventTargetLanded;
        public static event Action<Vector3, double> EventTargetPaid;
        public static event Action<int, int, double> FloorEventScored;

        /// <summary>Paper on the floor, paper in the sack and what the sack holds.</summary>
        public static event Action<int, int, int> TrashChanged;

        public static event Action<TrashHeap> TrashHeapChanged;

        /// <summary>Where the paper was and how much went into the sack.</summary>
        public static event Action<Vector3, int> TrashCollected;

        public static event Action SackRefused;

        /// <summary>True from the moment the paper slows walking down.</summary>
        public static event Action<bool> TrashMessChanged;

        /// <summary>So much paper burnt.</summary>
        /// <summary>Paper, whether it came out of the player's sack, and else where it was thrown from.</summary>
        public static event Action<int, bool, Vector3> StoveFed;

        /// <summary>Opened with an empty sack.</summary>
        public static event Action StoveRefused;

        public static void RaiseOpenableFocused(IOpenable openable) => OpenableFocused?.Invoke(openable);

        public static void RaiseGiftOpenStepped(GiftBox box, int step, int totalSteps) =>
            GiftOpenStepped?.Invoke(box, step, totalSteps);

        public static void RaiseGiftUnwrapped(GiftBox box) => GiftUnwrapped?.Invoke(box);

        public static void RaiseInnerBoxFound(GiftBox box) => InnerBoxFound?.Invoke(box);

        public static void RaiseGiftRanAway(PileCell from, PileCell to) => GiftRanAway?.Invoke(from, to);

        public static void RaiseKeyFound(GiftBox box) => KeyFound?.Invoke(box);

        public static void RaiseKeysChanged(int count) => KeysChanged?.Invoke(count);

        public static void RaiseLockRefused() => LockRefused?.Invoke();

        public static void RaisePileFocused(PileCell cell) => PileFocused?.Invoke(cell);

        public static void RaisePileBoxTaken(PileCell cell) => PileBoxTaken?.Invoke(cell);

        public static void RaisePileBoxRolled(PileCell from, PileCell to) => PileBoxRolled?.Invoke(from, to);

        public static void RaiseHandsChanged(HandsState state) => HandsChanged?.Invoke(state);

        public static void RaiseGiftOpened(GiftBox box, ToyType toy, double value) =>
            GiftOpened?.Invoke(box, toy, value);

        public static void RaiseGoldenToyFound(GiftBox box) => GoldenToyFound?.Invoke(box);

        public static void RaiseGiftBlasted(Vector3 origin, int count) => GiftBlasted?.Invoke(origin, count);

        public static void RaiseSlotBetChosen(int choice) => SlotBetChosen?.Invoke(choice);

        public static void RaiseSlotSpun(SlotSpin spin) => SlotSpun?.Invoke(spin);

        public static void RaiseSlotFinished(SlotSpin spin) => SlotFinished?.Invoke(spin);

        public static void RaiseSlotRefused() => SlotRefused?.Invoke();

        public static void RaiseHatchUnlocked() => HatchUnlocked?.Invoke();

        public static void RaiseHatchRefused(int giftsMissing) => HatchRefused?.Invoke(giftsMissing);

        public static void RaiseHatchOpened() => HatchOpened?.Invoke();

        public static void RaiseToyCollected(ToyType toy, double value) => ToyCollected?.Invoke(toy, value);

        public static void RaiseBagChanged(int count, int capacity) => BagChanged?.Invoke(count, capacity);

        public static void RaiseBagRefused() => BagRefused?.Invoke();

        public static void RaiseToyThrown(ToyType toy, Vector3 from) => ToyThrown?.Invoke(toy, from);

        public static void RaiseGrinderChanged(int loaded, int capacity) => GrinderChanged?.Invoke(loaded, capacity);

        public static void RaiseGrindStarted(int toys, float seconds) => GrindStarted?.Invoke(toys, seconds);

        public static void RaiseGrindFinished(int toys, double joy) => GrindFinished?.Invoke(toys, joy);

        public static void RaiseCurrencyChanged(CurrencyId id, double newValue, double delta) =>
            CurrencyChanged?.Invoke(id, newValue, delta);

        public static void RaiseComboChanged(int count, float multiplier) =>
            ComboChanged?.Invoke(count, multiplier);

        public static void RaiseSnowstormStarted(float duration) => SnowstormStarted?.Invoke(duration);

        public static void RaiseSnowstormEnded() => SnowstormEnded?.Invoke();

        public static void RaiseUpgradePurchased(UpgradeDefinition definition, int newLevel) =>
            UpgradePurchased?.Invoke(definition, newLevel);

        public static void RaiseShopToggled(bool isOpen) => ShopToggled?.Invoke(isOpen);

        public static void RaisePileProgressChanged(int remaining, int total) =>
            PileProgressChanged?.Invoke(remaining, total);

        public static void RaiseGoldenRibbonCollected(int collected, int total) =>
            GoldenRibbonCollected?.Invoke(collected, total);

        public static void RaiseGoldenGiftAppeared() => GoldenGiftAppeared?.Invoke();

        public static void RaiseGoldenGiftStepped(int step, int totalSteps) =>
            GoldenGiftStepped?.Invoke(step, totalSteps);

        public static void RaiseGoldenGiftOpened() => GoldenGiftOpened?.Invoke();

        public static void RaiseBonusToyFound(GiftBox box, ToyType toy, double value) => BonusToyFound?.Invoke(box, toy, value);

        public static void RaiseRestartRequested() => RestartRequested?.Invoke();
        public static void RaisePauseToggled(bool isPaused) => PauseToggled?.Invoke(isPaused);

        public static void RaiseStatsChanged() => StatsChanged?.Invoke();

        public static void RaiseBoostStarted(BoostDefinition definition) => BoostStarted?.Invoke(definition);

        public static void RaiseBoostEnded(BoostDefinition definition) => BoostEnded?.Invoke(definition);




        public static void RaiseGiantGiftFell() => GiantGiftFell?.Invoke();

        public static void RaiseGiantGiftLanded() => GiantGiftLanded?.Invoke();

        public static void RaiseGiantGiftStepped(float progress) => GiantGiftStepped?.Invoke(progress);

        public static void RaiseGiantGiftOpened() => GiantGiftOpened?.Invoke();

        public static void RaiseToyShelved(int place, Vector3 from) => ToyShelved?.Invoke(place, from);

        public static void RaiseToyFound(int place, bool isGolden) => ToyFound?.Invoke(place, isGolden);

        public static void RaiseShelfSetCompleted(int set) => ShelfSetCompleted?.Invoke(set);
        public static void RaiseCollectionBookToggled(bool isOpen) => CollectionBookToggled?.Invoke(isOpen);
        public static void RaiseCollectionBookTurned(int spread, int direction) => CollectionBookTurned?.Invoke(spread, direction);

        public static void RaiseRequestChanged(int place) => RequestChanged?.Invoke(place);

        public static void RaiseRequestDone(int place) => RequestDone?.Invoke(place);

        public static void RaiseRequestClaimed(int place) => RequestClaimed?.Invoke(place);

        public static void RaiseFloorEventStarted(FloorEventDefinition definition) => FloorEventStarted?.Invoke(definition);

        public static void RaiseFloorEventEnded(FloorEventDefinition definition) => FloorEventEnded?.Invoke(definition);

        public static void RaiseEventTargetHit(EventTarget target) => EventTargetHit?.Invoke(target);
        public static void RaiseEventTargetLanded(EventTarget target, Vector3 at) => EventTargetLanded?.Invoke(target, at);
        public static void RaiseEventTargetPaid(Vector3 at, double joy) => EventTargetPaid?.Invoke(at, joy);
        public static void RaiseFloorEventScored(int caught, int count, double joy) => FloorEventScored?.Invoke(caught, count, joy);

        public static void RaiseTrashChanged(int onFloor, int inSack, int capacity) => TrashChanged?.Invoke(onFloor, inSack, capacity);

        public static void RaiseTrashHeapChanged(TrashHeap heap) => TrashHeapChanged?.Invoke(heap);

        public static void RaiseTrashCollected(Vector3 place, int paper) => TrashCollected?.Invoke(place, paper);

        public static void RaiseSackRefused() => SackRefused?.Invoke();

        public static void RaiseTrashMessChanged(bool isMessy) => TrashMessChanged?.Invoke(isMessy);

        public static void RaiseStoveFed(int paper, bool byPlayer, Vector3 from) => StoveFed?.Invoke(paper, byPlayer, from);

        public static void RaiseStoveRefused() => StoveRefused?.Invoke();

        // Statics survive between Play sessions when domain reload is off.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetListeners()
        {
            OpenableFocused = null;
            GiftOpenStepped = null;
            GiftUnwrapped = null;
            InnerBoxFound = null;
            GiftRanAway = null;
            KeyFound = null;
            KeysChanged = null;
            LockRefused = null;
            PileFocused = null;
            PileBoxTaken = null;
            PileBoxRolled = null;
            HandsChanged = null;
            GiftOpened = null;
            GoldenToyFound = null;
            GiftBlasted = null;
            SlotBetChosen = null;
            SlotSpun = null;
            SlotFinished = null;
            SlotRefused = null;
            HatchUnlocked = null;
            HatchRefused = null;
            HatchOpened = null;
            ToyCollected = null;
            BagChanged = null;
            BagRefused = null;
            ToyThrown = null;
            GrinderChanged = null;
            GrindStarted = null;
            GrindFinished = null;
            CurrencyChanged = null;
            ComboChanged = null;
            SnowstormStarted = null;
            SnowstormEnded = null;
            UpgradePurchased = null;
            ShopToggled = null;
            PileProgressChanged = null;
            GoldenRibbonCollected = null;
            GoldenGiftAppeared = null;
            GoldenGiftStepped = null;
            GoldenGiftOpened = null;
            BonusToyFound = null;
            RestartRequested = null;
            PauseToggled = null;
            StatsChanged = null;
            BoostStarted = null;
            BoostEnded = null;
            GiantGiftFell = null;
            GiantGiftLanded = null;
            GiantGiftStepped = null;
            GiantGiftOpened = null;
            ToyShelved = null;
            ToyFound = null;
            ShelfSetCompleted = null;
            CollectionBookToggled = null;
            CollectionBookTurned = null;
            RequestChanged = null;
            RequestDone = null;
            RequestClaimed = null;
            FloorEventStarted = null;
            FloorEventEnded = null;
            EventTargetHit = null;
            EventTargetLanded = null;
            EventTargetPaid = null;
            FloorEventScored = null;
            TrashChanged = null;
            TrashHeapChanged = null;
            TrashCollected = null;
            SackRefused = null;
            TrashMessChanged = null;
            StoveFed = null;
            StoveRefused = null;
        }
    }
}
