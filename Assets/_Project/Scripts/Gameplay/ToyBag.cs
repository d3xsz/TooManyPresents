using System.Collections.Generic;
using Noel.Core;

namespace Noel.Gameplay
{
    /// <summary>The toys the player carries. Toys of one kind share their value, so they need only one entry.</summary>
    public sealed class ToyBag
    {
        private struct Entry
        {
            public ToyType Toy;
            public int Count;
            public double Value;
        }

        private readonly GameStats _stats;
        private readonly List<Entry> _entries = new List<Entry>();

        public ToyBag(GameStats stats)
        {
            _stats = stats;
        }

        public int Count { get; private set; }
        public int Capacity => _stats.GetInt(StatId.BagCapacity);
        public bool IsFull => Count >= Capacity;

        /// <summary>The value already contains combo and snowstorm.</summary>
        public void Add(ToyType toy, double value)
        {
            AddEntry(toy, 1, value);
            Publish();
        }

        public bool TryTake(out ToyType toy, out double value)
        {
            toy = null;
            value = 0d;
            if (Count == 0)
                return false;

            int last = _entries.Count - 1;
            Entry entry = _entries[last];
            toy = entry.Toy;
            value = entry.Value / entry.Count;
            entry.Count--;
            entry.Value -= value;
            if (entry.Count > 0)
                _entries[last] = entry;
            else
                _entries.RemoveAt(last);

            Count--;
            Publish();
            return true;
        }

        /// <summary>Repeats the current state for listeners that have just appeared.</summary>
        public void Publish() => GameEvents.RaiseBagChanged(Count, Capacity);

        public void Load(SaveData save, FactoryConfig toys)
        {
            foreach (ToySave saved in save.bag)
            {
                ToyType toy = toys.FindToy(saved.id);
                if (toy != null && saved.count > 0)
                    AddEntry(toy, saved.count, saved.value);
            }
        }

        /// <summary>A toy that is still in the hands is saved as if it were in the bag; null for none.</summary>
        public void Capture(SaveData save, ToyType heldToy, double heldValue)
        {
            save.bag = new ToySave[_entries.Count + (heldToy != null ? 1 : 0)];
            for (int i = 0; i < _entries.Count; i++)
                save.bag[i] = new ToySave { id = _entries[i].Toy.Id, count = _entries[i].Count, value = _entries[i].Value };
            if (heldToy != null)
                save.bag[_entries.Count] = new ToySave { id = heldToy.Id, count = 1, value = heldValue };
        }

        private void AddEntry(ToyType toy, int count, double value)
        {
            Count += count;
            for (int i = 0; i < _entries.Count; i++)
            {
                Entry entry = _entries[i];
                if (entry.Toy != toy)
                    continue;

                entry.Count += count;
                entry.Value += value;
                _entries[i] = entry;
                return;
            }

            _entries.Add(new Entry { Toy = toy, Count = count, Value = value });
        }
    }
}
