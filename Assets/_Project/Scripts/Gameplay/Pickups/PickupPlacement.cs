using System;
using BMX.Gameplay.Track;
using UnityEngine;

namespace BMX.Gameplay.Pickups
{
    /// <summary>A row of identical pickups along the track. With an anchor (D19) the row follows the anchor's distance, lateral and height.</summary>
    [Serializable]
    public sealed class PickupPlacement
    {
        [SerializeField] private Pickup _prefab;
        [SerializeField, Tooltip("Optional. Set: distance, lateral and height come from this anchor (drag it in the Scene).")]
        private TrackAnchor _anchor;
        [SerializeField, Min(0f), Tooltip("Track distance (m) of the first pickup.")]
        private float _distance;
        [SerializeField, Tooltip("Sideways offset from the track centre (m).")]
        private float _lateral;
        [SerializeField, Min(1)] private int _count = 1;
        [SerializeField, Min(0.5f), Tooltip("Gap along the track between pickups in the row (m).")]
        private float _spacing = 3f;
        [SerializeField, Min(0f), Tooltip("Height above the track surface (m).")]
        private float _height = 0.8f;

        public Pickup Prefab => _prefab;
        public float Distance => _anchor != null ? _anchor.Distance : _distance;
        public float Lateral => _anchor != null ? _anchor.Lateral : _lateral;
        public int Count => _count;
        public float Spacing => _spacing;
        public float Height => _anchor != null ? _anchor.HeightOffset : _height;
    }
}
