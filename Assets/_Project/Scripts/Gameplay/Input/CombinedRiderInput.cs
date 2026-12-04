using UnityEngine;

namespace BMX.Gameplay.Input
{
    public sealed class CombinedRiderInput : IRiderInput
    {
        private readonly IRiderInput _primary;
        private readonly IRiderInput _secondary;

        public CombinedRiderInput(IRiderInput primary, IRiderInput secondary)
        {
            _primary = primary;
            _secondary = secondary;
        }

        public bool Throttle => _primary.Throttle || _secondary.Throttle;

        public float Steer
        {
            get
            {
                float a = _primary.Steer;
                float b = _secondary.Steer;
                return Mathf.Abs(a) >= Mathf.Abs(b) ? a : b;
            }
        }

        public StuntRequest ConsumeStunt()
        {
            StuntRequest request = _primary.ConsumeStunt();
            return request != StuntRequest.None ? request : _secondary.ConsumeStunt();
        }
    }
}
