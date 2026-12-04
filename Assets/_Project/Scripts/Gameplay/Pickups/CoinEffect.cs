using UnityEngine;

namespace BMX.Gameplay.Pickups
{
    [CreateAssetMenu(menuName = "BMX/Pickups/Coin Effect", fileName = "CoinEffect")]
    public sealed class CoinEffect : PickupEffect
    {
        [SerializeField, Min(1), Tooltip("Coins added to the current run total (banked only on finish).")]
        private int _coins = 1;

        public override int CoinValue => _coins;

        public override void Apply(PickupContext context) => context.Coins.AddRunCoins(_coins);
    }
}
