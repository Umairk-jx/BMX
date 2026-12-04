using System.Collections.Generic;
using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>
    /// §4.8: a level's obstacles sorted by track distance, built once per race. Lookups are a binary search plus a short scan;
    /// no allocation after the build.
    /// </summary>
    public sealed class TrackObstacleIndex
    {
        private readonly List<TrackObstacle> _items = new List<TrackObstacle>();

        public int Count => _items.Count;

        public TrackObstacle this[int index] => _items[index];

        /// <summary>Inserts keeping distance order (equal distances keep insertion order).</summary>
        public void Add(TrackObstacle obstacle) => _items.Insert(FirstAfter(obstacle.Distance), obstacle);

        /// <summary>Index of the first obstacle with Distance ≥ <paramref name="distance"/> (Count when none).</summary>
        public int FirstAtOrAfter(float distance)
        {
            int low = 0, high = _items.Count;
            while (low < high)
            {
                int mid = (low + high) >> 1;
                if (_items[mid].Distance < distance) low = mid + 1;
                else high = mid;
            }

            return low;
        }

        /// <summary>Nearest obstacle in [from, to] that a rider at <paramref name="lateral"/> would touch.</summary>
        public bool TryFindBlocking(float from, float to, float lateral, float clearance, out TrackObstacle obstacle)
        {
            for (int i = FirstAtOrAfter(from); i < _items.Count && _items[i].Distance <= to; i++)
            {
                if (!_items[i].Blocks(lateral, clearance)) continue;

                obstacle = _items[i];
                return true;
            }

            obstacle = default;
            return false;
        }

        /// <summary>Collects every anchored <see cref="Obstacle"/> under <paramref name="scope"/> (once per race, not per frame).</summary>
        public static TrackObstacleIndex Build(Transform scope)
        {
            var index = new TrackObstacleIndex();
            Obstacle[] obstacles = scope.GetComponentsInChildren<Obstacle>(true);
            int unanchored = 0;
            for (int i = 0; i < obstacles.Length; i++)
            {
                if (!obstacles[i].TryGetComponent(out TrackAnchor anchor))
                {
                    unanchored++;
                    continue;
                }

                index.Add(new TrackObstacle(anchor.Distance, anchor.Lateral, obstacles[i].HalfWidth, obstacles[i].Severity));
            }

            if (unanchored > 0)
                Debug.LogWarning($"{nameof(TrackObstacleIndex)}: {unanchored} obstacle(s) under '{scope.name}' have no TrackAnchor; AI ignores them.", scope);
            return index;
        }

        private int FirstAfter(float distance)
        {
            int low = 0, high = _items.Count;
            while (low < high)
            {
                int mid = (low + high) >> 1;
                if (_items[mid].Distance <= distance) low = mid + 1;
                else high = mid;
            }

            return low;
        }
    }
}
