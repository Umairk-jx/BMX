using UnityEngine;

namespace BMX.Gameplay.Pickups
{
    /// <summary>Timed coin magnet: coin pickups within the radius fly to the player.</summary>
    [CreateAssetMenu(menuName = "BMX/Pickups/Magnet Effect", fileName = "MagnetEffect")]
    public sealed class MagnetEffect : PickupEffect
    {
        [SerializeField, Min(0.1f), Tooltip("Effect duration (s). Picking another refreshes it.")]
        private float _duration = 6f;
        [SerializeField, Min(0.1f), Tooltip("Pull radius around the rider (m).")]
        private float _radius = 4f;
        [SerializeField, Min(0.1f), Tooltip("Coin fly speed towards the rider (m/s). Keep above max bike speed.")]
        private float _pullSpeed = 30f;
        [SerializeField, Min(0f), Tooltip("Aim point above the rider's root (m), roughly the coin height.")]
        private float _aimHeight = 0.8f;

        public override void Apply(PickupContext context)
        {
            context.Magnet.Configure(_radius, _pullSpeed, _aimHeight);
            context.Player.Effects.Activate(ActiveEffectId.Magnet, _duration, _radius);
        }
    }
}
