using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Gameplay.Track
{
    [RequireComponent(typeof(SplineContainer))]
    public sealed class TrackPath : MonoBehaviour
    {
        [SerializeField, Tooltip("Half of the rideable width (m) over normalized track distance (0 = start, 1 = end).")]
        private AnimationCurve _halfWidth = AnimationCurve.Constant(0f, 1f, 4f);

        private SplineContainer _container;
        private float _length;
        private TrackBuilder _builder;
        private bool _useBuilderWidth;

        public float Length => _length;

        private void Awake() => Cache();

#if UNITY_EDITOR
        /// <summary>Editor: re-reads spline length and width source so the track can be queried outside Play mode (D19 builder).</summary>
        public void EditorRefresh() => Cache();
#endif

        private void Cache()
        {
            TryGetComponent(out _container);
            TryGetComponent(out _builder);
            _length = _container.CalculateLength();
            _useBuilderWidth = _builder != null && _builder.HasWidthData;
        }

        public Pose Evaluate(float distance, float lateral)
        {
            _container.Evaluate(Normalize(distance), out float3 position, out float3 tangent, out float3 up);

            Vector3 forward = math.normalizesafe(tangent, new float3(0f, 0f, 1f));
            Vector3 upVector = math.normalizesafe(up, new float3(0f, 1f, 0f));
            Vector3 right = Vector3.Cross(upVector, forward).normalized;

            return new Pose((Vector3)position + right * lateral, Quaternion.LookRotation(forward, upVector));
        }

        /// <summary>Road half-width (m): the TrackBuilder's width points when it has any (D19), else the half-width curve.</summary>
        public float HalfWidthAt(float distance) =>
            _useBuilderWidth ? _builder.HalfWidthAt(distance) : _halfWidth.Evaluate(Normalize(distance));

        /// <summary>Average heading change (degrees per metre) over [distance, distance + span].</summary>
        public float TurnRate(float distance, float span)
        {
            if (span <= 0f) return 0f;

            _container.Evaluate(Normalize(distance), out _, out float3 tangentA, out _);
            _container.Evaluate(Normalize(distance + span), out _, out float3 tangentB, out _);
            Vector3 a = math.normalizesafe(tangentA, new float3(0f, 0f, 1f));
            Vector3 b = math.normalizesafe(tangentB, new float3(0f, 0f, 1f));
            return Vector3.Angle(a, b) / span;
        }

        private float Normalize(float distance) => _length > 0f ? Mathf.Clamp01(distance / _length) : 0f;
    }
}
