using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.Splines.Interpolators;

namespace BMX.Gameplay.Track
{
    /// <summary>
    /// D19 track builder settings on the track's spline object. Meshes are built and baked in the Editor (TrackBuilderEditor);
    /// nothing is generated at runtime. At runtime it only answers <see cref="HalfWidthAt"/> for TrackPath when width points exist.
    /// </summary>
    [RequireComponent(typeof(SplineContainer))]
    [DisallowMultipleComponent]
    public sealed class TrackBuilder : MonoBehaviour
    {
        public const float DefaultHalfWidth = 4f;

        [SerializeField, Tooltip("Cross-section swept along the spline.")]
        private TrackProfile _profile;
        [SerializeField, Tooltip("Material per profile material index (submesh).")]
        private Material[] _materials = new Material[0];
        [SerializeField, Tooltip("Parent of the Road_xx chunk objects. Empty = a 'RoadChunks' child is created.")]
        private Transform _chunkParent;

        [Header("Width")]
        [SerializeField, Tooltip("Road half-width (m) by track distance (m). No points = TrackPath's half-width curve.")]
        private SplineData<float> _halfWidth = CreateWidthData();

        [Header("Banking")]
        [SerializeField, Tooltip("Editor: roll the spline knots into corners (overwrites manual knot roll). Ride and mesh both follow it.")]
        private bool _autoBank;
        [SerializeField, Min(0f), Tooltip("Bank (deg) per deg/m of turn rate.")]
        private float _autoBankFactor = 2f;
        [SerializeField, Range(0f, 45f), Tooltip("Largest auto-bank angle (deg).")]
        private float _autoBankMaxAngle = 15f;

        [Header("Collision")]
        [SerializeField, Tooltip("Add a MeshCollider per chunk (also on when the profile asks for it). Off: the ride is spline-driven.")]
        private bool _generateCollider;

        [Header("Ground (Editor)")]
        [SerializeField, Tooltip("Layers the road snaps / conforms to.")]
        private LayerMask _groundMask = ~0;
        [SerializeField, Tooltip("Road height (m) above the ground hit.")]
        private float _groundHeightOffset = 0.05f;
        [SerializeField, Tooltip("Snap Knots: also tilt each knot to the ground normal (auto-bank overrides the roll when on).")]
        private bool _alignToGroundNormal;
        [SerializeField, Min(1f), Tooltip("Conform: ground sample spacing (m); knots are added where none is within half of it.")]
        private float _conformStep = 10f;
        [SerializeField, Range(0, 10), Tooltip("Conform: smoothing passes over the sampled heights.")]
        private int _smoothPasses = 2;
        [SerializeField, Range(1f, 60f), Tooltip("Conform: steepest road slope (deg) after smoothing.")]
        private float _groundMaxSlope = 15f;

        private SplineContainer _container;

        public TrackProfile Profile => _profile;
        public Material[] Materials => _materials;
        public Transform ChunkParent => _chunkParent;
        public SplineData<float> HalfWidthData => _halfWidth;
        public bool AutoBank => _autoBank;
        public float AutoBankFactor => _autoBankFactor;
        public float AutoBankMaxAngle => _autoBankMaxAngle;
        public bool GenerateCollider => _generateCollider || (_profile != null && _profile.GenerateCollider);
        public bool HasWidthData => _halfWidth != null && _halfWidth.Count > 0;
        public LayerMask GroundMask => _groundMask;
        public float GroundHeightOffset => _groundHeightOffset;
        public bool AlignToGroundNormal => _alignToGroundNormal;
        public float ConformStep => Mathf.Max(1f, _conformStep);
        public int SmoothPasses => Mathf.Max(0, _smoothPasses);
        public float GroundMaxSlope => _groundMaxSlope;

        private SplineContainer Container
        {
            get
            {
                if (_container == null) TryGetComponent(out _container);
                return _container;
            }
        }

        private void Awake() => TryGetComponent(out _container);

        /// <summary>Half-width (m) at a track distance from the width points (linear between points); default without points.</summary>
        public float HalfWidthAt(float distance)
        {
            if (!HasWidthData) return _halfWidth != null ? _halfWidth.DefaultValue : DefaultHalfWidth;

            return _halfWidth.Evaluate(Container.Spline, distance, PathIndexUnit.Distance, new LerpFloat());
        }

        private static SplineData<float> CreateWidthData() =>
            new SplineData<float> { PathIndexUnit = PathIndexUnit.Distance, DefaultValue = DefaultHalfWidth };

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_halfWidth == null) _halfWidth = CreateWidthData();
            _halfWidth.PathIndexUnit = PathIndexUnit.Distance;
        }
#endif
    }
}
