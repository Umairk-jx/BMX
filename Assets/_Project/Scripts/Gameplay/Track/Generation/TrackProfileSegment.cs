using System;
using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>
    /// One strip of the D19 cross-section, swept along the track. Across: −1..1 = road edge to road edge (scales with the
    /// per-distance half-width); beyond ±1 = metres outside that edge (fixed width, e.g. 1.0..1.3 = 30 cm curb).
    /// Points go "from" → "to"; the face normal is forward × (to − from), so left-to-right faces up and bottom-to-top on the
    /// right edge faces the road.
    /// </summary>
    [Serializable]
    public struct TrackProfileSegment
    {
        [SerializeField, Tooltip("Start across (−1..1 = road, beyond ±1 = metres outside the edge).")]
        private float _fromAcross;
        [SerializeField, Tooltip("End across.")]
        private float _toAcross;
        [SerializeField, Tooltip("Height (m) above the road surface at the start point.")]
        private float _fromHeight;
        [SerializeField, Tooltip("Height (m) at the end point. Equal heights = flat strip; different = wall / skirt / slope.")]
        private float _height;
        [SerializeField, Min(0), Tooltip("Submesh (material slot) of this strip.")]
        private int _materialIndex;
        [SerializeField, Min(0.01f), Tooltip("Metres per UV unit, across (U) and along the track (V).")]
        private float _uvWidth;

        public TrackProfileSegment(float fromAcross, float toAcross, float fromHeight, float height, int materialIndex, float uvWidth)
        {
            _fromAcross = fromAcross;
            _toAcross = toAcross;
            _fromHeight = fromHeight;
            _height = height;
            _materialIndex = materialIndex;
            _uvWidth = uvWidth;
        }

        public float FromAcross => _fromAcross;
        public float ToAcross => _toAcross;
        public float FromHeight => _fromHeight;
        public float Height => _height;
        public int MaterialIndex => Mathf.Max(0, _materialIndex);
        public float UVWidth => Mathf.Max(0.01f, _uvWidth);
    }
}
