using System;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Settings
{
    /// <summary>
    /// G9 Settings popup content (D22: Create Screen + Auto-Bind). Sits on the popup root next to its PopupView, which starts
    /// inactive: the listeners are added on first show, while the Set calls work before that.
    /// </summary>
    public sealed class SettingsView : MonoBehaviour, ISettingsView
    {
        [SerializeField] private Toggle _musicToggle;
        [SerializeField] private Toggle _sfxToggle;
        [SerializeField] private Toggle _hapticsToggle;
        [SerializeField] private Button _removeAdsButton;
        [SerializeField] private Button _restoreButton;
        [SerializeField] private Button _privacyButton;
        [SerializeField] private Button _contactButton;
        [SerializeField, Tooltip("Close (X).")]
        private Button _closeButton;

        public event Action<bool> MusicToggled;
        public event Action<bool> SfxToggled;
        public event Action<bool> HapticsToggled;
        public event Action RemoveAdsRequested;
        public event Action RestoreRequested;
        public event Action PrivacyRequested;
        public event Action ContactRequested;
        public event Action CloseRequested;

        private void Awake()
        {
            _musicToggle.onValueChanged.AddListener(OnMusicChanged);
            _sfxToggle.onValueChanged.AddListener(OnSfxChanged);
            _hapticsToggle.onValueChanged.AddListener(OnHapticsChanged);
            _removeAdsButton.onClick.AddListener(OnRemoveAdsClicked);
            _restoreButton.onClick.AddListener(OnRestoreClicked);
            _privacyButton.onClick.AddListener(OnPrivacyClicked);
            _contactButton.onClick.AddListener(OnContactClicked);
            _closeButton.onClick.AddListener(OnCloseClicked);
        }

        private void OnDestroy()
        {
            _musicToggle.onValueChanged.RemoveListener(OnMusicChanged);
            _sfxToggle.onValueChanged.RemoveListener(OnSfxChanged);
            _hapticsToggle.onValueChanged.RemoveListener(OnHapticsChanged);
            _removeAdsButton.onClick.RemoveListener(OnRemoveAdsClicked);
            _restoreButton.onClick.RemoveListener(OnRestoreClicked);
            _privacyButton.onClick.RemoveListener(OnPrivacyClicked);
            _contactButton.onClick.RemoveListener(OnContactClicked);
            _closeButton.onClick.RemoveListener(OnCloseClicked);
        }

        public void SetToggles(bool music, bool sfx, bool haptics)
        {
            _musicToggle.SetIsOnWithoutNotify(music);
            _sfxToggle.SetIsOnWithoutNotify(sfx);
            _hapticsToggle.SetIsOnWithoutNotify(haptics);
        }

        public void SetRemoveAdsVisible(bool visible) => _removeAdsButton.gameObject.SetActive(visible);

        public void SetRestoreVisible(bool visible) => _restoreButton.gameObject.SetActive(visible);

        public void SetPurchasesInteractable(bool interactable)
        {
            _removeAdsButton.interactable = interactable;
            _restoreButton.interactable = interactable;
        }

        public void SetPrivacyVisible(bool visible) => _privacyButton.gameObject.SetActive(visible);

        public void SetContactVisible(bool visible) => _contactButton.gameObject.SetActive(visible);

        private void OnMusicChanged(bool on) => MusicToggled?.Invoke(on);
        private void OnSfxChanged(bool on) => SfxToggled?.Invoke(on);
        private void OnHapticsChanged(bool on) => HapticsToggled?.Invoke(on);
        private void OnRemoveAdsClicked() => RemoveAdsRequested?.Invoke();
        private void OnRestoreClicked() => RestoreRequested?.Invoke();
        private void OnPrivacyClicked() => PrivacyRequested?.Invoke();
        private void OnContactClicked() => ContactRequested?.Invoke();
        private void OnCloseClicked() => CloseRequested?.Invoke();
    }
}
