using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>
    /// §4.2 Boundary: the lateral clamp is the track half-width (applied by bike steering); fail zones mark stretches
    /// with an open edge. The race checks the player against it each tick.
    /// </summary>
    public sealed class Boundary : MonoBehaviour, IBoundary
    {
        [SerializeField] private TrackPath _track;
        [SerializeField, Tooltip("Stretches where riding into the open edge is off course.")]
        private FailZone[] _failZones = new FailZone[0];
        [SerializeField, Min(0f), Tooltip("Distance (m) inside the clamped edge that already counts as touching it.")]
        private float _edgeTolerance = 0.05f;

        public bool IsOffCourse(float distance, float lateral) =>
            BoundaryRule.IsOffCourse(distance, lateral, _track.HalfWidthAt(distance), _edgeTolerance, _failZones);
    }
}
