using UnityEngine;

namespace BMX.Gameplay.Nitro
{
    [CreateAssetMenu(menuName = "BMX/Nitro/Nitro Settings", fileName = "NitroSettings")]
    public sealed class NitroSettings : ScriptableObject
    {
        [SerializeField, Min(1f), Tooltip("Tank capacity. Races start full.")]
        private float _max = 100f;
        [SerializeField, Min(0f), Tooltip("Charge regained per second while not boosting.")]
        private float _rechargeRate = 8f;
        [SerializeField, Min(0f), Tooltip("Charge spent per activation. Clamped to max.")]
        private float _activationCost = 35f;
        [SerializeField, Min(0f), Tooltip("Speed (m/s) allowed above cruise while boosting.")]
        private float _boostSpeed = 8f;
        [SerializeField, Min(0.1f), Tooltip("Acceleration (m/s²) toward the boosted cap. Applies even without throttle.")]
        private float _acceleration = 20f;
        [SerializeField, Min(0f), Tooltip("Boost pad fallback when nitro cannot fire: speed added and allowed above cruise (m/s).")]
        private float _padFallbackSpeed = 5f;
        [SerializeField, Min(0f), Tooltip("Boost pad fallback: how long the raised speed cap lasts (s).")]
        private float _padFallbackDuration = 1f;

        public float Max => _max;
        public float PadFallbackSpeed => _padFallbackSpeed;
        public float PadFallbackDuration => _padFallbackDuration;
        public float RechargeRate => _rechargeRate;
        public float ActivationCost => _activationCost;
        public float BoostSpeed => _boostSpeed;
        public float Acceleration => _acceleration;

        private void OnValidate() => _activationCost = Mathf.Min(_activationCost, _max);
    }
}
