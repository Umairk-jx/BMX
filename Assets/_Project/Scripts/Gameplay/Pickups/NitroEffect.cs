using UnityEngine;

namespace BMX.Gameplay.Pickups
{
    [CreateAssetMenu(menuName = "BMX/Pickups/Nitro Effect", fileName = "NitroEffect")]
    public sealed class NitroEffect : PickupEffect
    {
        [SerializeField, Min(0f), Tooltip("Charge added to the nitro tank immediately. Never exceeds the tank max.")]
        private float _charge = 25f;

        public override void Apply(PickupContext context) => context.Player.Nitro.Add(_charge);
    }
}
