using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    /// <summary>1D spring-damper, semi-implicit Euler (velocity first), position clamped to [min, max] with velocity
    /// zeroed into the end stop.</summary>
    public sealed class SpringDamper
    {
        private readonly float _stiffness;
        private readonly float _damping;
        private readonly float _min;
        private readonly float _max;

        public float Position { get; private set; }
        public float Velocity { get; private set; }

        public SpringDamper(float stiffness, float damping, float min, float max, float position)
        {
            _stiffness = stiffness;
            _damping = damping;
            _min = min;
            _max = max;
            Reset(position);
        }

        public void Reset(float position)
        {
            Position = Mathf.Clamp(position, _min, _max);
            Velocity = 0f;
        }

        public void AddImpulse(float deltaVelocity) => Velocity += deltaVelocity;

        public void Step(float target, float externalAcceleration, float deltaTime)
        {
            if (deltaTime <= 0f) return;

            float acceleration = _stiffness * (target - Position) - _damping * Velocity + externalAcceleration;
            Velocity += acceleration * deltaTime;
            Position += Velocity * deltaTime;

            if (Position < _min)
            {
                Position = _min;
                if (Velocity < 0f) Velocity = 0f;
            }
            else if (Position > _max)
            {
                Position = _max;
                if (Velocity > 0f) Velocity = 0f;
            }
        }
    }
}
