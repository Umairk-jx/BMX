using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>
    /// D19 track cross-section (road, curbs, shoulders, walls, skirt) + edge props + sampling settings, swept along a spline by
    /// <see cref="TrackMeshGenerator"/>. Editor-time data; nothing is generated at runtime.
    /// </summary>
    [CreateAssetMenu(menuName = "BMX/Track/Track Profile", fileName = "TrackProfile")]
    public sealed class TrackProfile : ScriptableObject
    {
        [SerializeField, Tooltip("Cross-section strips. Default = the greybox road: one flat strip edge to edge.")]
        private TrackProfileSegment[] _segments = { new TrackProfileSegment(-1f, 1f, 0f, 0f, 0, 8f) };
        [SerializeField] private TrackEdgeProp[] _edgeProps = new TrackEdgeProp[0];

        [Header("Sampling")]
        [SerializeField, Min(0.1f), Tooltip("Longest step (m) between cross-sections on straights.")]
        private float _maxSampleStep = 2f;
        [SerializeField, Range(0.5f, 45f), Tooltip("Largest heading / slope / bank change (deg) between cross-sections.")]
        private float _maxAnglePerStep = 4f;
        [SerializeField, Min(5f), Tooltip("Mesh chunk length (m); each chunk has its own bounds for culling.")]
        private float _chunkLength = 50f;
        [SerializeField, Tooltip("Also generate a MeshCollider per chunk (off: the ride is spline-driven, D1).")]
        private bool _generateCollider;

        [Header("Validation")]
        [SerializeField] private TrackValidationLimits _validation = new TrackValidationLimits();

        public TrackProfileSegment[] Segments => _segments;
        public TrackValidationLimits Validation => _validation ?? (_validation = new TrackValidationLimits());
        public TrackEdgeProp[] EdgeProps => _edgeProps;
        public float MaxSampleStep => _maxSampleStep;
        public float MaxAnglePerStep => _maxAnglePerStep;
        public float ChunkLength => _chunkLength;
        public bool GenerateCollider => _generateCollider;

        /// <summary>Highest material index + 1 (at least 1).</summary>
        public int SubmeshCount
        {
            get
            {
                int count = 1;
                for (int i = 0; i < _segments.Length; i++) count = Mathf.Max(count, _segments[i].MaterialIndex + 1);
                return count;
            }
        }
    }
}
