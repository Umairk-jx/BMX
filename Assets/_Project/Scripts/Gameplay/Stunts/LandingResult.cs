namespace BMX.Gameplay.Stunts
{
    public enum LandingResult
    {
        /// <summary>Continue; stunt score + coins (if a stunt was done).</summary>
        Clean,
        /// <summary>Wobble + speed loss; no reward.</summary>
        Rough,
        /// <summary>Unfinished trick: crash, race failed.</summary>
        Failed
    }
}
