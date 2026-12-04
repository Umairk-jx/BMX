using System;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace BMX.Core.Pooling
{
    /// <summary>Pool of prefab instances. Items spawn inactive under the pool root; <see cref="IPoolable"/> callbacks fire on Get/Release.</summary>
    public sealed class ComponentPool<T> : IDisposable where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _root;
        private readonly ObjectPool<T> _pool;

        public ComponentPool(T prefab, Transform root, int defaultCapacity, int maxSize)
        {
            _prefab = prefab;
            _root = root;
            _pool = new ObjectPool<T>(CreateItem, null, OnReleaseItem, DestroyItem, Application.isEditor, defaultCapacity, maxSize);
        }

        public int CountActive => _pool.CountActive;
        public int CountInactive => _pool.CountInactive;

        public T Get(Vector3 position, Quaternion rotation)
        {
            T item = _pool.Get();
            item.transform.SetPositionAndRotation(position, rotation);
            item.gameObject.SetActive(true);
            if (item is IPoolable poolable) poolable.OnSpawn();
            return item;
        }

        public void Release(T item) => _pool.Release(item);

        public void Prewarm(int count)
        {
            int missing = count - _pool.CountInactive;
            if (missing <= 0) return;

            var buffer = new T[missing];
            for (int i = 0; i < missing; i++) buffer[i] = _pool.Get();
            for (int i = 0; i < missing; i++) _pool.Release(buffer[i]);
        }

        public void Dispose() => _pool.Dispose();

        private T CreateItem()
        {
            T item = Object.Instantiate(_prefab, _root);
            item.gameObject.SetActive(false);
            return item;
        }

        private static void OnReleaseItem(T item)
        {
            if (!item.gameObject.activeSelf) return;
            if (item is IPoolable poolable) poolable.OnDespawn();
            item.gameObject.SetActive(false);
        }

        private static void DestroyItem(T item)
        {
            if (item != null) Object.Destroy(item.gameObject);
        }
    }
}
