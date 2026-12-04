namespace BMX.Gameplay.Knockout
{
    public readonly struct KnockoutResult
    {
        public static readonly KnockoutResult None = new KnockoutResult(KnockoutOutcome.None, 0f);

        public KnockoutResult(KnockoutOutcome outcome, float impact)
        {
            Outcome = outcome;
            Impact = impact;
        }

        public KnockoutOutcome Outcome { get; }
        public float Impact { get; }
    }
}
