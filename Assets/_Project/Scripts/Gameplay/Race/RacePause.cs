using System;

namespace BMX.Gameplay.Race
{
    /// <summary>
    /// G5 / D21: Pause stops slow motion (which restores time, camera and pitch) and then sets time scale 0; Resume restores time 1 with
    /// the base fixed step. Writes through the same <see cref="ITimeScaleTarget"/> as <see cref="SlowMotionController"/>.
    /// </summary>
    public sealed class RacePause : IRacePause
    {
        private readonly ITimeScaleTarget _target;
        private readonly SlowMotionController _slowMotion;

        public RacePause(ITimeScaleTarget target, SlowMotionController slowMotion)
        {
            _target = target ?? throw new ArgumentNullException(nameof(target));
            _slowMotion = slowMotion ?? throw new ArgumentNullException(nameof(slowMotion));
        }

        public bool IsPaused { get; private set; }

        public void Pause()
        {
            if (IsPaused) return;

            _slowMotion.Stop();
            _target.SetTime(0f, _slowMotion.BaseFixedDeltaTime);
            IsPaused = true;
        }

        public void Resume()
        {
            if (!IsPaused) return;

            IsPaused = false;
            _target.SetTime(1f, _slowMotion.BaseFixedDeltaTime);
        }
    }
}
