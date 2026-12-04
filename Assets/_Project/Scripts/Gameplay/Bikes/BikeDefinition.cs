using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    [CreateAssetMenu(menuName = "BMX/Bike/Bike Definition", fileName = "BikeDefinition")]
    public sealed class BikeDefinition : ScriptableObject
    {
        [Header("Visuals (D17)")]
        [SerializeField, Tooltip("Optional model prefab (root has a BikeVisualRig). Empty = the race's default greybox model.")]
        private BikeVisualRig _modelPrefab;

        [Header("Motor")]
        [SerializeField, Min(0.1f), Tooltip("Top speed while holding (m/s).")]
        private float _cruiseSpeed = 18f;
        [SerializeField, Min(0.1f), Tooltip("Speed gained per second while holding (m/s²).")]
        private float _acceleration = 8f;
        [SerializeField, Min(0.1f), Tooltip("Speed lost per second after release (m/s²).")]
        private float _coastDeceleration = 6f;

        [Header("Steering")]
        [SerializeField, Min(0.1f), Tooltip("Sideways speed at full steer (m/s).")]
        private float _maxLateralSpeed = 6f;
        [SerializeField, Min(0.1f), Tooltip("How fast sideways speed reaches its target (1/s). Higher = snappier, lower = more damped.")]
        private float _steerResponse = 8f;
        [SerializeField, Min(0f), Tooltip("Forward speed (m/s) at which steering reaches full authority. 0 = always full.")]
        private float _fullSteerSpeed = 6f;
        [SerializeField, Range(0f, 45f), Tooltip("Visual lean (deg) at full sideways speed.")]
        private float _maxLeanAngle = 25f;
        [SerializeField, Range(0f, 45f), Tooltip("Visual front-wheel/handlebar turn (deg) at full steer input.")]
        private float _maxSteerAngle = 20f;
        [SerializeField, Min(0.1f), Tooltip("How fast the front wheel turns toward the input (1/s).")]
        private float _steerVisualResponse = 12f;

        [Header("Impacts")]
        [SerializeField, Min(0.1f), Tooltip("Slide-to-stop deceleration after a crash (m/s²).")]
        private float _crashDeceleration = 25f;
        [SerializeField, Range(0f, 30f), Tooltip("Visual wobble roll (deg) right after a minor impact.")]
        private float _wobbleAngle = 12f;
        [SerializeField, Min(0.1f), Tooltip("Wobble oscillations per second.")]
        private float _wobbleFrequency = 3.5f;

        [Header("Upgrade-driven")]
        [SerializeField, Range(0f, 1f), Tooltip("Body upgrade: 0 = full minor-impact speed loss + wobble, 1 = half.")]
        private float _bumpStability = 0.5f;
        [SerializeField, Min(0f), Tooltip("Extra recovery time (s) still counted as a clean landing.")]
        private float _landingTolerance = 0.05f;
        [SerializeField, Min(0f), Tooltip("Nitro boost duration (s).")]
        private float _nitroDuration = 2f;
        [SerializeField, Range(0f, 1f), Tooltip("Tires upgrade: 0 = base grip, 1 = full grip (faster steering response, higher lateral grip).")]
        private float _tireGrip = 0f;

        [Header("Upgrade gains at a fully upgraded branch (D26, player only)")]
        [SerializeField, Min(0f), Tooltip("Tires: cruise speed added (m/s). Grip rises toward 1.")]
        private float _upgradeCruiseSpeedGain = 2f;
        [SerializeField, Min(0f), Tooltip("Body: landing tolerance added (s). Bump stability rises toward 1 (suspension, D16).")]
        private float _upgradeLandingToleranceGain = 0.1f;
        [SerializeField, Min(0f), Tooltip("Nitro: boost duration added (s).")]
        private float _upgradeNitroDurationGain = 1.5f;

        public BikeUpgradeGains UpgradeGains =>
            new BikeUpgradeGains(_upgradeCruiseSpeedGain, _upgradeLandingToleranceGain, _upgradeNitroDurationGain);

        /// <summary>Optional; null means use the default model.</summary>
        public BikeVisualRig ModelPrefab => _modelPrefab;
        public float MaxLeanAngle => _maxLeanAngle;
        public float MaxSteerAngle => _maxSteerAngle;
        public float SteerVisualResponse => _steerVisualResponse;
        public float CrashDeceleration => _crashDeceleration;
        public float WobbleAngle => _wobbleAngle;
        public float WobbleFrequency => _wobbleFrequency;

        public BikeStats ToStats() => new BikeStats(
            _cruiseSpeed,
            _acceleration,
            _coastDeceleration,
            _maxLateralSpeed,
            _steerResponse,
            _fullSteerSpeed,
            _bumpStability,
            _landingTolerance,
            _nitroDuration,
            _tireGrip);
    }
}
