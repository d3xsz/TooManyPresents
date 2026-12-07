using System;
using System.Collections.Generic;

namespace Noel.Core
{
    /// <summary>Simple reuse pool. Prewarm it at load so play time stays allocation free.</summary>
    public sealed class ObjectPool<T> where T : class
    {
        private readonly Stack<T> _inactive;
        private readonly Func<T> _create;
        private readonly Action<T> _onGet;
        private readonly Action<T> _onRelease;

        public ObjectPool(Func<T> create, Action<T> onGet = null, Action<T> onRelease = null, int prewarm = 0)
        {
            _create = create ?? throw new ArgumentNullException(nameof(create));
            _onGet = onGet;
            _onRelease = onRelease;
            _inactive = new Stack<T>(prewarm);

            for (int i = 0; i < prewarm; i++)
                Release(_create());
        }

        public int InactiveCount => _inactive.Count;

        public T Get()
        {
            T item = _inactive.Count > 0 ? _inactive.Pop() : _create();
            _onGet?.Invoke(item);
            return item;
        }

        public void Release(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));
#if UNITY_EDITOR
            if (_inactive.Contains(item))
                throw new InvalidOperationException("Item was already released to the pool.");
#endif
            _onRelease?.Invoke(item);
            _inactive.Push(item);
        }
    }
}
