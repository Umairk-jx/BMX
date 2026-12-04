namespace BMX.Gameplay.Race
{
    public enum RaceFailReason
    {
        Crashed = 0,
        /// <summary>Rode off the open edge of a fail zone (LevelDefinition without return-to-track).</summary>
        OffTrack = 1,
        /// <summary>D24: race time reached LevelDefinition.TimeLimit before the finish.</summary>
        OutOfTime = 2
    }
}
