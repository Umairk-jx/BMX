using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    /// <summary>D16 visual pose from steering (pure): yaw toward the direction of travel, lean from cornering acceleration
    /// with lag, and a short counter-steer flick of the handlebar on turn-in. Visual only.</summary>
    public sealed class BikeLean
    {
        private const float TurnInThreshold = 0.2f;
        private const float MinYawSpeed = 0.5f;

        private readonly SteeringTuning _tuning;
        private readonly float _maxLean;
        private int _lastDirection;
        private int _counterDirection;
        private float _counterElapsed;

        /// <summary>Visual yaw (deg) toward travel; positive = nose right.</summary>
        public float Yaw { get; private set; }
        /// <summary>Roll (deg) around forward; negative = lean right.</summary>
        public float Lean { get; private set; }
        /// <summary>Extra handlebar yaw (deg) during the turn-in flick; opposite to the turn.</summary>
        public float CounterSteer { get; private set; }

        /// <param name="maxLean">BikeDefinition.MaxLeanAngle (deg).</param>
        public BikeLean(SteeringTuning tuning, float maxLean)
        {
            _tuning = tuning;
            _maxLean = Mathf.Max(0f, maxLean);
            _counterElapsed = float.MaxValue;
        }

        /// <param name="steer">Raw steer input -1..1.</param>
        /// <param name="lateralAcceleration">BikeSteering.LateralAcceleration (m/s²); positive = toward the right.</param>
        public void Tick(float deltaTime, float steer, float forwardSpeed, float lateralVelocity, float lateralAcceleration, bool grounded)
        {
            if (deltaTime <= 0f) return;

            float yawTarget = 0f;
            float leanTarget = 0f;
            if (grounded)
            {
                if (forwardSpeed > MinYawSpeed)
                    yawTarget = Mathf.Clamp(
                        Mathf.Atan2(lateralVelocity, forwardSpeed) * Mathf.Rad2Deg, -_tuning.MaxVisualYaw, _tuning.MaxVisualYaw);
                leanTarget = Mathf.Clamp(-lateralAcceleration * _tuning.LeanGain, -_maxLean, _maxLean);
            }

            float blend = _tuning.LeanLag > 0f ? 1f - Mathf.Exp(-deltaTime / _tuning.LeanLag) : 1f;
            Yaw = Mathf.Lerp(Yaw, yawTarget, blend);
            Lean = Mathf.Lerp(Lean, leanTarget, blend);

            UpdateCounterSteer(deltaTime, grounded ? steer : 0f);
        }

        public void Reset()
        {
            Yaw = 0f;
            Lean = 0f;
            CounterSteer = 0f;
            _lastDirection = 0;
            _counterDirection = 0;
            _counterElapsed = float.MaxValue;
        }

        private void UpdateCounterSteer(float deltaTime, float steer)
        {
            int direction = steer > TurnInThreshold ? 1 : steer < -TurnInThreshold ? -1 : 0;
            if (direction != 0 && direction != _lastDirection)
            {
                _counterDirection = direction;
                _counterElapsed = 0f;
            }
            _lastDirection = direction;

            if (_tuning.CounterSteerTime <= 0f || _counterElapsed >= _tuning.CounterSteerTime)
            {
                CounterSteer = 0f;
                return;
            }

            _counterElapsed += deltaTime;
            float t = Mathf.Clamp01(_counterElapsed / _tuning.CounterSteerTime);
            CounterSteer = -_counterDirection * _tuning.CounterSteerAngle * Mathf.Sin(t * Mathf.PI);
        }
    }
}
