using BMX.Gameplay.Bikes;
using BMX.Gameplay.Race;
using BMX.Gameplay.Stunts;
using BMX.Gameplay.Track;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEngine;

namespace BMX.Gameplay.Cameras
{
    /// <summary>
    /// Ride camera: blends Cinemachine follow damping and FOV from the rider's speed using a <see cref="CameraProfile"/>.
    /// Jump reaction per stunt (D14) via <see cref="StuntCameraDirector"/>: None, Impulse (shake on start + landing) or
    /// CM_Stunt (high jumps, clear line of sight via RaycastNonAlloc, returns before landing). Runs before the brain.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class RiderCameraController : MonoBehaviour, IStuntViewProbe
    {
        private const int MaxOcclusionHits = 4;

        [SerializeField] private CinemachineCamera _camera;
        [SerializeField] private CinemachineFollow _follow;
        [SerializeField] private CinemachineRotationComposer _composer;
        [SerializeField] private CameraProfile _profile;

        [Header("Stunt camera")]
        [SerializeField, Tooltip("Third-person CM_Stunt (disabled until a high jump).")]
        private CinemachineCamera _stuntCamera;
        [SerializeField] private CinemachineFollow _stuntFollow;
        [SerializeField] private CinemachineRotationComposer _stuntComposer;
        [SerializeField, Tooltip("Brain whose DefaultBlend is briefly overridden by the stunt blend time.")]
        private CinemachineBrain _brain;

        [Header("Impact shake")]
        [SerializeField, Tooltip("Uniform impulse; CM_Ride and CM_Stunt need a CinemachineImpulseListener.")]
        private CinemachineImpulseSource _impulse;

        private readonly RaycastHit[] _occlusionHits = new RaycastHit[MaxOcclusionHits];
        private StuntCameraDirector _director;
        private Bike _target;
        private RaceEvents _events;
        private bool _hasTarget;
        private float _speedBlend;
        private bool _stuntActive;
        private Vector3 _stuntFollowOffset;
        private float _stuntBlendIn;
        private float _jumpImpulseForce;
        private CinemachineBlendDefinition _savedBlend;
        private int _restoreBlendFrame = -1;

        /// <summary>Brain of the ride cameras (D21 slow motion may let it ignore time scale); null if unassigned.</summary>
        public CinemachineBrain Brain => _brain;

        private void LateUpdate()
        {
            RestoreBlendIfDue();
            if (!_hasTarget) return;

            float targetBlend = Mathf.Clamp01(_target.Speed / _profile.ReferenceSpeed);
            _speedBlend = Mathf.Lerp(_speedBlend, targetBlend, 1f - Mathf.Exp(-_profile.SpeedResponse * Time.deltaTime));
            ApplyBlend(_speedBlend);
            UpdateJumpCamera();
        }

        private void OnDestroy()
        {
            if (!_hasTarget) return;

            _target.Bumped -= OnBumped;
            _events.Knockout -= OnKnockout;
            _events.StuntStarted -= OnStuntStarted;
        }

        public void Init(Bike target, RaceEvents events)
        {
            _target = target;
            _events = events;
            _hasTarget = true;
            _speedBlend = 0f;
            _director = new StuntCameraDirector(_profile.PlainJumpMode, _profile.StuntApexThreshold, _profile.ReturnLeadTime);

            Transform targetTransform = target.transform;
            _camera.Follow = targetTransform;
            _camera.LookAt = targetTransform;

            _follow.FollowOffset = _profile.FollowOffset;
            _follow.TrackerSettings.BindingMode = BindingMode.LockToTargetWithWorldUp;
            _follow.TrackerSettings.AngularDampingMode = AngularDampingMode.Euler;
            _composer.TargetOffset = _profile.LookAtOffset;
            _composer.Damping = _profile.AimDamping;

            ApplyBlend(0f);
            _camera.PreviousStateIsValid = false;
            InitStuntCamera(targetTransform);
            InitImpulse();
            _events.StuntStarted += OnStuntStarted;
        }

        /// <summary>Cut to the target without damping (after a respawn); drops CM_Stunt and the current jump immediately.</summary>
        public void Snap()
        {
            _director?.Reset();
            _stuntActive = false;
            _stuntCamera.enabled = false;
            _camera.PreviousStateIsValid = false;
        }

        /// <summary>True when geometry sits between the rider's aim point and the CM_Stunt position.</summary>
        bool IStuntViewProbe.IsViewBlocked()
        {
            Transform rider = _target.transform;
            Vector3 origin = rider.TransformPoint(_profile.StuntLookAtOffset);
            Vector3 toCamera = rider.TransformPoint(_stuntFollowOffset) - origin;
            float distance = toCamera.magnitude;
            if (distance < 0.01f) return false;

            int count = Physics.RaycastNonAlloc(
                origin, toCamera / distance, _occlusionHits, distance, _profile.StuntOcclusionMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (!_occlusionHits[i].transform.IsChildOf(rider)) return true;
            return false;
        }

        private void InitStuntCamera(Transform targetTransform)
        {
            _stuntCamera.Follow = targetTransform;
            _stuntCamera.LookAt = targetTransform;
            _stuntFollow.TrackerSettings.BindingMode = BindingMode.LockToTargetWithWorldUp;
            _stuntFollow.TrackerSettings.PositionDamping = _profile.PositionDampingFast;
            _stuntComposer.TargetOffset = _profile.StuntLookAtOffset;
            ApplyStuntFraming(null);
            _stuntCamera.enabled = false;
            _stuntActive = false;
        }

        private void InitImpulse()
        {
            CinemachineImpulseDefinition definition = _impulse.ImpulseDefinition;
            definition.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform;
            definition.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump;
            definition.ImpulseDuration = _profile.ImpulseDuration;
            _impulse.DefaultVelocity = _profile.ImpulseVelocity;

            _target.Bumped += OnBumped;
            _events.Knockout += OnKnockout;
        }

        private void OnBumped(float wobbleDuration) => _impulse.GenerateImpulseWithForce(_profile.BumpImpulseForce);

        private void OnKnockout(Bike victim, int coins) => _impulse.GenerateImpulseWithForce(_profile.KnockoutImpulseForce);

        /// <summary>Stunt overrides the plain-jump reaction; mode, threshold, framing and impulse force from its settings or the profile.</summary>
        private void OnStuntStarted(IStunt stunt, RampJump jump)
        {
            if (!_director.InJump) BeginJump(jump.ApexHeight, false);

            StuntCameraSettings settings = stunt.CameraSettings;
            bool hasSettings = settings != null;
            ApplyStuntFraming(settings);
            _jumpImpulseForce = hasSettings ? settings.ImpulseStrength : _profile.StuntImpulseForce;

            bool impulse = _director.StartStunt(
                stunt.CameraMode,
                hasSettings ? settings.HeightThreshold : _profile.StuntApexThreshold,
                hasSettings ? settings.ReturnLeadTime : _profile.ReturnLeadTime);
            if (impulse) _impulse.GenerateImpulseWithForce(_jumpImpulseForce);
        }

        /// <summary>Tracks takeoff / touchdown and asks the director whether CM_Stunt should be live (probes the view only when eligible).</summary>
        private void UpdateJumpCamera()
        {
            bool airborne = _target.IsAirborne;
            if (airborne && !_director.InJump)
            {
                BeginJump(_target.CurrentJump.ApexHeight, true);
            }
            else if (!airborne && _director.InJump)
            {
                if (_director.Land()) _impulse.GenerateImpulseWithForce(_jumpImpulseForce);
            }

            SetStuntActive(airborne && _director.Tick(_target.AirtimeRemaining, this));
        }

        private void BeginJump(float apexHeight, bool allowImpulse)
        {
            ApplyStuntFraming(null);
            _jumpImpulseForce = _profile.StuntImpulseForce;
            bool impulse = _director.BeginJump(apexHeight);
            if (impulse && allowImpulse) _impulse.GenerateImpulseWithForce(_jumpImpulseForce);
        }

        private void ApplyStuntFraming(StuntCameraSettings settings)
        {
            bool hasSettings = settings != null;
            _stuntFollowOffset = hasSettings ? settings.FollowOffset : _profile.StuntFollowOffset;
            _stuntBlendIn = hasSettings ? settings.BlendIn : _profile.StuntBlendTime;
            _stuntFollow.FollowOffset = _stuntFollowOffset;
            _stuntCamera.Lens.FieldOfView = hasSettings ? settings.Fov : _profile.StuntFov;
        }

        private void SetStuntActive(bool active)
        {
            if (_stuntActive == active) return;

            _stuntActive = active;
            if (_restoreBlendFrame < 0) _savedBlend = _brain.DefaultBlend;
            float blendTime = active ? _stuntBlendIn : _profile.StuntBlendTime;
            _brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, blendTime);
            _restoreBlendFrame = Time.frameCount;

            if (active) _stuntCamera.PreviousStateIsValid = false;
            _stuntCamera.enabled = active;
        }

        /// <summary>The brain picks up the blend in its LateUpdate after ours; restore the default the next frame.</summary>
        private void RestoreBlendIfDue()
        {
            if (_restoreBlendFrame < 0 || Time.frameCount <= _restoreBlendFrame) return;

            _brain.DefaultBlend = _savedBlend;
            _restoreBlendFrame = -1;
        }

        private void ApplyBlend(float speedBlend)
        {
            float damping = _profile.DampingBlend.Evaluate(speedBlend);
            _follow.TrackerSettings.PositionDamping =
                Vector3.Lerp(_profile.PositionDampingSlow, _profile.PositionDampingFast, damping);
            _follow.TrackerSettings.RotationDamping =
                Vector3.Lerp(_profile.RotationDampingSlow, _profile.RotationDampingFast, damping);

            float fov = _profile.FovBlend.Evaluate(speedBlend);
            _camera.Lens.FieldOfView = Mathf.Lerp(_profile.FovSlow, _profile.FovFast, fov);
        }
    }
}
