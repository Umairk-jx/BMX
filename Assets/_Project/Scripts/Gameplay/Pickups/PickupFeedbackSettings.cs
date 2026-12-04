using UnityEngine;

namespace BMX.Gameplay.Pickups
{
    /// <summary>Tuning for pickup idle motion, collect bursts, coin-to-HUD flights and the HUD count pop.</summary>
    [CreateAssetMenu(menuName = "BMX/Pickups/Pickup Feedback Settings", fileName = "PickupFeedbackSettings")]
    public sealed class PickupFeedbackSettings : ScriptableObject
    {
        [Header("Idle")]
        [SerializeField, Tooltip("Spin speed (deg/s).")]
        private float _spinSpeed = 180f;
        [SerializeField, Min(0f), Tooltip("Bob amplitude (m).")]
        private float _bobHeight = 0.12f;
        [SerializeField, Min(0f), Tooltip("Bobs per second.")]
        private float _bobFrequency = 1.2f;
        [SerializeField, Tooltip("Bob phase offset between neighbouring pickups (radians) so rows ripple.")]
        private float _bobPhaseStep = 0.6f;

        [Header("Collect burst (world)")]
        [SerializeField, Tooltip("Particle burst played where a pickup is collected. Optional.")]
        private ParticleSystem _burstPrefab;
        [SerializeField, Min(1), Tooltip("Pooled bursts (max playing at once).")]
        private int _burstPoolSize = 8;
        [SerializeField, Min(0.05f), Tooltip("Seconds before a burst returns to the pool.")]
        private float _burstLifetime = 0.8f;

        [Header("Coin flight (HUD)")]
        [SerializeField, Min(1), Tooltip("Pooled coin icons (max in flight at once; extra coins land instantly).")]
        private int _iconPoolSize = 12;
        [SerializeField, Min(0.05f), Tooltip("Seconds from pickup to the HUD counter.")]
        private float _flyDuration = 0.55f;
        [SerializeField, Tooltip("Flight progress easing (0..1 → 0..1).")]
        private AnimationCurve _flyCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField, Tooltip("Sideways arc of the flight (canvas units).")]
        private float _flyArc = 120f;
        [SerializeField, Min(0f)] private float _iconStartScale = 1.2f;
        [SerializeField, Min(0f)] private float _iconEndScale = 0.6f;

        [Header("HUD count pop")]
        [SerializeField, Min(1f)] private float _popScale = 1.3f;
        [SerializeField, Min(0.01f)] private float _popDuration = 0.18f;

        public float SpinSpeed => _spinSpeed;
        public float BobHeight => _bobHeight;
        public float BobFrequency => _bobFrequency;
        public float BobPhaseStep => _bobPhaseStep;
        public ParticleSystem BurstPrefab => _burstPrefab;
        public int BurstPoolSize => _burstPoolSize;
        public float BurstLifetime => _burstLifetime;
        public int IconPoolSize => _iconPoolSize;
        public float FlyDuration => _flyDuration;
        public AnimationCurve FlyCurve => _flyCurve;
        public float FlyArc => _flyArc;
        public float IconStartScale => _iconStartScale;
        public float IconEndScale => _iconEndScale;
        public float PopScale => _popScale;
        public float PopDuration => _popDuration;
    }
}
