namespace BMX.Gameplay.Levels
{
    /// <summary>D18 environment rules (pure): a mode whose content is missing falls back to None; a theme applies only in Prefab mode.</summary>
    public static class EnvironmentSelector
    {
        public static EnvironmentMode Resolve(EnvironmentMode requested, bool hasPrefab, bool hasScene)
        {
            switch (requested)
            {
                case EnvironmentMode.Prefab:
                    return hasPrefab ? EnvironmentMode.Prefab : EnvironmentMode.None;
                case EnvironmentMode.AdditiveScene:
                    return hasScene ? EnvironmentMode.AdditiveScene : EnvironmentMode.None;
                default:
                    return EnvironmentMode.None;
            }
        }

        public static bool AppliesTheme(EnvironmentMode resolved, bool hasTheme) => hasTheme && resolved == EnvironmentMode.Prefab;
    }
}
