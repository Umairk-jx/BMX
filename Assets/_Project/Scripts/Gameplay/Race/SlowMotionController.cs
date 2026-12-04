using System;
using BMX.Gameplay.Bikes;
using BMX.Gameplay.Stunts;
using BMX.Gameplay.Track;
using UnityEngine;

namespace BMX.Gameplay.Race
{
    /// <summary>
    /// D21: slow motion for the player's stunts. On StuntStarted (stunt with a SlowMotionProfile, apex ≥ its minimum) it drives the
    /// time scale and fixed step (= base × scale) along a <see cref="SlowMotionCurve"/> in real time; the ease-out starts early when
    /// the airtime left reaches EndBeforeLanding. Optionally the camera runs on real time and audio pitch follows the ease.
    /// Restores time 1, the base fixed step, camera and pitch on every exit: landing, crash, finish, fail, restart, pause,
    /// curve end and <see cref="Dispose"/>. Ticked by RaceInstaller with Time.unscaledDeltaTime.
    /// </summary>
    public sealed class SlowMotionController : IDisposable
    {
        private readonly ITimeScaleTarget _target;
        private readonly float _baseFixedDeltaTime;
        private readonly SlowMotionCurve _curve = new SlowMotionCurve();

        private RaceEvents _events;
        private Bike _player;
        private SlowMotionProfile _profile;
        private float _elapsed;
        private bool _touched;

        public SlowMotionController(ITimeScaleTarget target)
        {
            _target = target;
            _baseFixedDeltaTime = target.FixedDeltaTime;
        }

        public bool IsActive { get; private set; }
        public float CurrentScale { get; private set; } = 1f;
        public float BaseFixedDeltaTime => _baseFixedDeltaTime;

        /// <summary>Listens to the race and the player's bike (StuntStarted starts; landing, crash, finish, fail, restart stop).</summary>
        public void Bind(RaceEvents events, Bike player)
        {
            Unbind();
            _events = events;
            _player = player;
            _events.StuntStarted += OnStuntStarted;
            _events.RaceReset += Stop;
            _events.RaceFinished += OnRaceFinished;
            _events.RaceFailed += OnRaceFailed;
            _events.Revived += Stop;
            _player.Landed += OnLanded;
            _player.Crashed += Stop;
        }

        /// <summary>Starts slow motion when <paramref name="profile"/> is set and the apex is high enough; ignored while active.</summary>
        public bool TryStart(SlowMotionProfile profile, float apexHeight)
        {
            if (IsActive || profile == null || apexHeight < profile.MinApexHeight) return false;

            _profile = profile;
            _curve.Configure(profile.TimeScale, profile.EaseIn, profile.Hold, profile.EaseOut, profile.EaseCurve);
            _elapsed = 0f;
            IsActive = true;
            _touched = true;
            if (profile.CameraIgnoresSlowMo) _target.SetCameraIgnoresTimeScale(true);
            Apply(_curve.Evaluate(0f));
            return true;
        }

        /// <summary>Runtime tick: reads the bound player's airborne state.</summary>
        public void Tick(float unscaledDeltaTime)
        {
            if (IsActive && _player != null) Tick(unscaledDeltaTime, _player.IsAirborne, _player.AirtimeRemaining);
        }

        /// <param name="airtimeRemaining">Game seconds to touchdown.</param>
        public void Tick(float unscaledDeltaTime, bool airborne, float airtimeRemaining)
        {
            if (!IsActive) return;

            if (!airborne)
            {
                Stop();
                return;
            }

            _elapsed += unscaledDeltaTime;
            if (airtimeRemaining <= _profile.EndBeforeLanding) _curve.Release(_elapsed);
            if (_curve.IsFinished(_elapsed))
            {
                Stop();
                return;
            }

            Apply(_curve.Evaluate(_elapsed));
        }

        /// <summary>Ends slow motion now and restores time, fixed step, camera and pitch (pause, landing, restart…).</summary>
        public void Stop()
        {
            IsActive = false;
            if (_touched) Restore();
        }

        /// <summary>Unsubscribes and always restores normal time.</summary>
        public void Dispose()
        {
            Unbind();
            IsActive = false;
            Restore();
        }

        private void Unbind()
        {
            if (_events != null)
            {
                _events.StuntStarted -= OnStuntStarted;
                _events.RaceReset -= Stop;
                _events.RaceFinished -= OnRaceFinished;
                _events.RaceFailed -= OnRaceFailed;
                _events.Revived -= Stop;
                _events = null;
            }

            if (_player != null)
            {
                _player.Landed -= OnLanded;
                _player.Crashed -= Stop;
                _player = null;
            }
        }

        private void OnStuntStarted(IStunt stunt, RampJump jump)
        {
            if (!_player.IsAirborne) return;

            TryStart(stunt is StuntDefinition definition ? definition.SlowMotion : null, jump.ApexHeight);
        }

        private void OnLanded(LandingResult result) => Stop();

        private void OnRaceFinished(RaceResult result) => Stop();

        private void OnRaceFailed(RaceFailReason reason) => Stop();

        private void Apply(float scale)
        {
            CurrentScale = scale;
            _target.SetTime(scale, _baseFixedDeltaTime * scale);

            float weight = _profile.TimeScale < 1f ? Mathf.InverseLerp(1f, _profile.TimeScale, scale) : 0f;
            _target.SetAudioPitch(Mathf.Lerp(1f, _profile.AudioPitch, weight));
        }

        private void Restore()
        {
            _touched = false;
            CurrentScale = 1f;
            _target.SetTime(1f, _baseFixedDeltaTime);
            _target.SetCameraIgnoresTimeScale(false);
            _target.SetAudioPitch(1f);
        }
    }
}
