namespace BMX.Gameplay.Race
{
    /// <summary>D27: what the Level Fail screen needs from the race to offer a revive (implemented by <see cref="RaceController"/>).</summary>
    public interface IRevivable
    {
        /// <summary>Failed and this race's single revive is unused.</summary>
        bool CanRevive { get; }

        /// <summary>Failed → Racing; false when <see cref="CanRevive"/> is false.</summary>
        bool Revive();
    }
}
