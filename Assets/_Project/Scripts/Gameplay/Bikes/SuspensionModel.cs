using BMX.Gameplay.Stunts;
using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    /// <summary>D16 front suspension (visual only). Impulses from landings, bumps and obstacle hits; forces from track ripple
    /// and load transfer (acceleration lifts the front, hard braking dips it). Outputs fork compression and the frame pitch
    /// that keeps the front wheel on the ground.</summary>
    public sealed class SuspensionModel
    {
        private const float MaxStep = 1f / 120f;
        private const int MaxSteps = 8;
        private const float SecondRippleRatio = 0.37f;
        private const float SecondRippleWeight = 0.5f;

        private readonly SuspensionTuning _tuning;
        private readonly SpringDamper _spring;
        private readonly float _wheelbase;
        private float _previousSpeed;
        private bool _hasSpeed;
        private float _filteredAcceleration;
        private float _groundWeight = 1f;

        /// <summary>0 = fully extended, 1 = bottomed out.</summary>
        public float Compression => _spring.Position;
        /// <summary>Front-wheel travel (m) from rest along the fork axis; positive = wheel moves up into the frame.</summary>
        public float Displacement => (_spring.Position - _tuning.RestCompression) * _tuning.Travel;
        /// <summary>Frame pitch (deg) about the rear axle; positive = nose down. Fades out in the air.</summary>
        public float FramePitch { get; private set; }

        /// <param name="wheelbase">Rear axle to front axle (m), used to turn fork travel into frame pitch.</param>
        public SuspensionModel(SuspensionTuning tuning, float wheelbase)
        {
            _tuning = tuning;
            _wheelbase = Mathf.Max(0.01f, wheelbase);
            _spring = new SpringDamper(tuning.Stiffness, tuning.Damping, 0f, 1f, tuning.RestCompression);
        }

        public void Land(LandingResult result)
        {
            float impulse = result switch
            {
                LandingResult.Clean => _tuning.CleanLandingImpulse,
                LandingResult.Rough => _tuning.RoughLandingImpulse,
                _ => _tuning.FailedLandingImpulse
            };
            _spring.AddImpulse(impulse);
        }

        public void Bump() => _spring.AddImpulse(_tuning.BumpImpulse);

        public void HitObstacle() => _spring.AddImpulse(_tuning.ObstacleImpulse);

        public void Reset()
        {
            _spring.Reset(_tuning.RestCompression);
            _hasSpeed = false;
            _filteredAcceleration = 0f;
            _groundWeight = 1f;
            FramePitch = 0f;
        }

        /// <param name="speed">Forward speed (m/s).</param>
        /// <param name="distance">Distance along the track (m), drives the ripple.</param>
        public void Tick(float deltaTime, float speed, float distance, bool grounded)
        {
            if (deltaTime <= 0f) return;

            float rawAcceleration = _hasSpeed ? (speed - _previousSpeed) / deltaTime : 0f;
            _previousSpeed = speed;
            _hasSpeed = true;
            _filteredAcceleration = Mathf.Lerp(
                _filteredAcceleration, rawAcceleration, 1f - Mathf.Exp(-_tuning.AccelFilterRate * deltaTime));

            float target = grounded ? _tuning.RestCompression : _tuning.AirCompression;
            float force = grounded ? LoadTransfer(_filteredAcceleration) + Ripple(speed, distance) : 0f;

            int steps = Mathf.Clamp(Mathf.CeilToInt(deltaTime / MaxStep), 1, MaxSteps);
            float step = deltaTime / steps;
            for (int i = 0; i < steps; i++) _spring.Step(target, force, step);

            float groundTarget = grounded ? 1f : 0f;
            _groundWeight = Mathf.Lerp(_groundWeight, groundTarget, 1f - Mathf.Exp(-_tuning.GroundBlendRate * deltaTime));
            FramePitch = Mathf.Atan2(Displacement, _wheelbase) * Mathf.Rad2Deg * _groundWeight;
        }

        private float LoadTransfer(float acceleration)
        {
            if (acceleration > 0f) return -acceleration * _tuning.AccelLiftGain;

            float excess = -acceleration - _tuning.DecelDipThreshold;
            return excess > 0f ? excess * _tuning.DecelDipGain : 0f;
        }

        private float Ripple(float speed, float distance)
        {
            if (_tuning.RippleStrength <= 0f) return 0f;

            float phase = distance / _tuning.RippleWavelength * (2f * Mathf.PI);
            float wave = Mathf.Sin(phase) + SecondRippleWeight * Mathf.Sin(phase / SecondRippleRatio);
            return _tuning.RippleStrength * Mathf.Clamp01(speed / _tuning.RippleFullSpeed) * wave;
        }
    }
}
