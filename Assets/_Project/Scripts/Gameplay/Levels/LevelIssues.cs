using System;

namespace BMX.Gameplay.Levels
{
    /// <summary>D18 LevelDefinition problems found by <see cref="LevelValidator"/>.</summary>
    [Flags]
    public enum LevelIssues
    {
        None = 0,
        MissingId = 1 << 0,
        MissingDisplayName = 1 << 1,
        NegativeUnlockOrder = 1 << 2,
        /// <summary>Prefab mode without an environment prefab (falls back to None).</summary>
        MissingEnvironmentPrefab = 1 << 3,
        /// <summary>AdditiveScene mode without a scene (falls back to None).</summary>
        MissingEnvironmentScene = 1 << 4,
        /// <summary>A theme is set but the mode is not Prefab, so it is never applied.</summary>
        ThemeIgnored = 1 << 5,
        /// <summary>No level prefab: the race uses the scene's own references (legacy path).</summary>
        NoLevelPrefab = 1 << 6
    }
}
