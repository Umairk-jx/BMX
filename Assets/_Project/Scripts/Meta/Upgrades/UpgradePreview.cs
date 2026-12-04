namespace BMX.Meta.Upgrades
{
    /// <summary>
    /// Stat totals of a branch now and after the next purchase (Upgrades screen gain bar; BikeStatsCalculator turns totals into BikeStats).
    /// When maxed, <see cref="Next"/> equals <see cref="Current"/>.
    /// </summary>
    public readonly struct UpgradePreview
    {
        public readonly int Level;
        public readonly int MaxLevel;
        public readonly float Current;
        public readonly float Next;

        public UpgradePreview(int level, int maxLevel, float current, float next)
        {
            Level = level;
            MaxLevel = maxLevel;
            Current = current;
            Next = next;
        }

        public bool IsMaxed => Level >= MaxLevel;
        public float Gain => Next - Current;
    }
}
