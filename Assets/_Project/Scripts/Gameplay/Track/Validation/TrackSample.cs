using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>Track frame at one distance, in degrees: heading (yaw), pitch (+ = uphill) and bank (roll, + = right side up).</summary>
    public readonly struct TrackSample
    {
        public TrackSample(float distance, float heading, float pitch, float bank, float halfWidth)
        {
            Distance = distance;
            Heading = heading;
            Pitch = pitch;
            Bank = bank;
            HalfWidth = halfWidth;
        }

        public float Distance { get; }
        public float Heading { get; }
        public float Pitch { get; }
        public float Bank { get; }
        public float HalfWidth { get; }

        /// <summary>From a TrackPath pose (rotation = LookRotation(forward, up)).</summary>
        public static TrackSample FromPose(float distance, Pose pose, float halfWidth)
        {
            Vector3 forward = pose.rotation * Vector3.forward;
            Vector3 right = pose.rotation * Vector3.right;
            float heading = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            float bank = Mathf.Asin(Mathf.Clamp(right.y, -1f, 1f)) * Mathf.Rad2Deg;
            return new TrackSample(distance, heading, pitch, bank, halfWidth);
        }
    }
}
