using BMX.Gameplay.Bikes;

namespace BMX.Gameplay.Pickups
{
    /// <summary>What a pickup effect can act on during a run. One per race.</summary>
    public sealed class PickupContext
    {
        public PickupContext(Bike player, ICoinCollector coins, CoinMagnet magnet)
        {
            Player = player;
            Coins = coins;
            Magnet = magnet;
        }

        public Bike Player { get; }
        public ICoinCollector Coins { get; }
        public CoinMagnet Magnet { get; }
    }
}
