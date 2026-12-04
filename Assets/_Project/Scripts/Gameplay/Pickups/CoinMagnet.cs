using System.Collections.Generic;
using BMX.Gameplay.Bikes;
using UnityEngine;

namespace BMX.Gameplay.Pickups
{
    /// <summary>
    /// Pulls uncollected coin pickups within the radius towards the player and collects them on arrival.
    /// OverlapSphereNonAlloc into a fixed buffer + collider→pickup lookup built at spawn: no allocations per tick.
    /// </summary>
    public sealed class CoinMagnet
    {
        private const int MaxHits = 32;
        private const float CollectDistance = 0.5f;

        private readonly Collider[] _hits = new Collider[MaxHits];
        private readonly Dictionary<Collider, Pickup> _pickups = new Dictionary<Collider, Pickup>();
        private float _radius;
        private float _pullSpeed;
        private float _height;

        public void Register(Pickup pickup) => _pickups[pickup.Trigger] = pickup;

        /// <param name="height">Aim point above the rider's root (m), roughly the pickup height.</param>
        public void Configure(float radius, float pullSpeed, float height)
        {
            _radius = radius;
            _pullSpeed = pullSpeed;
            _height = height;
        }

        public void Tick(Bike player, float deltaTime)
        {
            Transform rider = player.transform;
            Vector3 target = rider.position + rider.up * _height;
            int count = Physics.OverlapSphereNonAlloc(target, _radius, _hits, ~0, QueryTriggerInteraction.Collide);
            float step = _pullSpeed * deltaTime;

            for (int i = 0; i < count; i++)
            {
                if (!_pickups.TryGetValue(_hits[i], out Pickup pickup) || pickup.IsCollected || pickup.CoinValue <= 0) continue;

                if (pickup.PullTowards(target, step) <= CollectDistance) pickup.OnBikeContact(player);
            }
        }
    }
}
