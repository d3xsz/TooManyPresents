using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>One wish on the board; without a definition the place is empty.</summary>
    public struct Request
    {
        public RequestDefinition Definition;
        public ToyType Toy;
        public int Amount;
        public int Progress;

        /// <summary>The reward is this many keys, or Joy when it is 0.</summary>
        public int Keys;
        public double Joy;

        public bool Exists => Definition != null;
        public bool IsDone => Exists && Progress >= Amount;
    }

    /// <summary>
    /// Three small wishes of the elves. They count by themselves; the player takes the reward at the board,
    /// and a little later there is a new wish in that place.
    /// </summary>
    public sealed class RequestBoard : MonoBehaviour
    {
        public const int Size = 3;

        [SerializeField] private RequestConfig _config;

        private readonly Request[] _requests = new Request[Size];
        private readonly float[] _untilNew = new float[Size];
        private GameStats _stats;
        private EconomySystem _economy;
        private KeyRing _keys;
        private PileConfig _pile;
        private int _floor;

        public ref readonly Request this[int place] => ref _requests[place];

        /// <summary>Called by GameBootstrap once the stats are complete; save is null for a new game.</summary>
        public void Initialize(SaveData save, GameStats stats, EconomySystem economy, KeyRing keys, PileConfig pile, int floor)
        {
            _stats = stats;
            _economy = economy;
            _keys = keys;
            _pile = pile;
            _floor = floor;
            for (int i = 0; save != null && i < save.requests.Length && i < Size; i++)
                _requests[i] = Load(save.requests[i]);
            for (int i = 0; i < Size; i++)
            {
                if (!_requests[i].Exists)
                    _requests[i] = Create();
            }
        }

        public void Capture(SaveData save)
        {
            save.requests = new RequestSave[Size];
            for (int i = 0; i < Size; i++)
            {
                Request request = _requests[i];
                save.requests[i] = !request.Exists ? new RequestSave() : new RequestSave
                {
                    id = request.Definition.Id,
                    toy = request.Toy != null ? request.Toy.Id : string.Empty,
                    amount = request.Amount,
                    progress = request.Progress,
                    keys = request.Keys,
                    joy = request.Joy
                };
            }
        }

        public void Publish()
        {
            for (int i = 0; i < Size; i++)
                GameEvents.RaiseRequestChanged(i);
        }

        /// <summary>Pays the reward of a wish that has come true.</summary>
        public void Claim(int place)
        {
            Request request = _requests[place];
            if (!request.IsDone)
                return;

            _requests[place] = default;
            _untilNew[place] = _config.PauseSeconds;
            if (request.Keys > 0)
                _keys.Add(request.Keys);
            else
                _economy.Wallet.Add(CurrencyId.Joy, request.Joy);
            GameEvents.RaiseRequestClaimed(place);
            GameEvents.RaiseRequestChanged(place);
        }

        private void OnEnable()
        {
            GameEvents.GiftOpened += OnGiftOpened;
            GameEvents.GoldenToyFound += OnGoldenToyFound;
            GameEvents.ComboChanged += OnComboChanged;
            GameEvents.GrindStarted += OnGrindStarted;
            GameEvents.UpgradePurchased += OnUpgradePurchased;
        }

        private void OnDisable()
        {
            GameEvents.GiftOpened -= OnGiftOpened;
            GameEvents.GoldenToyFound -= OnGoldenToyFound;
            GameEvents.ComboChanged -= OnComboChanged;
            GameEvents.GrindStarted -= OnGrindStarted;
            GameEvents.UpgradePurchased -= OnUpgradePurchased;
        }

        private void Update()
        {
            for (int i = 0; i < Size; i++)
            {
                if (_requests[i].Exists)
                    continue;

                _untilNew[i] -= Time.deltaTime;
                if (_untilNew[i] > 0f)
                    continue;

                _requests[i] = Create();
                GameEvents.RaiseRequestChanged(i);
            }
        }

        private void OnGiftOpened(GiftBox box, ToyType toy, double value)
        {
            Count(RequestKind.FindToy, 1, toy);
            if (box.IsBlasted)
                Count(RequestKind.BlastGifts, 1);
            if (!box.IsHeld)
                return;

            Count(RequestKind.OpenByHand, 1);
            if (box.Type.Hops > 0)
                Count(RequestKind.CatchRunners, 1);
            if (box.Type.NeedsKey)
                Count(RequestKind.OpenLocked, 1);
        }

        private void OnGoldenToyFound(GiftBox box) => Count(RequestKind.FindGolden, 1);

        private void OnComboChanged(int count, float multiplier) => Reach(RequestKind.ReachCombo, count);

        private void OnGrindStarted(int toys, float seconds) => Reach(RequestKind.GrindLoad, toys);

        private void OnUpgradePurchased(UpgradeDefinition definition, int newLevel) => Count(RequestKind.BuyUpgrades, 1);

        private void Count(RequestKind kind, int amount, ToyType toy = null)
        {
            for (int i = 0; i < Size; i++)
            {
                if (IsOpen(i, kind) && _requests[i].Toy == toy)
                    SetProgress(i, _requests[i].Progress + amount);
            }
        }

        // Only the best try counts.
        private void Reach(RequestKind kind, int value)
        {
            for (int i = 0; i < Size; i++)
            {
                if (IsOpen(i, kind) && value > _requests[i].Progress)
                    SetProgress(i, value);
            }
        }

        private bool IsOpen(int place, RequestKind kind) =>
            _requests[place].Exists && !_requests[place].IsDone && _requests[place].Definition.Kind == kind;

        private void SetProgress(int place, int progress)
        {
            _requests[place].Progress = Mathf.Min(progress, _requests[place].Amount);
            GameEvents.RaiseRequestChanged(place);
            if (_requests[place].IsDone)
                GameEvents.RaiseRequestDone(place);
        }

        private Request Create()
        {
            RequestDefinition definition;
            do
                definition = _config.Requests[Random.Range(0, _config.Requests.Count)];
            while (!definition.IsPossible(_stats, _floor) || IsOnBoard(definition));

            var request = new Request { Definition = definition };
            ChooseAmount(ref request);
            if (Random.value < _config.KeyShare)
                request.Keys = Random.Range(definition.Keys.x, definition.Keys.y + 1);
            else
                request.Joy = _economy.JoyOf(definition.ToysWorth);
            return request;
        }

        private void ChooseAmount(ref Request request)
        {
            RequestDefinition definition = request.Definition;
            float amount = Random.Range(definition.Amount.x, definition.Amount.y + 1);
            if (definition.Kind == RequestKind.FindToy)
            {
                request.Toy = _pile.Types[_pile.PickType(Random.value)].PickToy(Random.value);
                amount *= _pile.ChanceOf(request.Toy);
            }
            else if (definition.Kind == RequestKind.GrindLoad)
            {
                amount *= _stats.Get(StatId.GrinderCapacity) / 100f;
            }

            request.Amount = Mathf.Max(1, Mathf.RoundToInt(amount / definition.Step)) * definition.Step;
        }

        private bool IsOnBoard(RequestDefinition definition)
        {
            for (int i = 0; i < Size; i++)
            {
                if (_requests[i].Definition == definition)
                    return true;
            }

            return false;
        }

        /// <summary>Empty when the wish cannot come true any more, because its toy stayed on another floor.</summary>
        private Request Load(RequestSave save)
        {
            RequestDefinition definition = null;
            foreach (RequestDefinition candidate in _config.Requests)
            {
                if (candidate.Id == save.id)
                    definition = candidate;
            }

            if (definition == null || IsOnBoard(definition))
                return default;

            var request = new Request
            {
                Definition = definition,
                Toy = string.IsNullOrEmpty(save.toy) ? null : _pile.FindToy(save.toy),
                Amount = save.amount,
                Progress = save.progress,
                Keys = save.keys,
                Joy = save.joy
            };
            bool hasToy = definition.Kind != RequestKind.FindToy || request.Toy != null;
            return hasToy || request.IsDone ? request : default;
        }
    }
}
