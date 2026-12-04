using UnityEngine;

namespace BMX.Gameplay.Stunts
{
    /// <summary>
    /// D21 time scale over real time (pure): ease 1 → target, hold, ease target → 1. <see cref="Release"/> starts the ease-out early
    /// from the current scale. Reusable: <see cref="Configure"/> resets it without allocating.
    /// </summary>
    public sealed class SlowMotionCurve
    {
        private float _target = 1f;
        private float _easeIn;
        private float _hold;
        private float _easeOut;
        private AnimationCurve _ease;
        private float _releaseAt = -1f;
        private float _releaseFrom = 1f;

        public float Target => _target;
        public bool IsReleased => _releaseAt >= 0f;
        /// <summary>Real time (s) at which the scale is back to 1.</summary>
        public float EndTime => IsReleased ? _releaseAt + _easeOut : _easeIn + _hold + _easeOut;

        /// <param name="ease">Shape over 0..1; null or empty = linear.</param>
        public void Configure(float target, float easeIn, float hold, float easeOut, AnimationCurve ease)
        {
            _target = Mathf.Clamp01(target);
            _easeIn = Mathf.Max(0f, easeIn);
            _hold = Mathf.Max(0f, hold);
            _easeOut = Mathf.Max(0f, easeOut);
            _ease = ease;
            _releaseAt = -1f;
            _releaseFrom = 1f;
        }

        /// <summary>Time scale at real time <paramref name="t"/> (s) since the start.</summary>
        public float Evaluate(float t)
        {
            if (IsReleased && t >= _releaseAt) return Mathf.Lerp(_releaseFrom, 1f, Ease(Fraction(t - _releaseAt, _easeOut)));
            if (t <= 0f) return 1f;
            if (t < _easeIn) return Mathf.Lerp(1f, _target, Ease(t / _easeIn));

            t -= _easeIn;
            if (t < _hold) return _target;

            t -= _hold;
            return Mathf.Lerp(_target, 1f, Ease(Fraction(t, _easeOut)));
        }

        public bool IsFinished(float t) => t >= EndTime;

        /// <summary>Starts the ease-out now from the current scale. Ignored once releasing or already past the hold.</summary>
        public void Release(float t)
        {
            if (IsReleased || t >= _easeIn + _hold) return;

            _releaseFrom = Evaluate(t);
            _releaseAt = Mathf.Max(0f, t);
        }

        private static float Fraction(float elapsed, float duration) => duration > 0f ? elapsed / duration : 1f;

        private float Ease(float u)
        {
            u = Mathf.Clamp01(u);
            return _ease != null && _ease.length > 0 ? Mathf.Clamp01(_ease.Evaluate(u)) : u;
        }
    }
}
