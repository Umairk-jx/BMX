using BMX.Gameplay.Track;
using UnityEngine;

namespace BMX.Gameplay.AI
{
    /// <summary>Per-track AI lanes: a racing line (sideways offset over the track) plus fixed lane offsets around it.</summary>
    [RequireComponent(typeof(TrackPath))]
    public sealed class AIRoute : MonoBehaviour
    {
        [SerializeField, Tooltip("Racing line sideways offset (m) over normalized track distance (0 = start, 1 = end).")]
        private AnimationCurve _racingLine = AnimationCurve.Constant(0f, 1f, 0f);
        [SerializeField, Tooltip("Lane offsets (m) from the racing line; one AI per lane.")]
        private float[] _laneOffsets = { -2.5f, 0f, 2.5f };
        [SerializeField, Min(0f), Tooltip("Lanes stay this far (m) inside the track edge.")]
        private float _edgeMargin = 0.6f;

        private TrackPath _track;

        public int LaneCount => _laneOffsets.Length;
        public TrackPath Track => _track;

        private void Awake()
        {
            TryGetComponent(out _track);
        }

        /// <summary>Target sideways offset (m) for a lane at a track distance, kept inside the track edges.</summary>
        public float LateralAt(float distance, int lane)
        {
            float t = _track.Length > 0f ? Mathf.Clamp01(distance / _track.Length) : 0f;
            float offset = _racingLine.Evaluate(t) + _laneOffsets[Mathf.Clamp(lane, 0, _laneOffsets.Length - 1)];
            float limit = LateralLimit(distance);
            return Mathf.Clamp(offset, -limit, limit);
        }

        /// <summary>Largest sideways offset (m) the AI may target at a track distance (track half width minus the edge margin).</summary>
        public float LateralLimit(float distance) => Mathf.Max(0f, _track.HalfWidthAt(distance) - _edgeMargin);
    }
}
