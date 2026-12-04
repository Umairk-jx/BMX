namespace BMX.Gameplay.Levels
{
    /// <summary>D18 LevelDefinition validation (pure, testable).</summary>
    public static class LevelValidator
    {
        /// <summary>Issues that only warn; everything else should be fixed before shipping the level.</summary>
        public const LevelIssues Warnings = LevelIssues.ThemeIgnored | LevelIssues.NoLevelPrefab;

        public static LevelIssues Validate(
            string id, string displayName, int unlockOrder, bool hasLevelPrefab,
            EnvironmentMode mode, bool hasEnvironmentPrefab, bool hasEnvironmentScene, bool hasTheme)
        {
            LevelIssues issues = LevelIssues.None;
            if (string.IsNullOrWhiteSpace(id)) issues |= LevelIssues.MissingId;
            if (string.IsNullOrWhiteSpace(displayName)) issues |= LevelIssues.MissingDisplayName;
            if (unlockOrder < 0) issues |= LevelIssues.NegativeUnlockOrder;
            if (!hasLevelPrefab) issues |= LevelIssues.NoLevelPrefab;
            if (mode == EnvironmentMode.Prefab && !hasEnvironmentPrefab) issues |= LevelIssues.MissingEnvironmentPrefab;
            if (mode == EnvironmentMode.AdditiveScene && !hasEnvironmentScene) issues |= LevelIssues.MissingEnvironmentScene;
            if (hasTheme && mode != EnvironmentMode.Prefab) issues |= LevelIssues.ThemeIgnored;
            return issues;
        }

        public static bool HasErrors(LevelIssues issues) => (issues & ~Warnings) != LevelIssues.None;
    }
}
