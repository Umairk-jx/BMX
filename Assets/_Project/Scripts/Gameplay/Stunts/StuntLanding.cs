namespace BMX.Gameplay.Stunts
{
    /// <summary>Outcome of a stunt touchdown: score (after multipliers) and coins awarded, both 0 unless Clean.</summary>
    public readonly struct StuntLanding
    {
        public StuntLanding(StuntId id, LandingResult result, int score, int coins)
        {
            Id = id;
            Result = result;
            Score = score;
            Coins = coins;
        }

        public StuntId Id { get; }
        public LandingResult Result { get; }
        public int Score { get; }
        public int Coins { get; }
    }
}
