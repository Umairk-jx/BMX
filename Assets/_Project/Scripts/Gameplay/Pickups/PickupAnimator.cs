using System.Collections.Generic;
using BMX.Core.Pooling;
using UnityEngine;

namespace BMX.Gameplay.Pickups
{
    /// <summary>
    /// The only per-frame driver for pickups: idle spin/bob of every uncollected pickup and recycling of pooled collect bursts.
    /// Zero GC after <see cref="Init"/>.
    /// </summary>
    public sealed class PickupAnimator : MonoBehaviour
    {
        private struct ActiveBurst
        {
            public ParticleSystem System;
            public float ReleaseTime;
        }

        [SerializeField] private PickupFeedbackSettings _settings;

        private readonly List<Pickup> _pickups = new List<Pickup>();
        private readonly List<float> _phases = new List<float>();
        private ComponentPool<ParticleSystem> _burstPool;
        private ActiveBurst[] _bursts = new ActiveBurst[0];
        private int _burstCount;

        public PickupFeedbackSettings Settings => _settings;

        public void Init(PoolService pools, int pickupCapacity)
        {
            _pickups.Capacity = Mathf.Max(_pickups.Capacity, pickupCapacity);
            _phases.Capacity = _pickups.Capacity;

            if (_settings.BurstPrefab == null) return;

            int size = _settings.BurstPoolSize;
            _burstPool = pools.CreatePool(_settings.BurstPrefab, size, size);
            _bursts = new ActiveBurst[size];
        }

        public void Register(Pickup pickup)
        {
            _phases.Add(_pickups.Count * _settings.BobPhaseStep);
            _pickups.Add(pickup);
        }

        public void PlayBurst(Vector3 position)
        {
            if (_burstPool == null || _burstCount == _bursts.Length) return;

            ParticleSystem burst = _burstPool.Get(position, Quaternion.identity);
            burst.Play(true);
            _bursts[_burstCount++] = new ActiveBurst { System = burst, ReleaseTime = Time.time + _settings.BurstLifetime };
        }

        private void Update()
        {
            float time = Time.time;
            AnimateIdle(time);
            RecycleBursts(time);
        }

        private void AnimateIdle(float time)
        {
            if (_pickups.Count == 0) return;

            Quaternion spin = Quaternion.Euler(0f, time * _settings.SpinSpeed, 0f);
            float angular = time * _settings.BobFrequency * 2f * Mathf.PI;
            float height = _settings.BobHeight;

            for (int i = 0; i < _pickups.Count; i++)
            {
                Pickup pickup = _pickups[i];
                if (!pickup.IsCollected) pickup.Animate(spin, Mathf.Sin(angular + _phases[i]) * height);
            }
        }

        private void RecycleBursts(float time)
        {
            for (int i = _burstCount - 1; i >= 0; i--)
            {
                if (time < _bursts[i].ReleaseTime) continue;

                _burstPool.Release(_bursts[i].System);
                _bursts[i] = _bursts[--_burstCount];
                _bursts[_burstCount] = default;
            }
        }
    }
}
