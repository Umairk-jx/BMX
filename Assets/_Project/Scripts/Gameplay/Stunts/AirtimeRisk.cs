namespace BMX.Gameplay.Stunts
{
    /// <summary>Pure airtime check for the risk cue: can the active trick still finish before touchdown?</summary>
    public static class AirtimeRisk
    {
        /// <summary>True when the trick's remaining time exceeds the remaining airtime (touchdown would be Failed).</summary>
        public static bool IsAtRisk(float remainingAirtime, IStunt stunt, float elapsed) =>
            stunt != null && stunt.Duration - elapsed > remainingAirtime;
    }
}
