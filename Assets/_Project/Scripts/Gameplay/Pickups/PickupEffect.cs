using UnityEngine;

namespace BMX.Gameplay.Pickups
{
    /// <summary>Data-driven pickup effect. New pickup type = new subclass asset; no change to <see cref="Pickup"/>.</summary>
    public abstract class PickupEffect : ScriptableObject, IPickupEffect
    {
        /// <summary>Run coins this effect grants (drives the coin-to-HUD feedback). 0 for non-coin pickups.</summary>
        public virtual int CoinValue => 0;

        public abstract void Apply(PickupContext context);
    }
}
