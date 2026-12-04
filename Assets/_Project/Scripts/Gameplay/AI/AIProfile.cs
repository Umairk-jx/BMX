using UnityEngine;

namespace BMX.Gameplay.AI
{
    [CreateAssetMenu(menuName = "BMX/AI/AI Profile", fileName = "AIProfile")]
    public sealed class AIProfile : ScriptableObject
    {
        [Header("Speed")]
        [SerializeField, Min(0f), Tooltip("Speed the AI holds on straights (m/s). Capped by its bike's cruise speed.")]
        private float _baseSpeed = 17f;

        [Header("Corners")]
        [SerializeField, Min(0f), Tooltip("Turn rate ahead (deg/m) above which the AI slows down.")]
        private float _cornerThreshold = 1.2f;
        [SerializeField, Range(0.3f, 1f), Tooltip("Fraction of base speed held through corners.")]
        private float _cornerSpeedFactor = 0.8f;
        [SerializeField, Min(1f), Tooltip("How far ahead (m) the AI looks for corners.")]
        private float _cornerLookahead = 15f;

        [Header("Steering")]
        [SerializeField, Min(0f), Tooltip("Steer per metre of lane error.")]
        private float _steerGain = 0.6f;
        [SerializeField, Min(0f), Tooltip("Steer reduction per m/s of sideways speed (prevents overshoot).")]
        private float _steerDamping = 0.12f;
        [SerializeField, Min(0f), Tooltip("Seconds ahead (× speed) at which the lane target is sampled.")]
        private float _lookaheadTime = 0.5f;

        [Header("Accuracy")]
        [SerializeField, Range(0f, 1f), Tooltip("Cornering accuracy: 1 = holds the lane exactly.")]
        private float _accuracy = 0.8f;
        [SerializeField, Min(0f), Tooltip("Max lane drift (m) at accuracy 0.")]
        private float _driftAmplitude = 1.5f;
        [SerializeField, Min(0.001f), Tooltip("Drift changes per metre travelled (noise frequency).")]
        private float _driftFrequency = 0.04f;

        [Header("Avoidance")]
        [SerializeField, Min(0f), Tooltip("Seconds ahead (× speed) the AI sees obstacles. Lower = reacts later; 0 = never avoids.")]
        private float _avoidanceReaction = 1.2f;
        [SerializeField, Min(0f), Tooltip("Gap (m) kept between the bike's centre and an obstacle's edge.")]
        private float _avoidanceClearance = 0.9f;
        [SerializeField, Range(0.3f, 1f), Tooltip("Fraction of base speed held when a minor obstacle cannot be passed.")]
        private float _blockedSpeedFactor = 0.6f;

        [Header("Ramps + Boost")]
        [SerializeField, Min(0f), Tooltip("Seconds ahead (× speed) the AI looks for ramps and boost pads.")]
        private float _lineUpTime = 1.5f;
        [SerializeField, Range(0f, 1f), Tooltip("Chance to line up for a ramp its lane reaches (1 = always).")]
        private float _rampConsistency = 0.7f;
        [SerializeField, Min(0f), Tooltip("Valid approach: the lane passes within this distance (m) of the ramp's edge.")]
        private float _rampReach = 1.5f;
        [SerializeField, Min(0f), Tooltip("Steers onto a boost pad whose edge is within this distance (m) of its lane.")]
        private float _boostReach = 2f;

        public float LineUpTime => _lineUpTime;
        public float RampConsistency => _rampConsistency;
        public float RampReach => _rampReach;
        public float BoostReach => _boostReach;
        public float AvoidanceReaction => _avoidanceReaction;
        public float AvoidanceClearance => _avoidanceClearance;
        public float BlockedSpeedFactor => _blockedSpeedFactor;
        public float BaseSpeed => _baseSpeed;
        public float CornerThreshold => _cornerThreshold;
        public float CornerSpeedFactor => _cornerSpeedFactor;
        public float CornerLookahead => _cornerLookahead;
        public float SteerGain => _steerGain;
        public float SteerDamping => _steerDamping;
        public float LookaheadTime => _lookaheadTime;
        public float Accuracy => _accuracy;
        public float DriftAmplitude => _driftAmplitude;
        public float DriftFrequency => _driftFrequency;
    }
}
