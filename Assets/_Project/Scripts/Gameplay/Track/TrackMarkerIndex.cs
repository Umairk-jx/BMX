using System.Collections.Generic;
using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>§4.8: ramps or boost pads sorted by track distance, built once per race; lookups allocate nothing.</summary>
    public sealed class TrackMarkerIndex
    {
        private const float DefaultHalfWidth = 0.5f;

        private readonly List<TrackMarker> _items = new List<TrackMarker>();

        public int Count => _items.Count;

        public TrackMarker this[int index] => _items[index];

        /// <summary>Inserts keeping distance order (equal distances keep insertion order).</summary>
        public void Add(TrackMarker marker)
        {
            int low = 0, high = _items.Count;
            while (low < high)
            {
                int mid = (low + high) >> 1;
                if (_items[mid].Distance <= marker.Distance) low = mid + 1;
                else high = mid;
            }

            _items.Insert(low, marker);
        }

        /// <summary>Index of the first marker with Distance ≥ <paramref name="distance"/> (Count when none).</summary>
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

        /// <summary>Nearest marker in [from, to] within <paramref name="reach"/> of a line at <paramref name="lateral"/>.</summary>
        public bool TryFindInReach(float from, float to, float lateral, float reach, out int index, out TrackMarker marker)
        {
            for (index = FirstAtOrAfter(from); index < _items.Count && _items[index].Distance <= to; index++)
            {
                if (!_items[index].InReach(lateral, reach)) continue;

                marker = _items[index];
                return true;
            }

            index = -1;
            marker = default;
            return false;
        }

        /// <summary>Every anchored <typeparamref name="T"/> under <paramref name="scope"/> (once per race, not per frame).</summary>
        public static TrackMarkerIndex Build<T>(Transform scope) where T : Component
        {
            var index = new TrackMarkerIndex();
            T[] components = scope.GetComponentsInChildren<T>(true);
            int unanchored = 0;
            for (int i = 0; i < components.Length; i++)
            {
                if (!components[i].TryGetComponent(out TrackAnchor anchor))
                {
                    unanchored++;
                    continue;
                }

                index.Add(new TrackMarker(anchor.Distance, anchor.Lateral, HalfWidthOf(components[i])));
            }

            if (unanchored > 0)
                Debug.LogWarning($"{nameof(TrackMarkerIndex)}: {unanchored} {typeof(T).Name}(s) under '{scope.name}' have no TrackAnchor; AI ignores them.", scope);
            return index;
        }

        /// <summary>Half the sideways size (m): a BoxCollider's local X (the track's right when anchored), else the world bounds.</summary>
        public static float HalfWidthOf(Component component)
        {
            if (component.TryGetComponent(out BoxCollider box)) return Mathf.Abs(box.size.x * component.transform.lossyScale.x) * 0.5f;
            if (!component.TryGetComponent(out Collider solid)) return DefaultHalfWidth;
            Bounds bounds = solid.bounds;
            return Mathf.Max(bounds.extents.x, bounds.extents.z);
        }
    }
}
