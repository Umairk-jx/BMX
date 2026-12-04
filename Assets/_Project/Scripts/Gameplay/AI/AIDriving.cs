using UnityEngine;

namespace BMX.Gameplay.AI
{
    /// <summary>Pure AI driving rules (unit-tested). No rubber-banding: nothing here depends on other racers.</summary>
    public static class AIDriving
    {
        /// <summary>Steer (-1..1) toward the target lane: proportional to the lateral error, damped by lateral velocity.</summary>
        public static float Steer(float lateral, float lateralVelocity, float targetLateral, float gain, float damping) =>
            Mathf.Clamp((targetLateral - lateral) * gain - lateralVelocity * damping, -1f, 1f);

        /// <summary>Target speed, reduced to baseSpeed × cornerFactor when the turn rate ahead exceeds the threshold.</summary>
        public static float TargetSpeed(float baseSpeed, float turnRate, float cornerThreshold, float cornerFactor) =>
            turnRate > cornerThreshold ? baseSpeed * Mathf.Clamp01(cornerFactor) : baseSpeed;

        /// <summary>Throttle while below the target speed; coast above it.</summary>
        public static bool Throttle(float speed, float targetSpeed) => speed < targetSpeed;

        /// <summary>Obstacle look-ahead (m): speed × reaction time.</summary>
        public static float AvoidanceRange(float speed, float reaction) => Mathf.Max(0f, speed) * Mathf.Max(0f, reaction);

        /// <summary>
        /// Lateral that passes an obstacle with <paramref name="clearance"/>: the side the target already leans to, else the other
        /// side. False when neither fits inside ±<paramref name="limit"/>; then the nearer side, clamped, is returned.
        /// </summary>
        public static bool TryAvoid(float target, float obstacleLateral, float obstacleHalfWidth, float clearance, float limit,
            out float avoidLateral)
        {
            float gap = obstacleHalfWidth + clearance;
            bool right = target >= obstacleLateral;
            float first = right ? obstacleLateral + gap : obstacleLateral - gap;
            float second = right ? obstacleLateral - gap : obstacleLateral + gap;

            if (Mathf.Abs(first) <= limit) avoidLateral = first;
            else if (Mathf.Abs(second) <= limit) avoidLateral = second;
            else
            {
                avoidLateral = Mathf.Clamp(first, -limit, limit);
                return false;
            }

            return true;
        }

        /// <summary>Deterministic 0..1 roll for (seed, index): the same AI decides the same way for the same ramp in a race.</summary>
        public static float Roll01(int seed, int index)
        {
            unchecked
            {
                uint h = (uint)seed * 0x9E3779B1u ^ (uint)index * 0x85EBCA77u;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return (h & 0xFFFFFF) / (float)0x1000000;
            }
        }

        /// <summary>Lines up for a ramp when the roll is below the profile's consistency.</summary>
        public static bool TakesRamp(float consistency, float roll01) => roll01 < Mathf.Clamp01(consistency);

        /// <summary>Line imprecision (m): 0 at accuracy 1, up to ±amplitude at accuracy 0. noise01 is a 0..1 sample.</summary>
        public static float LineError(float accuracy, float amplitude, float noise01) =>
            (1f - Mathf.Clamp01(accuracy)) * amplitude * (Mathf.Clamp01(noise01) * 2f - 1f);
    }
}
