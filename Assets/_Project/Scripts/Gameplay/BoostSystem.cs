using System.Collections.Generic;
using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>One boost that is running.</summary>
    public struct ActiveBoost
    {
        public BoostDefinition Definition;
        public float SecondsLeft;
        public int GiftsLeft;

        /// <summary>From 1 at the start to 0.</summary>
        public float Left => Definition.Gifts > 0 ? GiftsLeft / (float)Definition.Gifts : Mathf.Min(1f, SecondsLeft / Definition.Seconds);
    }

    /// <summary>
    /// Runs everything that changes stats beside the upgrades: the boosts for a while and the lasting bonus
    /// of the toy shelf.
    /// </summary>
    public sealed class BoostSystem : MonoBehaviour
    {
        [SerializeField, Tooltip("The ones a save can contain.")]
        private BoostDefinition[] _saved = new BoostDefinition[0];

        private readonly List<ActiveBoost> _active = new List<ActiveBoost>(8);
        private GameStats _stats;
        private EconomySystem _economy;
        private float _toyBonus = 1f;
        private IReadOnlyList<BoostChange> _shelfChanges = System.Array.Empty<BoostChange>();
        private float _walkFactor = 1f;
        private int _giftsOpened;

        public IReadOnlyList<ActiveBoost> Active => _active;

        /// <summary>Called by GameBootstrap once the economy is ready; save is null for a new game.</summary>
        public void Initialize(SaveData save, GameStats stats, EconomySystem economy)
        {
            _stats = stats;
            _economy = economy;
            if (save == null)
                return;

            foreach (BoostSave saved in save.boosts)
            {
                BoostDefinition definition = Find(saved.id);
                if (definition != null)
                    _active.Add(new ActiveBoost { Definition = definition, SecondsLeft = saved.seconds, GiftsLeft = saved.gifts });
            }

            Apply();
        }

        public void Capture(SaveData save)
        {
            var boosts = new List<BoostSave>();
            foreach (ActiveBoost boost in _active)
            {
                if (Find(boost.Definition.Id) != null)
                    boosts.Add(new BoostSave { id = boost.Definition.Id, seconds = boost.SecondsLeft, gifts = boost.GiftsLeft });
            }

            save.boosts = boosts.ToArray();
        }

        /// <summary>The lasting factor for the value of every toy, and the bonuses of the full sets of the shelf.</summary>
        public void SetShelf(float toyFactor, IReadOnlyList<BoostChange> setChanges)
        {
            _toyBonus = toyFactor;
            _shelfChanges = setChanges;
            Apply();
        }

        /// <summary>The lasting factor for the walking speed.</summary>
        public void SetWalkFactor(float factor)
        {
            _walkFactor = factor;
            Apply();
        }

        /// <summary>Adds seconds to one that ends with time, at most its whole length; begins it when it does not run.</summary>
        public void Extend(BoostDefinition definition, float seconds) => Extend(definition, seconds, definition.Seconds);

        /// <summary>Adds seconds to one that runs, or begins it; it lasts at most so many seconds.</summary>
        public void Extend(BoostDefinition definition, float seconds, float most)
        {
            int index = IndexOf(definition);
            if (index < 0)
            {
                _active.Add(new ActiveBoost { Definition = definition, SecondsLeft = Mathf.Min(seconds, most) });
                Apply();
                GameEvents.RaiseBoostStarted(definition);
                return;
            }

            ActiveBoost boost = _active[index];
            boost.SecondsLeft = Mathf.Max(boost.SecondsLeft, Mathf.Min(most, boost.SecondsLeft + seconds));
            _active[index] = boost;
        }

        /// <summary>Beginning one that still runs refills it.</summary>
        public void Begin(BoostDefinition definition)
        {
            if (definition.ToysWorth > 0f)
                _economy.Wallet.Add(CurrencyId.Joy, _economy.JoyOf(definition.ToysWorth));
            if (definition.Lasts)
            {
                int index = IndexOf(definition);
                var boost = new ActiveBoost { Definition = definition, SecondsLeft = definition.Seconds, GiftsLeft = definition.Gifts };
                if (index < 0)
                    _active.Add(boost);
                else
                    _active[index] = boost;
                Apply();
            }

            // It may be longer and stronger because of the changes.
            if (definition.StartsSnowstorm)
                _economy.Snowstorm.Begin();
            GameEvents.RaiseBoostStarted(definition);
        }

        public void End(BoostDefinition definition)
        {
            int index = IndexOf(definition);
            if (index >= 0)
                EndAt(index);
        }

        private void OnEnable() => GameEvents.GiftOpened += OnGiftOpened;

        private void OnDisable() => GameEvents.GiftOpened -= OnGiftOpened;

        // Counted in the next frame, so the last gift still profits whoever hears of it first.
        private void OnGiftOpened(GiftBox box, ToyType toy, double value)
        {
            if (box.IsHeld)
                _giftsOpened++;
        }

        private void Update()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                ActiveBoost boost = _active[i];
                if (boost.Definition.Gifts > 0)
                    boost.GiftsLeft -= _giftsOpened;
                else
                    boost.SecondsLeft -= Time.deltaTime;
                _active[i] = boost;
                if (boost.Left <= 0f)
                    EndAt(i);
            }

            _giftsOpened = 0;
        }

        private void EndAt(int index)
        {
            BoostDefinition definition = _active[index].Definition;
            _active.RemoveAt(index);
            Apply();
            GameEvents.RaiseBoostEnded(definition);
        }

        private void Apply()
        {
            _stats.ResetBoosts();
            _stats.Boost(StatId.ToyValue, StatChange.Multiply, _toyBonus);
            _stats.Boost(StatId.WalkSpeed, StatChange.Multiply, _walkFactor);
            foreach (BoostChange change in _shelfChanges)
                _stats.Boost(change.Stat, change.Change, change.Value);
            foreach (ActiveBoost boost in _active)
            {
                foreach (BoostChange change in boost.Definition.Changes)
                    _stats.Boost(change.Stat, change.Change, boost.Definition.ValueOf(change, _stats));
            }

            GameEvents.RaiseStatsChanged();
        }

        private int IndexOf(BoostDefinition definition)
        {
            for (int i = 0; i < _active.Count; i++)
            {
                if (_active[i].Definition == definition)
                    return i;
            }

            return -1;
        }

        private BoostDefinition Find(string id)
        {
            foreach (BoostDefinition definition in _saved)
            {
                if (definition.Id == id)
                    return definition;
            }

            return null;
        }
    }
}
