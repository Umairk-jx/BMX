using UnityEngine;

namespace BMX.Gameplay.Cameras
{
    [CreateAssetMenu(menuName = "BMX/Camera/Camera Profile", fileName = "CameraProfile")]
    public sealed class CameraProfile : ScriptableObject
    {
        [Header("Framing")]
        [SerializeField, Tooltip("Camera offset from the rider in rider-local space (m).")]
        private Vector3 _followOffset = new Vector3(0f, 3.5f, -7f);
        [SerializeField, Tooltip("Aim point offset in rider-local space (m). Positive Z looks ahead along the route.")]
        private Vector3 _lookAtOffset = new Vector3(0f, 1.2f, 3f);
        [SerializeField, Tooltip("Aim damping (x = horizontal, y = vertical), seconds.")]
        private Vector2 _aimDamping = new Vector2(0.4f, 0.3f);

        [Header("Speed blend")]
        [SerializeField, Min(0.1f), Tooltip("Speed (m/s) treated as 'fast' (blend = 1). Set near max speed incl. nitro.")]
        private float _referenceSpeed = 24f;
        [SerializeField, Min(0.1f), Tooltip("How quickly the speed blend follows the real speed (1/s). Lower = smoother transitions.")]
        private float _speedResponse = 3f;

        [Header("Damping (slow → fast)")]
        [SerializeField, Tooltip("Position damping (x, y, z) at low speed: gentle, stable smoothing.")]
        private Vector3 _positionDampingSlow = new Vector3(0.5f, 0.3f, 0.6f);
        [SerializeField, Tooltip("Position damping (x, y, z) at high speed / nitro: more responsive tracking.")]
        private Vector3 _positionDampingFast = new Vector3(0.2f, 0.2f, 0.25f);
        [SerializeField, Tooltip("Rotation damping (pitch, yaw, roll) at low speed.")]
        private Vector3 _rotationDampingSlow = new Vector3(0.5f, 1f, 0.5f);
        [SerializeField, Tooltip("Rotation damping (pitch, yaw, roll) at high speed.")]
        private Vector3 _rotationDampingFast = new Vector3(0.3f, 0.5f, 0.3f);
        [SerializeField, Tooltip("Maps speed blend (0..1) to damping blend (0 = slow values, 1 = fast values).")]
        private AnimationCurve _dampingBlend = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Field of view")]
        [SerializeField, Range(30f, 90f)] private float _fovSlow = 55f;
        [SerializeField, Range(30f, 90f)] private float _fovFast = 68f;
        [SerializeField, Tooltip("Maps speed blend (0..1) to FOV blend (0 = slow, 1 = fast).")]
        private AnimationCurve _fovBlend = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Stunt camera (CM_Stunt, D14)")]
        [SerializeField, Tooltip("Camera reaction for jumps without a stunt. Stunts use their own StuntDefinition.cameraMode.")]
        private StuntCameraMode _plainJumpMode = StuntCameraMode.None;
        [SerializeField, Min(0f), Tooltip("Default impulse force for StuntCameraMode.Impulse (start + landing).")]
        private float _stuntImpulseForce = 0.5f;
        [SerializeField, Min(0f), Tooltip("Switch to CM_Stunt when the jump apex is higher than this above the track (m).")]
        private float _stuntApexThreshold = 2.5f;
        [SerializeField, Min(0f), Tooltip("Return to CM_Ride this many seconds before touchdown.")]
        private float _returnLeadTime = 0.35f;
        [SerializeField, Min(0f), Tooltip("Blend time (s) into and out of CM_Stunt.")]
        private float _stuntBlendTime = 0.3f;
        [SerializeField, Tooltip("CM_Stunt offset from the rider in rider-local space (m): side-on, slightly ahead.")]
        private Vector3 _stuntFollowOffset = new Vector3(4.5f, 1.5f, 1.5f);
        [SerializeField, Tooltip("CM_Stunt aim point in rider-local space (m).")]
        private Vector3 _stuntLookAtOffset = new Vector3(0f, 0.8f, 0f);
        [SerializeField, Range(30f, 90f)] private float _stuntFov = 60f;
        [SerializeField, Tooltip("Layers that block the rider ↔ CM_Stunt line of sight (stay on CM_Ride when hit).")]
        private LayerMask _stuntOcclusionMask = ~0;

        [Header("Impact shake (CinemachineImpulseSource)")]
        [SerializeField, Tooltip("Shake direction/amplitude at force 1 (impulse velocity).")]
        private Vector3 _impulseVelocity = new Vector3(0.15f, -0.4f, 0f);
        [SerializeField, Min(0.01f), Tooltip("Impulse length (s).")]
        private float _impulseDuration = 0.25f;
        [SerializeField, Min(0f), Tooltip("Force on a minor obstacle hit, racer bump or rough landing.")]
        private float _bumpImpulseForce = 0.6f;
        [SerializeField, Min(0f), Tooltip("Force when the player knocks down a racer.")]
        private float _knockoutImpulseForce = 1f;

        public Vector3 FollowOffset => _followOffset;
        public Vector3 LookAtOffset => _lookAtOffset;
        public Vector2 AimDamping => _aimDamping;
        public float ReferenceSpeed => _referenceSpeed;
        public float SpeedResponse => _speedResponse;
        public Vector3 PositionDampingSlow => _positionDampingSlow;
        public Vector3 PositionDampingFast => _positionDampingFast;
        public Vector3 RotationDampingSlow => _rotationDampingSlow;
        public Vector3 RotationDampingFast => _rotationDampingFast;
        public AnimationCurve DampingBlend => _dampingBlend;
        public float FovSlow => _fovSlow;
        public float FovFast => _fovFast;
        public AnimationCurve FovBlend => _fovBlend;
        public StuntCameraMode PlainJumpMode => _plainJumpMode;
        public float StuntImpulseForce => _stuntImpulseForce;
        public float StuntApexThreshold => _stuntApexThreshold;
        public float ReturnLeadTime => _returnLeadTime;
        public float StuntBlendTime => _stuntBlendTime;
        public Vector3 StuntFollowOffset => _stuntFollowOffset;
        public Vector3 StuntLookAtOffset => _stuntLookAtOffset;
        public float StuntFov => _stuntFov;
        public LayerMask StuntOcclusionMask => _stuntOcclusionMask;
        public Vector3 ImpulseVelocity => _impulseVelocity;
        public float ImpulseDuration => _impulseDuration;
        public float BumpImpulseForce => _bumpImpulseForce;
        public float KnockoutImpulseForce => _knockoutImpulseForce;
    }
}
