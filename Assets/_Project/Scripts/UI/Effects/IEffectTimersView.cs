using BMX.Gameplay.Pickups;

namespace BMX.UI.Effects
{
    public interface IEffectTimersView
    {
        /// <summary>Shows or hides the icon of this effect.</summary>
        void SetActive(ActiveEffectId id, bool active);
        /// <summary>Remaining-duration fill, 0..1.</summary>
        void SetFill(ActiveEffectId id, float normalized);
    }
}
