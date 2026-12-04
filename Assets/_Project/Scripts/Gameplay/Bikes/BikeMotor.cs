using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    public sealed class BikeMotor
    {
        private readonly BikeStats _stats;

        private float _boostSpeed;
        private float _boostTimeLeft;
        private float _nitroSpeed;
        private float _nitroAcceleration;

        public BikeMotor(BikeStats stats)
        {
            _stats = stats;
        }

        public float Speed { get; private set; }
        public float Cap => _stats.CruiseSpeed + (_boostTimeLeft > 0f ? _boostSpeed : 0f) + _nitroSpeed;

        public void Tick(bool throttle, float deltaTime)
        {
            if (_boostTimeLeft > 0f) _boostTimeLeft -= deltaTime;
            float cap = Cap;
            bool nitro = _nitroSpeed > 0f;
            bool driving = throttle || nitro;

            if (driving && Speed < cap)
            {
                float acceleration = nitro ? Mathf.Max(_stats.Acceleration, _nitroAcceleration) : _stats.Acceleration;
                Speed = Mathf.Min(Speed + acceleration * deltaTime, cap);
                return;
            }

            float floor = driving ? cap : 0f;
            Speed = Mathf.Max(Speed - _stats.CoastDeceleration * deltaTime, floor);
        }

        /// <summary>Nitro raises the cap by <paramref name="extraSpeed"/> and drives even without throttle. Pass 0 to end it.</summary>
        public void SetNitro(float extraSpeed, float acceleration)
        {
            _nitroSpeed = Mathf.Max(0f, extraSpeed);
            _nitroAcceleration = acceleration;
        }

        public void AddBoost(float extraSpeed, float duration)
        {
            _boostSpeed = extraSpeed;
            _boostTimeLeft = Mathf.Max(_boostTimeLeft, duration);
            Speed = Mathf.Min(Speed + extraSpeed, _stats.CruiseSpeed + extraSpeed);
        }

        public void ApplySpeedLoss(float fraction) => Speed *= 1f - Mathf.Clamp01(fraction);

        public void Brake(float deceleration, float deltaTime) =>
            Speed = Mathf.Max(Speed - deceleration * deltaTime, 0f);

        public void Reset()
        {
            Speed = 0f;
            _boostTimeLeft = 0f;
            _nitroSpeed = 0f;
        }
    }
}
