using System;
using System.Collections.Generic;
using UnityEngine;

namespace BMX.Core.Pooling
{
    /// <summary>Creates and owns scene-scoped pools. Create pools during loading; keep the returned pool reference for spawning.</summary>
    public sealed class PoolService : IDisposable
    {
        private const int DefaultMaxSize = 256;

        private readonly Transform _root;
        private readonly List<IDisposable> _pools = new List<IDisposable>();

        public PoolService(Transform root)
        {
            _root = root;
        }

        public ComponentPool<T> CreatePool<T>(T prefab, int prewarmCount, int maxSize = DefaultMaxSize) where T : Component
        {
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));

            Transform poolRoot = new GameObject(prefab.name + " Pool").transform;
            poolRoot.SetParent(_root, false);

            var pool = new ComponentPool<T>(prefab, poolRoot, Mathf.Max(1, prewarmCount), Mathf.Max(maxSize, prewarmCount));
            pool.Prewarm(prewarmCount);
            _pools.Add(pool);
            return pool;
        }

        public void Dispose()
        {
            for (int i = 0; i < _pools.Count; i++) _pools[i].Dispose();
            _pools.Clear();
        }
    }
}
