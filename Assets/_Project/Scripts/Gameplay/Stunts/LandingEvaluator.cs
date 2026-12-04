namespace BMX.Gameplay.Stunts
{
    /// <summary>
    /// Pure landing rules (§4.4). Given the stunt and seconds since it started at touchdown:
    /// no stunt → Clean; elapsed &lt; Duration → Failed; elapsed ≥ Duration + Recovery − tolerance → Clean; otherwise Rough.
    /// <paramref name="recoveryTolerance"/> (body upgrade, seconds) forgives the end of the recovery only, never an unfinished trick.
    /// </summary>
    public static class LandingEvaluator
    {
        public static LandingResult Evaluate(IStunt stunt, float elapsed, float recoveryTolerance)
        {
            return stunt == null
                ? LandingResult.Clean
                : Evaluate(stunt.Duration, stunt.Recovery, elapsed, recoveryTolerance);
        }

        public static LandingResult Evaluate(float duration, float recovery, float elapsed, float recoveryTolerance)
        {
            if (elapsed < duration) return LandingResult.Failed;

            float safeRecovery = recovery > 0f ? recovery : 0f;
            float tolerance = recoveryTolerance > 0f ? recoveryTolerance : 0f;
            float required = duration + (tolerance >= safeRecovery ? 0f : safeRecovery - tolerance);
            return elapsed >= required ? LandingResult.Clean : LandingResult.Rough;
        }
    }
}
