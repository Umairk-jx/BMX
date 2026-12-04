using BMX.Gameplay.Stunts;
using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    /// <summary>Visual-only reactions of a <see cref="Bike"/>: lean, wobble, crash tumble, front-wheel steer, wheel spin
    /// D16 front suspension (fork travel + frame pitch about the rear axle)
    /// and code-driven stunts (Barspin = fork yaw 360°, Flip = backflip of the lean pivot), both driven by StuntController progress.
    /// D17: pivots come from the <see cref="BikeVisualRig"/> of the model attached at race load; nothing is hard-wired.</summary>
    [RequireComponent(typeof(Bike))]
    public sealed class BikeVisuals : MonoBehaviour
    {
        [SerializeField, Tooltip("Empty child the model prefab (BikeVisualRig) is instantiated under at race load (D17).")]
        private Transform _modelRoot;
        [SerializeField, Range(0f, 90f), Tooltip("Roll (deg) the bike falls to after a crash.")]
        private float _crashRoll = 80f;
        [SerializeField, Min(0.1f), Tooltip("How fast the bike falls over after a crash (1/s).")]
        private float _crashRollSpeed = 6f;
        [SerializeField, Min(0f), Tooltip("Height (m) above the lean pivot that the Flip rotates around (roughly the bike's centre).")]
        private float _flipCentreHeight = 0.7f;

        private const float FullTurn = 360f;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private readonly BikeWobble _wobble = new BikeWobble();
        private Bike _bike;
        private BikeVisualRig _rig;
        private Transform _leanPivot;
        private Transform _steerPivot;
        private Transform _suspensionPivot;
        private Transform[] _wheelSpinPivots;
        private float _wheelRadius;
        private float _wheelbase;
        private Vector3 _forkAxis;
        private float _pitchPivotZ;
        private bool _hasLeanPivot;
        private bool _hasSteerPivot;
        private float _roll;
        private float _steerAngle;
        private float _wheelSpinAngle;
        private Vector3 _leanBasePosition;
        private bool _hasSuspensionPivot;
        private Vector3 _suspensionBasePosition;
        private SuspensionModel _suspension;
        private BikeLean _lean;
        private BikeDefinition _modelDefinition;
#if UNITY_EDITOR
        private int _modelHandlingVersion;
#endif

        private void Awake() => TryGetComponent(out _bike);

        /// <summary>D17: instantiates the model under ModelRoot (replacing any previous one) and binds to its rig.
        /// Call once at race load, before <see cref="SetTint"/>.</summary>
        public void AttachModel(BikeVisualRig modelPrefab)
        {
            if (_rig != null) Destroy(_rig.gameObject);

            Transform parent = _modelRoot != null ? _modelRoot : transform;
            Bind(Instantiate(modelPrefab, parent, false));
        }

        private void Bind(BikeVisualRig rig)
        {
            _rig = rig;
            _leanPivot = rig.LeanPivot;
            _steerPivot = rig.SteerPivot;
            _suspensionPivot = rig.SuspensionPivot;
            _wheelSpinPivots = rig.WheelSpinPivots;
            _wheelRadius = rig.WheelRadius;
            _wheelbase = rig.Wheelbase;
            _forkAxis = rig.ForkAxis;
            _pitchPivotZ = -rig.Wheelbase * 0.5f;

            _hasLeanPivot = _leanPivot != null;
            _hasSteerPivot = _steerPivot != null;
            _hasSuspensionPivot = _suspensionPivot != null;
            if (_hasLeanPivot) _leanBasePosition = _leanPivot.localPosition;
            if (_hasSuspensionPivot) _suspensionBasePosition = _suspensionPivot.localPosition;
            _roll = 0f;
            _steerAngle = 0f;
            _suspension = null;
        }

        private void OnEnable()
        {
            _bike.Bumped += OnBumped;
            _bike.ObstacleHit += OnObstacleHit;
            _bike.Landed += OnLanded;
        }

        private void OnDisable()
        {
            _bike.Bumped -= OnBumped;
            _bike.ObstacleHit -= OnObstacleHit;
            _bike.Landed -= OnLanded;
        }

        private void Update()
        {
            if (_rig == null || !_bike.IsInitialized) return;

            float deltaTime = Time.deltaTime;
            _wobble.Tick(deltaTime);
            EnsureModels();
            UpdateSuspension(deltaTime);
            _lean.Tick(deltaTime, _bike.SteerInput, _bike.Speed, _bike.LateralVelocity, _bike.LateralAcceleration, _bike.IsGrounded);
            if (_hasLeanPivot) UpdateLean(deltaTime);
            if (_hasSteerPivot) UpdateSteer(deltaTime);
            UpdateWheelSpin(deltaTime);
        }

        /// <summary>Overrides the base colour of the rig's rider renderers (property block; shared materials untouched).
        /// Call once at spawn, after <see cref="AttachModel"/>.</summary>
        public void SetTint(Color color)
        {
            if (_rig == null) return;

            Renderer[] renderers = _rig.RiderRenderers;
            var block = new MaterialPropertyBlock();
            block.SetColor(BaseColorId, color);
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i] != null) renderers[i].SetPropertyBlock(block);
        }

        private void OnBumped(float duration)
        {
            BikeDefinition definition = _bike.Definition;
            _wobble.Start(duration, definition.WobbleAngle, definition.WobbleFrequency);
            if (_suspension != null) _suspension.Bump();
        }

        private void OnObstacleHit()
        {
            if (_suspension != null) _suspension.HitObstacle();
        }

        private void OnLanded(LandingResult result)
        {
            if (_suspension != null) _suspension.Land(result);
        }

        /// <summary>Builds the D16 models on first use, when the bike is re-initialised with another definition and,
        /// in the Editor, when BikeHandlingSettings is edited in Play mode (live tuning).</summary>
        private void EnsureModels()
        {
            BikeHandlingSettings handling = _bike.Handling;
            bool upToDate = _suspension != null && _modelDefinition == _bike.Definition;
#if UNITY_EDITOR
            upToDate &= _modelHandlingVersion == handling.EditorVersion;
            _modelHandlingVersion = handling.EditorVersion;
#endif
            if (upToDate) return;

            _modelDefinition = _bike.Definition;
            _suspension = new SuspensionModel(handling.ToSuspensionTuning(_bike.BumpStability), _wheelbase);
            _lean = new BikeLean(handling.ToSteeringTuning(_bike.TireGrip), _modelDefinition.MaxLeanAngle);
        }

        private void UpdateSuspension(float deltaTime)
        {
            _suspension.Tick(deltaTime, _bike.Speed, _bike.Distance, !_bike.IsAirborne);
            if (_hasSuspensionPivot)
                _suspensionPivot.localPosition = _suspensionBasePosition + _forkAxis * _suspension.Displacement;
        }

        private void UpdateLean(float deltaTime)
        {
            if (_bike.IsDown)
            {
                float target = (_roll >= 0f ? 1f : -1f) * _crashRoll;
                _roll = Mathf.Lerp(_roll, target, 1f - Mathf.Exp(-_crashRollSpeed * deltaTime));
            }
            else
            {
                _roll = _lean.Lean + _wobble.Roll;
            }

            Quaternion flip = Quaternion.Euler(-StuntAngle(StuntId.Flip), 0f, 0f);
            Quaternion yaw = Quaternion.Euler(0f, _lean.Yaw, 0f);
            Quaternion pitch = Quaternion.Euler(_suspension.FramePitch, 0f, 0f);
            Vector3 centre = Vector3.up * _flipCentreHeight;
            Vector3 rearContact = Vector3.forward * _pitchPivotZ;
            _leanPivot.localRotation = flip * yaw * pitch * Quaternion.Euler(0f, 0f, _roll);
            _leanPivot.localPosition =
                _leanBasePosition + centre - flip * centre + flip * yaw * (rearContact - pitch * rearContact);
        }

        private void UpdateSteer(float deltaTime)
        {
            BikeDefinition definition = _bike.Definition;
            float input = _bike.IsGrounded ? Mathf.Clamp(_bike.SteerInput, -1f, 1f) : 0f;
            float blend = 1f - Mathf.Exp(-definition.SteerVisualResponse * deltaTime);
            _steerAngle = Mathf.Lerp(_steerAngle, input * definition.MaxSteerAngle, blend);
            _steerPivot.localRotation = Quaternion.Euler(0f, _steerAngle + _lean.CounterSteer + StuntAngle(StuntId.Barspin), 0f);
        }

        /// <summary>0..360° for the active stunt of this id (smoothstep-eased progress), else 0.</summary>
        private float StuntAngle(StuntId id)
        {
            StuntController stunts = _bike.Stunts;
            if (!stunts.IsActive || stunts.Current.Id != id) return 0f;

            float t = stunts.Progress;
            return t * t * (3f - 2f * t) * FullTurn;
        }

        private void UpdateWheelSpin(float deltaTime)
        {
            float degreesPerSecond = _bike.Speed / _wheelRadius * Mathf.Rad2Deg;
            _wheelSpinAngle = Mathf.Repeat(_wheelSpinAngle + degreesPerSecond * deltaTime, 360f);
            Quaternion spin = Quaternion.Euler(_wheelSpinAngle, 0f, 0f);

            for (int i = 0; i < _wheelSpinPivots.Length; i++)
                if (_wheelSpinPivots[i] != null) _wheelSpinPivots[i].localRotation = spin;
        }
    }
}
