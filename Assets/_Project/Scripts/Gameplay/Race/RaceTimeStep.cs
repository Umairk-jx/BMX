namespace BMX.Gameplay.Race
{
    /// <summary>Result of one <see cref="RaceSession.AdvanceRaceTime"/> call (D24).</summary>
    public enum RaceTimeStep
    {
        /// <summary>No time counted, or still inside the same whole second.</summary>
        None = 0,
        /// <summary>Whole seconds left changed (time limit on).</summary>
        SecondChanged = 1,
        /// <summary>The time limit was reached on this step. Returned once per run.</summary>
        Expired = 2
    }
}
