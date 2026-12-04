using System;
using BMX.Core.States;
using BMX.Gameplay.Input;
using BMX.Gameplay.Nitro;
using BMX.Gameplay.Pickups;
using BMX.Gameplay.Race;
using BMX.Gameplay.Stunts;
using BMX.Gameplay.Track;
using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    /// <summary>Rider on the track spline. Needs a small trigger collider at the root to touch <see cref="IBikeContact"/> elements.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Bike : MonoBehaviour, IRacer
    {
        private const float FullBodyBumpResistance = 0.5f;

        [SerializeField, Tooltip("D16 handling feel (suspension + steering). Required. Shared by player and AI via the bike prefab.")]
        private BikeHandlingSettings _handling;

        private Rigidbody _body;
        private BikeContext _context;
        private StateMachine<IState> _states;
        private GroundedState _grounded;
        private AirborneState _airborne;
        private LandingState _landing;
        private CrashedState _crashed;
        private HeldState _held;
        private FinishedState _finished;
        private KnockedState _knocked;
        private bool _finishPending;
        private float _graceTimeLeft;
        private float _bumpResistance;
        private float _landingTolerance;
        private StuntSettings _stuntSettings;

        public BikeDefinition Definition { get; private set; }
        public float MaxLateralSpeed { get; private set; }
        public BikeHandlingSettings Handling => _handling;
        /// <summary>Body upgrade 0..1 (BikeStats.BumpStability).</summary>
        public float BumpStability { get; private set; }
        /// <summary>Tires upgrade 0..1 (BikeStats.TireGrip).</summary>
        public float TireGrip { get; private set; }
        /// <summary>Sideways acceleration of the last physics tick (m/s²), drives visual lean.</summary>
        public float LateralAcceleration => _context.Steering.LateralAcceleration;
        public float Distance => _context.Distance;
        public float Lateral => _context.Steering.Lateral;
        public float LateralVelocity => _context.Steering.LateralVelocity;
        public float Speed => _context.Motor.Speed;
        public float Height => _context.Height;
        public float SteerInput => _context.Input.Steer;
        public NitroTank Nitro => _context.Nitro;
        public StuntController Stunts => _context.Stunts;
        /// <summary>Timed pickup effects (magnet, ×2). Ticked in FixedUpdate, cleared on respawn.</summary>
        public ActiveEffects Effects { get; } = new ActiveEffects();
        /// <summary>Seconds until touchdown while airborne, else 0.</summary>
        public float AirtimeRemaining => IsAirborne ? _airborne.RemainingTime : 0f;
        /// <summary>The jump being flown; only meaningful while <see cref="IsAirborne"/>.</summary>
        public RampJump CurrentJump => _airborne.Jump;
        public bool IsInitialized => _context != null;
        public bool IsGrounded => IsIn(_grounded);
        public bool IsAirborne => IsIn(_airborne);
        public bool IsCrashed => IsIn(_crashed);
        public bool IsHeld => IsIn(_held);
        public bool IsFinished => IsIn(_finished);
        public bool IsKnocked => IsIn(_knocked);
        /// <summary>Crashed or knocked down.</summary>
        public bool IsDown => IsCrashed || IsKnocked;
        /// <summary>D27: revive grace period; obstacles cannot crash the bike.</summary>
        public bool IsProtected => _graceTimeLeft > 0f;

        /// <summary>Minor impact; argument = wobble duration (s).</summary>
        public event Action<float> Bumped;
        /// <summary>Minor obstacle hit (raised before <see cref="Bumped"/>).</summary>
        public event Action ObstacleHit;
        /// <summary>Every touchdown after a jump, with or without a stunt.</summary>
        public event Action<LandingResult> Landed;
        public event Action Crashed;
        /// <summary>A stunt started mid-air on this jump.</summary>
        public event Action<IStunt, RampJump> StuntStarted;
        /// <summary>Touchdown after a stunt: landing result and the stunt performed.</summary>
        public event Action<LandingResult, IStunt> StuntLanded;

        private void Awake()
        {
            TryGetComponent(out _body);
            _body.isKinematic = true;
            _body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void FixedUpdate()
        {
            if (_context == null) return;

            float deltaTime = Time.fixedDeltaTime;
            if (_graceTimeLeft > 0f) _graceTimeLeft -= deltaTime;
            _context.Nitro.Tick(deltaTime);
            Effects.Tick(deltaTime);
            _states.Tick(deltaTime);
            Pose pose = _context.Track.Evaluate(_context.Distance, _context.Steering.Lateral);
            _body.MovePosition(pose.position + pose.up * _context.Height);
            _body.MoveRotation(pose.rotation * Quaternion.Euler(_context.Pitch, 0f, 0f));
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_context != null && other.TryGetComponent(out IBikeContact contact)) contact.OnBikeContact(this);
        }

        public void Init(
            BikeDefinition definition, NitroSettings nitroSettings, StuntSettings stuntSettings, IRiderInput input, INitroTrigger nitroTrigger,
            TrackPath track, float startDistance, float startLateral) =>
            Init(definition, definition.ToStats(), nitroSettings, stuntSettings, input, nitroTrigger, track, startDistance, startLateral);

        /// <summary>D26: <paramref name="stats"/> replace the definition's base stats (player upgrades, BikeStatsCalculator).</summary>
        public void Init(
            BikeDefinition definition, BikeStats stats, NitroSettings nitroSettings, StuntSettings stuntSettings, IRiderInput input,
            INitroTrigger nitroTrigger, TrackPath track, float startDistance, float startLateral)
        {
            Definition = definition;
            MaxLateralSpeed = stats.MaxLateralSpeed;
            if (_handling == null)
                throw new InvalidOperationException($"{name}: Bike needs a BikeHandlingSettings asset (D16).");

            BumpStability = stats.BumpStability;
            TireGrip = stats.TireGrip;
            _bumpResistance = Mathf.Lerp(1f, FullBodyBumpResistance, stats.BumpStability);
            _landingTolerance = stats.LandingTolerance;
            _stuntSettings = stuntSettings;

            var motor = new BikeMotor(stats);
            var steering = new BikeSteering(stats, _handling.ToSteeringTuning(stats.TireGrip), startLateral);
            var nitro = new NitroTank(nitroSettings.Max, nitroSettings.RechargeRate, nitroSettings.ActivationCost, stats.NitroDuration);
            var stunts = new StuntController(stuntSettings.Stunts);
            stunts.Started += OnStuntStarted;
            _context = new BikeContext(track, input, motor, steering, nitro, nitroTrigger, nitroSettings, stunts, startDistance);

            _grounded = new GroundedState(_context);
            _airborne = new AirborneState(_context, OnTouchdown);
            _landing = new LandingState(_context);
            _crashed = new CrashedState(_context, definition.CrashDeceleration);
            _held = new HeldState(_context);
            _finished = new FinishedState(_context);
            _knocked = new KnockedState(_context, definition.CrashDeceleration);
            _states = new StateMachine<IState>();
            _states.ChangeState(_grounded);
            SnapToTrack();
        }

        public void TryLaunch(RampJump jump)
        {
            if (!IsGrounded) return;

            _airborne.Prepare(jump);
            _states.ChangeState(_airborne);
        }

        public void HitObstacle(ImpactSeverity severity, float speedLoss, float wobbleDuration)
        {
            if (!IsGrounded) return;

            if (severity == ImpactSeverity.Major)
            {
                if (!IsProtected) Crash();
                return;
            }

            _context.Motor.ApplySpeedLoss(speedLoss * _bumpResistance);
            ObstacleHit?.Invoke();
            Bumped?.Invoke(wobbleDuration * _bumpResistance);
        }

        /// <summary>D15: nitro fires if the trigger allows it (charge permitting), else the pad's fallback boost. Grounded only.</summary>
        public void HitBoostPad()
        {
            if (!IsGrounded) return;

            NitroSettings settings = _context.NitroSettings;
            if (_context.NitroTrigger.TryFireOnPad(_context.Nitro))
                _context.Motor.SetNitro(settings.BoostSpeed, settings.Acceleration);
            else
                _context.Motor.AddBoost(settings.PadFallbackSpeed, settings.PadFallbackDuration);
        }

        /// <summary>Freeze on the spot (start line). Leave with <see cref="Release"/>.</summary>
        public void Hold() => _states.ChangeState(_held);

        public void Release()
        {
            if (IsHeld) _states.ChangeState(_grounded);
        }

        /// <summary>Crossed the finish: coast to a stop. Applied on touchdown if airborne; ignored when crashed.</summary>
        public void Finish()
        {
            if (IsCrashed || IsFinished) return;

            if (IsAirborne)
            {
                _finishPending = true;
                return;
            }

            _states.ChangeState(_finished);
        }

        /// <summary>Knocked down by another racer (grounded only). Leave with <see cref="Respawn"/>.</summary>
        public void Knock()
        {
            if (IsGrounded) _states.ChangeState(_knocked);
        }

        /// <summary>D27: back on the ground at <paramref name="distance"/> / <paramref name="lateral"/> (full nitro via the reset),
        /// protected from obstacle crashes for <paramref name="graceSeconds"/>.</summary>
        public void Revive(float distance, float lateral, float graceSeconds)
        {
            Respawn(distance, lateral);
            _graceTimeLeft = graceSeconds > 0f ? graceSeconds : 0f;
        }

        public void Respawn(float distance, float lateral)
        {
            _finishPending = false;
            _graceTimeLeft = 0f;
            Effects.Clear();
            _context.ResetTo(distance, lateral);
            _states.ChangeState(_grounded);
            SnapToTrack();
        }

        /// <summary>Falls: cancels nitro, decelerates in CrashedState and raises <see cref="Crashed"/>. Ignored when already crashed.</summary>
        public void Crash()
        {
            if (IsCrashed) return;

            _context.Nitro.Cancel();
            _context.Motor.SetNitro(0f, 0f);
            _states.ChangeState(_crashed);
            Crashed?.Invoke();
        }

        private void OnStuntStarted(IStunt stunt) => StuntStarted?.Invoke(stunt, _airborne.Jump);

        private void OnTouchdown()
        {
            LandingResult result = _context.Stunts.Land(_landingTolerance, out IStunt stunt);
            bool finish = _finishPending;
            _finishPending = false;
            _states.ChangeState(_landing);
            Landed?.Invoke(result);

            if (result == LandingResult.Failed)
            {
                Crash();
            }
            else
            {
                _states.ChangeState(finish ? _finished : (IState)_grounded);
                if (result == LandingResult.Rough)
                {
                    _context.Motor.ApplySpeedLoss(_stuntSettings.RoughSpeedLoss);
                    Bumped?.Invoke(_stuntSettings.RoughWobbleDuration);
                }
            }

            if (stunt != null) StuntLanded?.Invoke(result, stunt);
        }

        private void SnapToTrack()
        {
            Pose pose = _context.Track.Evaluate(_context.Distance, _context.Steering.Lateral);
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            _body.position = pose.position;
            _body.rotation = pose.rotation;
        }

        private bool IsIn(IState state) => _states != null && _states.Current == state;
    }
}
