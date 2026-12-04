using System;
using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>Per-ramp flight tuning. Flight distance and arc height scale with approach speed between min and max speed.</summary>
    [Serializable]
    public sealed class RampFlightPath
    {
        [SerializeField, Min(0.5f), Tooltip("Approach speed (m/s) for the shortest jump. Slower riders are carried at this speed.")]
        private float _minSpeed = 8f;
        [SerializeField, Min(0.5f), Tooltip("Approach speed (m/s) for the longest jump. Faster approaches are clamped.")]
        private float _maxSpeed = 24f;
        [SerializeField, Min(0.5f), Tooltip("Flight distance (m) from lip to touchdown at min speed.")]
        private float _minFlightDistance = 10f;
        [SerializeField, Min(0.5f), Tooltip("Flight distance (m) from lip to touchdown at max speed. Keep the landing corridor this long.")]
        private float _maxFlightDistance = 25f;
        [SerializeField, Min(0f), Tooltip("Extra arc height (m) above the lip-to-ground line at min speed.")]
        private float _minArcHeight = 1f;
        [SerializeField, Min(0f), Tooltip("Extra arc height (m) above the lip-to-ground line at max speed.")]
        private float _maxArcHeight = 4f;
        [SerializeField, Tooltip("Arc shape over normalized flight (0 = lip, 1 = touchdown). Must start and end at 0, peak at 1.")]
        private AnimationCurve _arc = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 4f),
            new Keyframe(0.5f, 1f, 0f, 0f),
            new Keyframe(1f, 0f, -4f, 0f));

        public RampJump Plan(float approachSpeed, float faceLength, float lipHeight, bool stuntEnabled)
        {
            float speed = Mathf.Max(approachSpeed, _minSpeed);
            float t = Mathf.InverseLerp(_minSpeed, _maxSpeed, speed);
            float distance = Mathf.Lerp(_minFlightDistance, _maxFlightDistance, t);
            float arcHeight = Mathf.Lerp(_minArcHeight, _maxArcHeight, t);
            return new RampJump(_arc, faceLength, lipHeight, distance, arcHeight, speed, stuntEnabled);
        }
    }
}
