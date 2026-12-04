using System;
using System.Collections.Generic;
using BMX.Core.Save;
using BMX.Core.Services;
using BMX.Meta.Settings;
using BMX.UI.Popups;
using BMX.UI.Settings;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class SettingsPresenterTests
    {
        private sealed class FakeView : ISettingsView
        {
            public bool Music;
            public bool Sfx;
            public bool Haptics;
            public bool RemoveAdsVisible;
            public bool RestoreVisible;
            public bool PurchasesInteractable;
            public bool PrivacyVisible;
            public bool ContactVisible;

            public event Action<bool> MusicToggled;
            public event Action<bool> SfxToggled;
            public event Action<bool> HapticsToggled;
            public event Action RemoveAdsRequested;
            public event Action RestoreRequested;
            public event Action PrivacyRequested;
            public event Action ContactRequested;
            public event Action CloseRequested;

            public void SetToggles(bool music, bool sfx, bool haptics)
            {
                Music = music;
                Sfx = sfx;
                Haptics = haptics;
            }

            public void SetRemoveAdsVisible(bool visible) => RemoveAdsVisible = visible;
            public void SetRestoreVisible(bool visible) => RestoreVisible = visible;
            public void SetPurchasesInteractable(bool interactable) => PurchasesInteractable = interactable;
            public void SetPrivacyVisible(bool visible) => PrivacyVisible = visible;
            public void SetContactVisible(bool visible) => ContactVisible = visible;

            public void ToggleMusic(bool on) => MusicToggled?.Invoke(on);
            public void ToggleSfx(bool on) => SfxToggled?.Invoke(on);
            public void ToggleHaptics(bool on) => HapticsToggled?.Invoke(on);
            public void ClickRemoveAds() => RemoveAdsRequested?.Invoke();
            public void ClickRestore() => RestoreRequested?.Invoke();
            public void ClickPrivacy() => PrivacyRequested?.Invoke();
            public void ClickContact() => ContactRequested?.Invoke();
            public void ClickClose() => CloseRequested?.Invoke();
        }

        /// <summary>Holds each result until <see cref="Complete"/>, like a store dialog.</summary>
        private sealed class FakeIap : IIapService
        {
            public int Purchases;
            public int Restores;
            private Action<bool> _pending;

            public bool AdsRemoved { get; private set; }

            public event Action Changed;

            public void RemoveAds(Action<bool> onResult)
            {
                Purchases++;
                _pending = success =>
                {
                    if (success)
                    {
                        AdsRemoved = true;
                        Changed?.Invoke();
                    }

                    onResult(success);
                };
            }

            public void Restore(Action<bool> onResult)
            {
                Restores++;
                _pending = onResult;
            }

            public void Complete(bool success)
            {
                Action<bool> pending = _pending;
                _pending = null;
                pending(success);
            }
        }

        private sealed class FakePopup : IPopup
        {
            public bool Visible;
            public void Show() => Visible = true;
            public void Hide() => Visible = false;
        }

        private const string PrivacyUrl = "https://example.com/privacy";
        private const string ContactUrl = "mailto:support@example.com";

        private FakeView _view;
        private GameSettings _settings;
        private FakeIap _iap;
        private List<string> _opened;
        private PopupStack _stack;
        private FakePopup _popup;

        [SetUp]
        public void SetUp()
        {
            _view = new FakeView();
            _settings = new GameSettings(new SaveData(), new InMemorySaveService(), null, null);
            _iap = new FakeIap();
            _opened = new List<string>();
            _stack = new PopupStack();
            _popup = new FakePopup();
        }

        private SettingsPresenter Create(IIapService iap, string privacy = PrivacyUrl, string contact = ContactUrl) =>
            new SettingsPresenter(_view, _settings, iap, privacy, contact, _opened.Add, _stack, _popup);

        [Test]
        public void Initial_ShowsSettingsAndButtons()
        {
            _settings.Sfx = false;
            Create(_iap);

            Assert.IsTrue(_view.Music);
            Assert.IsFalse(_view.Sfx);
            Assert.IsTrue(_view.Haptics);
            Assert.IsTrue(_view.RemoveAdsVisible);
            Assert.IsTrue(_view.RestoreVisible);
            Assert.IsTrue(_view.PurchasesInteractable);
            Assert.IsTrue(_view.PrivacyVisible);
            Assert.IsTrue(_view.ContactVisible);
        }

        [Test]
        public void Toggles_WriteSettings()
        {
            Create(_iap);

            _view.ToggleMusic(false);
            _view.ToggleHaptics(false);

            Assert.IsFalse(_settings.Music);
            Assert.IsTrue(_settings.Sfx);
            Assert.IsFalse(_settings.Haptics);
            Assert.IsFalse(_view.Music);
        }

        [Test]
        public void RemoveAds_LocksUntilResult_ThenHides()
        {
            Create(_iap);

            _view.ClickRemoveAds();
            Assert.IsFalse(_view.PurchasesInteractable);
            _view.ClickRemoveAds();
            _view.ClickRestore();
            Assert.AreEqual(1, _iap.Purchases);
            Assert.AreEqual(0, _iap.Restores);

            _iap.Complete(true);
            Assert.IsTrue(_view.PurchasesInteractable);
            Assert.IsFalse(_view.RemoveAdsVisible);
        }

        [Test]
        public void RemoveAds_Failed_StaysVisible()
        {
            Create(_iap);

            _view.ClickRemoveAds();
            _iap.Complete(false);

            Assert.IsTrue(_view.RemoveAdsVisible);
            Assert.IsTrue(_view.PurchasesInteractable);
        }

        [Test]
        public void NoIap_HidesPurchases()
        {
            Create(null);
            _view.ClickRemoveAds();
            _view.ClickRestore();

            Assert.IsFalse(_view.RemoveAdsVisible);
            Assert.IsFalse(_view.RestoreVisible);
        }

        [Test]
        public void Links_OpenUrls_HiddenWhenEmpty()
        {
            Create(_iap, PrivacyUrl, null);

            _view.ClickPrivacy();
            _view.ClickContact();

            CollectionAssert.AreEqual(new[] { PrivacyUrl }, _opened);
            Assert.IsFalse(_view.ContactVisible);
        }

        [Test]
        public void Close_ClosesPopup()
        {
            Create(_iap);
            _stack.Open(_popup);

            _view.ClickClose();

            Assert.IsFalse(_stack.IsOpen);
            Assert.IsFalse(_popup.Visible);
        }
    }
}
