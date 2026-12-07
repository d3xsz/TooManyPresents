using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The single entry point of the Factory scene. Awake sets the systems up in order before any
    /// other script runs; Start then publishes the opening state, when every listener is ready.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private FloorSystem _floors;
        [SerializeField] private GiftBlast _blast;
        [SerializeField] private KeyRing _keys;
        [SerializeField] private EconomySystem _economy;
        [SerializeField] private UpgradeSystem _upgrades;
        [SerializeField] private BoostSystem _boosts;
        [SerializeField] private FloorEventSystem _events;
        [SerializeField] private PlayTime _playTime;
        [SerializeField] private AutoSave _autoSave;

        [Header("Set on the instance in the scene")]
        [SerializeField] private GiftPile _pile;
        [SerializeField] private PlayerController _player;
        [SerializeField] private GiftInteractor _interactor;
        [SerializeField] private GiftHands _hands;
        [SerializeField] private ToyGrinder _grinder;
        [SerializeField] private ToyConveyor _conveyor;
        [SerializeField] private SlotMachine _slot;
        [SerializeField] private RequestBoard _requests;
        [SerializeField] private ToyShelf _shelf;
        [SerializeField, Tooltip("In the order in which they are hired.")]
        private ElfHelper[] _elves;
        [SerializeField] private GoldenGiftController _golden;
        [SerializeField] private ChimneyHatch _hatch;
        [SerializeField] private GiantGift _giant;
        [SerializeField] private PaperTrash _trash;
        [SerializeField] private Stove _stove;
        [SerializeField] private TrashElf _sweeper;

        private void Awake()
        {
            var service = new SaveService(SaveService.DefaultPath);
            SaveData save = service.Load();
            var stats = new GameStats();

            _playTime.Initialize(save);
            _floors.Initialize(save, _pile);
            FloorConfig floor = _floors.Current;
            _economy.Initialize(save, stats, _floors.Config, floor);
            _upgrades.Initialize(save, _economy.Wallet, stats, _floors.Index + 1);
            _boosts.Initialize(save, stats, _economy);
            _shelf.Initialize(save, _boosts);
            _trash.Initialize(save, _boosts, stats);
            _stove.Initialize(_trash, _boosts, stats);
            _sweeper.Initialize(stats);
            _economy.ApplyStats();
            _pile.Initialize(save, floor.Pile);
            _keys.Initialize(save, _pile);
            _player.Initialize(stats);
            _interactor.Initialize(stats, _grinder);
            _hands.Initialize(stats, _pile, _economy.Bag, _keys, floor.Toughness);
            _blast.Initialize(stats);
            _grinder.Initialize(save, stats, _economy.Bag);
            _conveyor.Initialize(stats, _economy.Bag, _grinder);
            _slot.Initialize(save, stats, _economy.Wallet, _economy.Snowstorm);
            _requests.Initialize(save, stats, _economy, _keys, floor.Pile, _floors.Index);
            _events.Initialize(floor.Event, _economy, _boosts, _keys);
            for (int i = 0; i < _elves.Length; i++)
                _elves[i].Initialize(stats, i);
            _golden.Initialize(save, _floors.IsLast);
            _giant.Initialize(save, stats, _economy, _keys, floor.Toughness);
            _hatch.Initialize(_floors.IsLast);
            _autoSave.Initialize(service, Capture);
        }

        private void OnEnable() => GameEvents.RestartRequested += OnRestartRequested;

        private void OnDisable() => GameEvents.RestartRequested -= OnRestartRequested;

        private void OnRestartRequested() => _autoSave.StartOver();

        private void Start()
        {
            _economy.Wallet.Publish();
            _economy.Bag.Publish();
            _grinder.Publish();
            _pile.Publish();
            _keys.Publish();
            _golden.Publish();
            _requests.Publish();
            _trash.Publish();
        }

        private void Capture(SaveData save)
        {
            _playTime.Capture(save);
            _economy.Capture(save);
            _slot.Capture(save);
            _economy.Bag.Capture(save, _hands.Toy, _hands.ToyValue);
            _upgrades.Service.Capture(save);
            _pile.Capture(save);
            _keys.Capture(save, _hands.Box);
            _grinder.Capture(save);
            _conveyor.Capture(save);
            _golden.Capture(save);
            _boosts.Capture(save);
            _shelf.Capture(save);
            _requests.Capture(save);
            _giant.Capture(save);
            _trash.Capture(save);
            _floors.Capture(save);
        }
    }
}
