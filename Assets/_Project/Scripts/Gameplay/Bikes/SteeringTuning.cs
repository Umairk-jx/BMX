using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    /// <summary>D16 steering feel with the Tires upgrade already applied (see <see cref="BikeHandlingSettings"/>).</summary>
    public readonly struct SteeringTuning
    {
        /// <summary>|steer input| 0..1 → shaped input 0..1.</summary>
        public readonly AnimationCurve SteerInputCurve;
        /// <summary>Forward speed / cruise speed → steering authority 0..1.</summary>
        public readonly AnimationCurve SteerBySpeed;
        /// <summary>× BikeStats.SteerResponse while sideways speed grows toward the input (grip included).</summary>
        public readonly float BuildUpRate;
        /// <summary>× BikeStats.SteerResponse while sideways speed falls or reverses (grip included).</summary>
        public readonly float ReleaseRate;
        /// <summary>Sideways acceleration limit (m/s², grip included): the lateral inertia.</summary>
        public readonly float MaxLateralAcceleration;
        public readonly float MaxVisualYaw;
        /// <summary>Lean (deg) per m/s² of cornering acceleration.</summary>
        public readonly float LeanGain;
        /// <summary>Time constant (s) for visual lean and yaw.</summary>
        public readonly float LeanLag;
        public readonly float CounterSteerAngle;
        public readonly float CounterSteerTime;

        public SteeringTuning(
            AnimationCurve steerInputCurve,
            AnimationCurve steerBySpeed,
            float buildUpRate,
            float releaseRate,
            float maxLateralAcceleration,
            float maxVisualYaw,
            float leanGain,
            float leanLag,
            float counterSteerAngle,
            float counterSteerTime)
        {
            SteerInputCurve = steerInputCurve;
            SteerBySpeed = steerBySpeed;
            BuildUpRate = buildUpRate;
            ReleaseRate = releaseRate;
            MaxLateralAcceleration = maxLateralAcceleration;
            MaxVisualYaw = maxVisualYaw;
            LeanGain = leanGain;
            LeanLag = leanLag;
            CounterSteerAngle = counterSteerAngle;
            CounterSteerTime = counterSteerTime;
        }
    }
}
