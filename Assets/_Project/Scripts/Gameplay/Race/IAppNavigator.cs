namespace BMX.Gameplay.Race
{
    /// <summary>App flow as seen from scenes and UI (implemented by GameRoot). False = request ignored (loading, scene missing).</summary>
    public interface IAppNavigator
    {
        /// <summary>The selected level has a next level in the catalog.</summary>
        bool HasNextLevel { get; }

        bool GoToMenu();

        /// <summary>Races <paramref name="level"/>; null keeps the selected level.</summary>
        bool StartRace(LevelDefinition level);

        /// <summary>Races the level after the selected one.</summary>
        bool StartNextRace();
    }
}
