using UnityEngine;

namespace BMX.Gameplay.Stunts
{
    /// <summary>
    /// D21 slow motion for a stunt: eases time down to <see cref="TimeScale"/>, holds, eases back (real seconds), and ends early
    /// when the landing is <see cref="EndBeforeLanding"/> game seconds away. Read-only at runtime.
    /// </summary>
    [CreateAssetMenu(menuName = "BMX/Stunts/Slow Motion Profile", fileName = "SlowMo_")]
    public sealed class SlowMotionProfile : ScriptableObject
    {
        [SerializeField, Range(0.05f, 1f), Tooltip("Time scale while holding (1 = no slow motion).")]
        private float _timeScale = 0.35f;
        [SerializeField, Min(0f), Tooltip("Real seconds to ease from 1 down to the time scale.")]
        private float _easeIn = 0.15f;
        [SerializeField, Min(0f), Tooltip("Real seconds at the time scale.")]
        private float _hold = 0.6f;
        [SerializeField, Min(0f), Tooltip("Real seconds to ease back to 1.")]
        private float _easeOut = 0.25f;
        [SerializeField, Tooltip("Ease shape over normalized ease time (0..1 → 0..1). Empty = linear.")]
        private AnimationCurve _easeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField, Min(0f), Tooltip("Game seconds of airtime left when the ease-out starts early. Cover the ease-out so time is " +
                                          "back to normal at touchdown.")]
        private float _endBeforeLanding = 0.35f;
        [SerializeField, Min(0f), Tooltip("Only jumps whose apex is at least this high (m) get slow motion.")]
        private float _minApexHeight = 2.5f;
        [SerializeField, Tooltip("Cinemachine brain runs on real time while active, so the camera keeps its normal damping.")]
        private bool _cameraIgnoresSlowMo = true;
        [SerializeField, Range(0.1f, 1f), Tooltip("Audio pitch at the full time scale (1 = unchanged). Follows the ease.")]
        private float _audioPitch = 0.7f;

        public float TimeScale => _timeScale;
        public float EaseIn => _easeIn;
        public float Hold => _hold;
        public float EaseOut => _easeOut;
        public AnimationCurve EaseCurve => _easeCurve;
        public float EndBeforeLanding => _endBeforeLanding;
        public float MinApexHeight => _minApexHeight;
        public bool CameraIgnoresSlowMo => _cameraIgnoresSlowMo;
        public float AudioPitch => _audioPitch;
    }
}
