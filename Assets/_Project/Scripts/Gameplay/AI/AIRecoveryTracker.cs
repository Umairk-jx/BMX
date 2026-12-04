namespace BMX.Gameplay.AI
{
    /// <summary>
    /// §4.8: per-AI stuck / off-track detection (pure, unit-tested). Grounded, on course and above the stuck speed = safe: the
    /// distance is remembered as the respawn point. Grounded off course, or below the stuck speed for the stuck time = needs
    /// recovery. Airborne, down, held or finished racers are not judged.
    /// </summary>
    public sealed class AIRecoveryTracker
    {
        public float SafeDistance { get; private set; }
        public float StuckTime { get; private set; }
        public bool NeedsRecovery { get; private set; }

        public void Reset(float distance)
        {
            SafeDistance = distance;
            StuckTime = 0f;
            NeedsRecovery = false;
        }

        public void Observe(bool grounded, bool offCourse, float distance, float speed, float deltaTime, float stuckSpeed, float stuckLimit)
        {
            if (!grounded) return;

            if (offCourse)
            {
                NeedsRecovery = true;
                return;
            }

            if (speed < stuckSpeed)
            {
                StuckTime += deltaTime;
                NeedsRecovery = StuckTime >= stuckLimit;
                return;
            }

            StuckTime = 0f;
            NeedsRecovery = false;
            if (distance > SafeDistance) SafeDistance = distance;
        }
    }
}
