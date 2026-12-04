using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    /// <summary>D16 procedural handling feel. Suspension: visual-only spring-damper on the front fork (option A).
    /// Steering: input/speed curves, lateral inertia scaled by tire grip, visual yaw, lean and counter-steer.</summary>
    [CreateAssetMenu(menuName = "BMX/Bike/Bike Handling Settings", fileName = "BikeHandlingSettings")]
    public sealed class BikeHandlingSettings : ScriptableObject
    {
#if UNITY_EDITOR
        /// <summary>Editor only: bumped on every Inspector change so Play-mode consumers can rebuild their models (live tuning).</summary>
        public int EditorVersion { get; private set; }

        private void OnValidate() => EditorVersion++;
#endif

        [Header("Suspension — spring")]
        [SerializeField, Min(1f), Tooltip("Spring stiffness (1/s²). Higher = firmer, faster rebound.")]
        private float _stiffness = 190f;
        [SerializeField, Min(0f), Tooltip("Damping (1/s). ~2·√stiffness = no overshoot.")]
        private float _damping = 11f;
        [SerializeField, Range(0f, 1f), Tooltip("Sag on the ground (0 = fully extended, 1 = bottomed).")]
        private float _restCompression = 0.25f;
        [SerializeField, Range(0f, 1f), Tooltip("Compression the fork extends to in the air.")]
        private float _airCompression = 0f;
        [SerializeField, Min(0.001f), Tooltip("Full fork travel (m) along the fork axis.")]
        private float _travel = 0.10f;

        [Header("Suspension — impulses (compression/s)")]
        [SerializeField, Min(0f)] private float _cleanLandingImpulse = 8f;
        [SerializeField, Min(0f)] private float _roughLandingImpulse = 11f;
        [SerializeField, Min(0f)] private float _failedLandingImpulse = 14f;
        [SerializeField, Min(0f), Tooltip("Any Bike.Bumped (minor hit, rough landing wobble).")]
        private float _bumpImpulse = 2.5f;
        [SerializeField, Min(0f), Tooltip("Minor obstacle hit, added on top of the bump.")]
        private float _obstacleImpulse = 5f;

        [Header("Suspension — track ripple")]
        [SerializeField, Min(0f), Tooltip("Ripple force (compression/s²) at full ripple speed.")]
        private float _rippleStrength = 8f;
        [SerializeField, Min(0.1f), Tooltip("Main ripple wavelength along the track (m).")]
        private float _rippleWavelength = 5f;
        [SerializeField, Min(0.1f), Tooltip("Forward speed (m/s) at which the ripple is at full strength.")]
        private float _rippleFullSpeed = 15f;

        [Header("Suspension — load transfer")]
        [SerializeField, Min(0f), Tooltip("Fork extension per m/s² of forward acceleration (nitro/boost lift).")]
        private float _accelLiftGain = 2f;
        [SerializeField, Min(0f), Tooltip("Deceleration (m/s²) below which the fork does not dip (normal coasting).")]
        private float _decelDipThreshold = 6f;
        [SerializeField, Min(0f), Tooltip("Fork compression per m/s² of deceleration above the threshold.")]
        private float _decelDipGain = 4f;
        [SerializeField, Min(0.1f), Tooltip("Smoothing of the measured acceleration (1/s).")]
        private float _accelFilterRate = 8f;
        [SerializeField, Min(0.1f), Tooltip("How fast frame pitch fades in/out on touchdown/takeoff (1/s).")]
        private float _groundBlendRate = 10f;

        [Header("Suspension — Body upgrade (at full BumpStability)")]
        [SerializeField, Range(0f, 1f), Tooltip("Fraction of every impulse removed at a fully upgraded Body.")]
        private float _bodyImpulseReduction = 0.35f;
        [SerializeField, Min(1f), Tooltip("Damping multiplier at a fully upgraded Body.")]
        private float _bodyDampingBoost = 1.4f;
        [SerializeField, Min(1f), Tooltip("Stiffness multiplier at a fully upgraded Body (1 = unchanged; >1 also shifts bikes whose base stability is above 0).")]
        private float _bodyStiffnessBoost = 1f;

        [Header("Steering — input")]
        [SerializeField, Tooltip("|steer input| 0..1 → shaped input 0..1. Below the diagonal = finer control near centre.")]
        private AnimationCurve _steerInputCurve = new AnimationCurve(new Keyframe(0f, 0f, 0.6f, 0.6f), new Keyframe(1f, 1f, 1.4f, 1.4f));
        [SerializeField, Tooltip("Forward speed / cruise speed → steering authority 0..1 (on top of the low-speed gate).")]
        private AnimationCurve _steerBySpeed = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.6f, 1f), new Keyframe(1.3f, 0.7f));

        [Header("Steering — lateral inertia")]
        [SerializeField, Min(0.01f), Tooltip("× BikeDefinition steer response while sideways speed builds up.")]
        private float _buildUpRate = 1f;
        [SerializeField, Min(0.01f), Tooltip("× BikeDefinition steer response while sideways speed is released or reversed.")]
        private float _releaseRate = 0.6f;
        [SerializeField, Min(0.1f), Tooltip("Max sideways acceleration (m/s²) with base tires.")]
        private float _maxLateralAcceleration = 30f;
        [SerializeField, Min(1f), Tooltip("Tires upgrade: response and max sideways acceleration multiplier at full grip.")]
        private float _fullGripScale = 1.4f;

        [Header("Steering — visuals")]
        [SerializeField, Range(0f, 45f), Tooltip("Max visual yaw (deg) toward the direction of travel.")]
        private float _maxVisualYaw = 12f;
        [SerializeField, Min(0f), Tooltip("Lean (deg) per m/s² of cornering acceleration; clamped by BikeDefinition max lean.")]
        private float _leanGain = 0.8f;
        [SerializeField, Min(0f), Tooltip("Lean and yaw lag time constant (s).")]
        private float _leanLag = 0.12f;
        [SerializeField, Range(0f, 30f), Tooltip("Handlebar counter-steer (deg) on turn-in, opposite to the turn.")]
        private float _counterSteerAngle = 6f;
        [SerializeField, Min(0f), Tooltip("Counter-steer flick duration (s). 0 = off.")]
        private float _counterSteerTime = 0.15f;

        /// <param name="tireGrip">BikeStats.TireGrip (0..1).</param>
        public SteeringTuning ToSteeringTuning(float tireGrip)
        {
            float grip = Mathf.Lerp(1f, _fullGripScale, Mathf.Clamp01(tireGrip));
            return new SteeringTuning(
                _steerInputCurve,
                _steerBySpeed,
                _buildUpRate * grip,
                _releaseRate * grip,
                _maxLateralAcceleration * grip,
                _maxVisualYaw,
                _leanGain,
                _leanLag,
                _counterSteerAngle,
                _counterSteerTime);
        }

        /// <param name="bodyStability">BikeStats.BumpStability (0..1).</param>
        public SuspensionTuning ToSuspensionTuning(float bodyStability)
        {
            float upgrade = Mathf.Clamp01(bodyStability);
            float impulse = 1f - _bodyImpulseReduction * upgrade;
            return new SuspensionTuning(
                _stiffness * Mathf.Lerp(1f, _bodyStiffnessBoost, upgrade),
                _damping * Mathf.Lerp(1f, _bodyDampingBoost, upgrade),
                _restCompression,
                _airCompression,
                _travel,
                _cleanLandingImpulse * impulse,
                _roughLandingImpulse * impulse,
                _failedLandingImpulse * impulse,
                _bumpImpulse * impulse,
                _obstacleImpulse * impulse,
                _rippleStrength * impulse,
                _rippleWavelength,
                _rippleFullSpeed,
                _accelLiftGain,
                _decelDipThreshold,
                _decelDipGain,
                _accelFilterRate,
                _groundBlendRate);
        }
    }
}
