using System;
using BMX.Core.Services;
using BMX.Meta.Settings;
using BMX.UI.Popups;

namespace BMX.UI.Settings
{
    /// <summary>
    /// G9 Settings popup: Music / SFX / Haptics toggles write <see cref="IGameSettings"/>; Remove Ads (hidden once removed) and
    /// Restore Purchase go to <see cref="IIapService"/> (hidden without one) and lock both buttons until the result arrives;
    /// Privacy Policy / Contact Us open their URL (hidden when empty); Close (X) closes the popup on its <see cref="PopupStack"/>.
    /// </summary>
    public sealed class SettingsPresenter : IDisposable
    {
        private readonly ISettingsView _view;
        private readonly IGameSettings _settings;
        private readonly IIapService _iap;
        private readonly string _privacyUrl;
        private readonly string _contactUrl;
        private readonly Action<string> _openUrl;
        private readonly PopupStack _popups;
        private readonly IPopup _popup;
        private readonly Action<bool> _onPurchaseResult;
        private bool _pending;
        private bool _disposed;

        /// <param name="iap">Optional (standalone Menu): purchase buttons hidden.</param>
        /// <param name="openUrl">Opens a link (Application.OpenURL in the app).</param>
        /// <param name="popups">Optional, with <paramref name="popup"/>: what Close closes.</param>
        public SettingsPresenter(
            ISettingsView view, IGameSettings settings, IIapService iap, string privacyUrl, string contactUrl, Action<string> openUrl,
            PopupStack popups, IPopup popup)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _openUrl = openUrl ?? throw new ArgumentNullException(nameof(openUrl));
            _iap = iap;
            _privacyUrl = privacyUrl;
            _contactUrl = contactUrl;
            _popups = popups;
            _popup = popup;
            _onPurchaseResult = OnPurchaseResult;

            _view.MusicToggled += OnMusicToggled;
            _view.SfxToggled += OnSfxToggled;
            _view.HapticsToggled += OnHapticsToggled;
            _view.RemoveAdsRequested += OnRemoveAdsRequested;
            _view.RestoreRequested += OnRestoreRequested;
            _view.PrivacyRequested += OnPrivacyRequested;
            _view.ContactRequested += OnContactRequested;
            _view.CloseRequested += OnCloseRequested;
            _settings.Changed += OnSettingsChanged;
            if (_iap != null) _iap.Changed += OnPurchasesChanged;

            _view.SetPrivacyVisible(!string.IsNullOrEmpty(_privacyUrl));
            _view.SetContactVisible(!string.IsNullOrEmpty(_contactUrl));
            _view.SetRestoreVisible(_iap != null);
            _view.SetPurchasesInteractable(true);
            OnSettingsChanged();
            OnPurchasesChanged();
        }

        public void Dispose()
        {
            _disposed = true;
            _view.MusicToggled -= OnMusicToggled;
            _view.SfxToggled -= OnSfxToggled;
            _view.HapticsToggled -= OnHapticsToggled;
            _view.RemoveAdsRequested -= OnRemoveAdsRequested;
            _view.RestoreRequested -= OnRestoreRequested;
            _view.PrivacyRequested -= OnPrivacyRequested;
            _view.ContactRequested -= OnContactRequested;
            _view.CloseRequested -= OnCloseRequested;
            _settings.Changed -= OnSettingsChanged;
            if (_iap != null) _iap.Changed -= OnPurchasesChanged;
        }

        private void OnSettingsChanged() => _view.SetToggles(_settings.Music, _settings.Sfx, _settings.Haptics);

        private void OnPurchasesChanged() => _view.SetRemoveAdsVisible(_iap != null && !_iap.AdsRemoved);

        private void OnMusicToggled(bool on) => _settings.Music = on;

        private void OnSfxToggled(bool on) => _settings.Sfx = on;

        private void OnHapticsToggled(bool on) => _settings.Haptics = on;

        private void OnRemoveAdsRequested()
        {
            if (_iap == null || _pending || _iap.AdsRemoved) return;
            BeginPurchase();
            _iap.RemoveAds(_onPurchaseResult);
        }

        private void OnRestoreRequested()
        {
            if (_iap == null || _pending) return;
            BeginPurchase();
            _iap.Restore(_onPurchaseResult);
        }

        private void BeginPurchase()
        {
            _pending = true;
            _view.SetPurchasesInteractable(false);
        }

        private void OnPurchaseResult(bool success)
        {
            _pending = false;
            if (_disposed) return;

            _view.SetPurchasesInteractable(true);
            OnPurchasesChanged();
        }

        private void OnPrivacyRequested()
        {
            if (!string.IsNullOrEmpty(_privacyUrl)) _openUrl(_privacyUrl);
        }

        private void OnContactRequested()
        {
            if (!string.IsNullOrEmpty(_contactUrl)) _openUrl(_contactUrl);
        }

        private void OnCloseRequested()
        {
            if (_popups != null && _popup != null) _popups.Close(_popup);
        }
    }
}
