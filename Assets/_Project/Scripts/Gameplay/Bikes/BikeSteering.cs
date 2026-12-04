using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    /// <summary>Sideways motion on the rail (D16): shaped input × speed authority → target sideways speed, reached with separate
    /// build-up / release rates and capped by a grip-dependent lateral acceleration (inertia).</summary>
    public sealed class BikeSteering
    {
        private readonly BikeStats _stats;
        private readonly SteeringTuning _tuning;

        public BikeSteering(BikeStats stats, SteeringTuning tuning, float startLateral)
        {
            _stats = stats;
            _tuning = tuning;
            Lateral = startLateral;
        }

        public float Lateral { get; private set; }
        public float LateralVelocity { get; private set; }
        /// <summary>Sideways acceleration of the last tick (m/s²): the cornering force that drives visual lean.</summary>
        public float LateralAcceleration { get; private set; }

        public void Tick(float steer, float forwardSpeed, float halfWidth, float deltaTime)
        {
            if (deltaTime <= 0f) return;

            float target = ShapeInput(steer) * _stats.MaxLateralSpeed * Authority(forwardSpeed);
            bool buildingUp = Mathf.Abs(target) > Mathf.Abs(LateralVelocity) && target * LateralVelocity >= 0f;
            float rate = _stats.SteerResponse * (buildingUp ? _tuning.BuildUpRate : _tuning.ReleaseRate);
            float desired = Mathf.Lerp(LateralVelocity, target, 1f - Mathf.Exp(-rate * deltaTime));
            float velocity = Mathf.MoveTowards(LateralVelocity, desired, _tuning.MaxLateralAcceleration * deltaTime);

            LateralAcceleration = (velocity - LateralVelocity) / deltaTime;
            LateralVelocity = velocity;
            float lateral = Lateral + LateralVelocity * deltaTime;

            if (lateral > halfWidth || lateral < -halfWidth)
            {
                lateral = Mathf.Clamp(lateral, -halfWidth, halfWidth);
                LateralVelocity = 0f;
                LateralAcceleration = 0f;
            }

            Lateral = lateral;
        }

        public void StopLateral()
        {
            LateralVelocity = 0f;
            LateralAcceleration = 0f;
        }

        public void Reset(float lateral)
        {
            Lateral = lateral;
            StopLateral();
        }

        private float ShapeInput(float steer)
        {
            float input = Mathf.Clamp(steer, -1f, 1f);
            if (input == 0f) return 0f;

            return Mathf.Sign(input) * Mathf.Clamp01(_tuning.SteerInputCurve.Evaluate(Mathf.Abs(input)));
        }

        /// <summary>Low-speed gate (FullSteerSpeed) × steerBySpeed curve over forward speed / cruise speed.</summary>
        private float Authority(float forwardSpeed)
        {
            float gate = _stats.FullSteerSpeed > 0f ? Mathf.Clamp01(forwardSpeed / _stats.FullSteerSpeed) : 1f;
            float normalizedSpeed = forwardSpeed / Mathf.Max(0.01f, _stats.CruiseSpeed);
            return gate * Mathf.Clamp01(_tuning.SteerBySpeed.Evaluate(normalizedSpeed));
        }
    }
}
