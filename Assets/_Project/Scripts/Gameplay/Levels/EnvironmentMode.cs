namespace BMX.Gameplay.Levels
{
    /// <summary>D18: how a level's environment (scenery, lighting) is provided.</summary>
    public enum EnvironmentMode
    {
        /// <summary>No environment; the race scene's own lighting and scenery.</summary>
        None,
        /// <summary>Environment prefab instantiated under the level, optional <see cref="ThemeDefinition"/> applied.</summary>
        Prefab,
        /// <summary>Environment scene loaded additively and made active (keeps baked lighting).</summary>
        AdditiveScene
    }
}
