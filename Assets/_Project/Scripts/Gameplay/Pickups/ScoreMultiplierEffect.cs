using UnityEngine;

namespace BMX.Gameplay.Pickups
{
    /// <summary>Timed stunt score multiplier (×2 by default). Coins are not multiplied.</summary>
    [CreateAssetMenu(menuName = "BMX/Pickups/Score Multiplier Effect", fileName = "ScoreMultiplierEffect")]
    public sealed class ScoreMultiplierEffect : PickupEffect
    {
        [SerializeField, Min(0.1f), Tooltip("Effect duration (s). Picking another refreshes it.")]
        private float _duration = 8f;
        [SerializeField, Min(2), Tooltip("Stunt score multiplier while active.")]
        private int _multiplier = 2;

        public override void Apply(PickupContext context) =>
            context.Player.Effects.Activate(ActiveEffectId.ScoreMultiplier, _duration, _multiplier);
    }
}
