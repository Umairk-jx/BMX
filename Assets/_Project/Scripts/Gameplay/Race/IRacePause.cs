namespace BMX.Gameplay.Race
{
    /// <summary>G5: freezes game time for the pause popup and restores it (D21).</summary>
    public interface IRacePause
    {
        bool IsPaused { get; }

        void Pause();

        void Resume();
    }
}
