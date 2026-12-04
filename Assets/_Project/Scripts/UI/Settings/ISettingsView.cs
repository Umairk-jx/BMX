using System;

namespace BMX.UI.Settings
{
    /// <summary>G9 Settings popup content, passive.</summary>
    public interface ISettingsView
    {
        event Action<bool> MusicToggled;
        event Action<bool> SfxToggled;
        event Action<bool> HapticsToggled;
        event Action RemoveAdsRequested;
        event Action RestoreRequested;
        event Action PrivacyRequested;
        event Action ContactRequested;
        event Action CloseRequested;

        /// <summary>Shows the values without raising the toggle events.</summary>
        void SetToggles(bool music, bool sfx, bool haptics);
        void SetRemoveAdsVisible(bool visible);
        void SetRestoreVisible(bool visible);
        /// <summary>False while a purchase or restore is pending.</summary>
        void SetPurchasesInteractable(bool interactable);
        void SetPrivacyVisible(bool visible);
        void SetContactVisible(bool visible);
    }
}
