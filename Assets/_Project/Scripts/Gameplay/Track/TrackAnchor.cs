#if UNITY_EDITOR
using System.Collections.Generic;
#endif
using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>
    /// D19: pins an object to the track by distance / lateral (+ height and yaw offsets). In the Editor the object is re-snapped
    /// (position, slope, bank) whenever its track's spline changes; nothing moves at runtime.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class TrackAnchor : MonoBehaviour
    {
        [SerializeField, Tooltip("Track to follow. Empty = the nearest TrackPath in the parents.")]
        private TrackPath _track;
        [SerializeField, Min(0f), Tooltip("Track distance (m).")]
        private float _distance;
        [SerializeField, Tooltip("Sideways offset from the centre (m), right = positive.")]
        private float _lateral;
        [SerializeField, Tooltip("Offset (m) along the track's up (follows slope and bank).")]
        private float _heightOffset;
        [SerializeField, Range(-180f, 180f), Tooltip("Turn (deg) about the track's up.")]
        private float _yawOffset;

        public float Distance => _distance;
        public float Lateral => _lateral;
        public float HeightOffset => _heightOffset;
        public float YawOffset => _yawOffset;

        /// <summary>The assigned track, else the nearest TrackPath in the parents (Editor / setup use; not per frame).</summary>
        public TrackPath Track => _track != null ? _track : GetComponentInParent<TrackPath>(true);

        /// <summary>World pose of this anchor on <paramref name="track"/> (track length must be cached).</summary>
        public Pose Resolve(TrackPath track)
        {
            Pose pose = track.Evaluate(_distance, _lateral);
            Vector3 up = pose.rotation * Vector3.up;
            return new Pose(pose.position + up * _heightOffset, pose.rotation * Quaternion.Euler(0f, _yawOffset, 0f));
        }

#if UNITY_EDITOR
        private static readonly List<TrackAnchor> EditorInstances = new List<TrackAnchor>();

        /// <summary>Editor: enabled anchors (scenes and Prefab Mode), for re-snapping on spline changes.</summary>
        public static IReadOnlyList<TrackAnchor> EditorAll => EditorInstances;

        private void OnEnable() => EditorInstances.Add(this);

        private void OnDisable() => EditorInstances.Remove(this);
#endif
    }
}
