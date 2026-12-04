using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    /// <summary>Decaying side-to-side roll after a minor impact.</summary>
    public sealed class BikeWobble
    {
        private float _duration;
        private float _elapsed;
        private float _amplitude;
        private float _frequency;

        public float Roll { get; private set; }
        public bool IsActive => _elapsed < _duration;

        public void Start(float duration, float amplitude, float frequency)
        {
            _duration = duration;
            _elapsed = 0f;
            _amplitude = amplitude;
            _frequency = frequency;
        }

        public void Tick(float deltaTime)
        {
            if (!IsActive)
            {
                Roll = 0f;
                return;
            }

            _elapsed += deltaTime;
            float fade = Mathf.Clamp01(1f - _elapsed / _duration);
            Roll = Mathf.Sin(_elapsed * _frequency * 2f * Mathf.PI) * _amplitude * fade;
        }
    }
}
