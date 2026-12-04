namespace BMX.Gameplay.Race
{
    public readonly struct RaceResult
    {
        public RaceResult(int position, int racerCount, float raceTime, int bankedCoins, RaceRewards rewards = default)
        {
            Position = position;
            RacerCount = racerCount;
            RaceTime = raceTime;
            BankedCoins = bankedCoins;
            Rewards = rewards;
        }

        /// <summary>1-based finishing position.</summary>
        public int Position { get; }
        public int RacerCount { get; }
        /// <summary>Seconds from the start signal to crossing the finish.</summary>
        public float RaceTime { get; }
        /// <summary>Coins banked for this race (= <see cref="Rewards"/>.Total on a normal finish).</summary>
        public int BankedCoins { get; }
        public RaceRewards Rewards { get; }
    }
}
