namespace BMX.Gameplay.Race
{
    /// <summary>Coin breakdown of a finished race (D8: banked only on finish). <see cref="Total"/> is what gets banked.</summary>
    public readonly struct RaceRewards
    {
        public RaceRewards(int finishReward, int cleanStunts, int stuntBonus, int knockouts, int knockoutCoins, int collectedCoins)
        {
            FinishReward = finishReward;
            CleanStunts = cleanStunts;
            StuntBonus = stuntBonus;
            Knockouts = knockouts;
            KnockoutCoins = knockoutCoins;
            CollectedCoins = collectedCoins;
        }

        /// <summary>Reward for the finishing position (LevelDefinition).</summary>
        public int FinishReward { get; }
        public int CleanStunts { get; }
        /// <summary>Clean stunts × the level's clean-stunt bonus.</summary>
        public int StuntBonus { get; }
        public int Knockouts { get; }
        public int KnockoutCoins { get; }
        /// <summary>Run coins from pickups and stunt rewards (everything collected except knockout coins).</summary>
        public int CollectedCoins { get; }

        public int Total => FinishReward + StuntBonus + KnockoutCoins + CollectedCoins;
    }
}
