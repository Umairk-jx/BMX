using System;
using System.Collections.Generic;
using BMX.Core.Pooling;
using BMX.Gameplay.Track;
using UnityEngine;

namespace BMX.Gameplay.Pickups
{
    /// <summary>
    /// Spawns the level's pickup layout from prewarmed pools, restores it on restart and reports collections.
    /// Ticks the coin magnet; enabled only while the player's Magnet effect is active.
    /// </summary>
    [RequireComponent(typeof(PickupAnimator))]
    public sealed class PickupSpawner : MonoBehaviour
    {
        [SerializeField] private PickupPlacement[] _placements = new PickupPlacement[0];

        private readonly List<Pickup> _spawned = new List<Pickup>();
        private readonly Dictionary<Pickup, ComponentPool<Pickup>> _pools = new Dictionary<Pickup, ComponentPool<Pickup>>();
        private PickupAnimator _animator;
        private Action<Pickup> _onCollected;
        private PickupContext _context;

        /// <summary>Raised after a pickup's effect was applied (burst already playing).</summary>
        public event Action<Pickup> Collected;

        private void Awake() => enabled = false;

        private void Update() => _context.Magnet.Tick(_context.Player, Time.deltaTime);

        private void OnDestroy()
        {
            if (_context == null) return;

            _context.Player.Effects.Started -= OnEffectChanged;
            _context.Player.Effects.Ended -= OnEffectChanged;
        }

        public void Init(TrackPath track, PickupContext context, PoolService pools)
        {
            TryGetComponent(out _animator);
            _context = context;
            context.Player.Effects.Started += OnEffectChanged;
            context.Player.Effects.Ended += OnEffectChanged;
            _onCollected = OnPickupCollected;
            int total = CreatePools(pools);
            _animator.Init(pools, total);

            for (int i = 0; i < _placements.Length; i++)
            {
                PickupPlacement placement = _placements[i];
                if (placement.Prefab == null) continue;

                ComponentPool<Pickup> pool = _pools[placement.Prefab];
                for (int n = 0; n < placement.Count; n++)
                {
                    Pose pose = track.Evaluate(placement.Distance + n * placement.Spacing, placement.Lateral);
                    Pickup pickup = pool.Get(pose.position + pose.up * placement.Height, pose.rotation);
                    pickup.Init(context, _onCollected);
                    context.Magnet.Register(pickup);
                    _spawned.Add(pickup);
                    _animator.Register(pickup);
                }
            }
        }

        public void RestoreAll()
        {
            for (int i = 0; i < _spawned.Count; i++) _spawned[i].Restore();
        }

        private void OnEffectChanged(ActiveEffectId id)
        {
            if (id == ActiveEffectId.Magnet) enabled = _context.Player.Effects.IsActive(ActiveEffectId.Magnet);
        }

        private void OnPickupCollected(Pickup pickup)
        {
            _animator.PlayBurst(pickup.VisualPosition);
            Collected?.Invoke(pickup);
        }

        private int CreatePools(PoolService pools)
        {
            var counts = new Dictionary<Pickup, int>();
            int total = 0;
            for (int i = 0; i < _placements.Length; i++)
            {
                Pickup prefab = _placements[i].Prefab;
                if (prefab == null) continue;

                counts.TryGetValue(prefab, out int count);
                counts[prefab] = count + _placements[i].Count;
                total += _placements[i].Count;
            }

            foreach (KeyValuePair<Pickup, int> entry in counts)
                _pools[entry.Key] = pools.CreatePool(entry.Key, entry.Value);

            _spawned.Capacity = Mathf.Max(_spawned.Capacity, total);
            return total;
        }
    }
}
