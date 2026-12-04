using System;
using Unity.Cinemachine;
using UnityEngine;

namespace BMX.Gameplay.Race
{
    /// <summary>D21 runtime <see cref="ITimeScaleTarget"/>: Time.timeScale / fixedDeltaTime, the ride brain's IgnoreTimeScale
    /// (original value restored) and an optional pitch sink (e.g. an exposed mixer parameter).</summary>
    public sealed class UnityTimeScaleTarget : ITimeScaleTarget
    {
        private readonly CinemachineBrain _brain;
        private readonly Action<float> _setPitch;
        private bool _brainOverridden;
        private bool _brainOriginal;

        /// <param name="brain">Optional; null = camera always follows game time.</param>
        /// <param name="setPitch">Optional; null = audio pitch unchanged.</param>
        public UnityTimeScaleTarget(CinemachineBrain brain, Action<float> setPitch)
        {
            _brain = brain;
            _setPitch = setPitch;
        }

        public float FixedDeltaTime => Time.fixedDeltaTime;

        public void SetTime(float timeScale, float fixedDeltaTime)
        {
            Time.timeScale = timeScale;
            Time.fixedDeltaTime = fixedDeltaTime;
        }

        public void SetCameraIgnoresTimeScale(bool ignore)
        {
            if (_brain == null) return;

            if (ignore)
            {
                if (!_brainOverridden) _brainOriginal = _brain.IgnoreTimeScale;
                _brainOverridden = true;
                _brain.IgnoreTimeScale = true;
            }
            else if (_brainOverridden)
            {
                _brainOverridden = false;
                _brain.IgnoreTimeScale = _brainOriginal;
            }
        }

        public void SetAudioPitch(float pitch) => _setPitch?.Invoke(pitch);
    }
}
