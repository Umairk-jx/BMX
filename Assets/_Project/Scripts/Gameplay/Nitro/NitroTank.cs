using System;
using UnityEngine;

namespace BMX.Gameplay.Nitro
{
    /// <summary>Nitro charge: starts full, recharges while not boosting, never exceeds <see cref="Max"/>.</summary>
    public sealed class NitroTank
    {
        private readonly float _rechargeRate;
        private readonly float _activationCost;
        private readonly float _duration;

        public NitroTank(float max, float rechargeRate, float activationCost, float duration)
        {
            Max = Mathf.Max(1f, max);
            _rechargeRate = Mathf.Max(0f, rechargeRate);
            _activationCost = Mathf.Clamp(activationCost, 0f, Max);
            _duration = Mathf.Max(0f, duration);
            Charge = Max;
        }

        public float Charge { get; private set; }
        public float Max { get; }
        public float Normalized => Charge / Max;
        public float BoostTimeLeft { get; private set; }
        public bool IsBoosting => BoostTimeLeft > 0f;
        public bool CanActivate => !IsBoosting && Charge >= _activationCost;

        /// <summary>Raised when charge or boosting state changes. Read values from the tank.</summary>
        public event Action Changed;

        public bool TryActivate()
        {
            if (!CanActivate) return false;

            Charge -= _activationCost;
            BoostTimeLeft = _duration;
            Changed?.Invoke();
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (IsBoosting)
            {
                BoostTimeLeft = Mathf.Max(0f, BoostTimeLeft - deltaTime);
                if (!IsBoosting) Changed?.Invoke();
                return;
            }

            if (Charge >= Max) return;

            Charge = Mathf.Min(Charge + _rechargeRate * deltaTime, Max);
            Changed?.Invoke();
        }

        public void Add(float amount)
        {
            if (amount <= 0f || Charge >= Max) return;

            Charge = Mathf.Min(Charge + amount, Max);
            Changed?.Invoke();
        }

        public void Cancel()
        {
            if (!IsBoosting) return;

            BoostTimeLeft = 0f;
            Changed?.Invoke();
        }

        public void Refill()
        {
            Charge = Max;
            BoostTimeLeft = 0f;
            Changed?.Invoke();
        }
    }
}
