using System;
using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>D19 prop repeated along the track edge (posts, cones, barriers). Data only; placed by the track builder.</summary>
    [Serializable]
    public struct TrackEdgeProp
    {
        [SerializeField] private GameObject _prefab;
        [SerializeField, Min(0.5f), Tooltip("Distance (m) between props along the track.")]
        private float _spacing;
        [SerializeField] private TrackSide _side;
        [SerializeField, Tooltip("Metres outside the road edge (negative = inside).")]
        private float _offset;

        public TrackEdgeProp(GameObject prefab, float spacing, TrackSide side, float offset)
        {
            _prefab = prefab;
            _spacing = spacing;
            _side = side;
            _offset = offset;
        }

        public GameObject Prefab => _prefab;
        public float Spacing => Mathf.Max(0.5f, _spacing);
        public TrackSide Side => _side;
        public float Offset => _offset;
    }
}
