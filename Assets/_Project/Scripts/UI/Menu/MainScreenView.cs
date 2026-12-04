using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.UI.Menu
{
    /// <summary>D27 Main Screen, passive (D22: create with Create Screen, wire with Auto-Bind). Texts use SetText (no GC per update).</summary>
    public sealed class MainScreenView : MonoBehaviour, IMainScreenView
    {
        [SerializeField] private Button _playButton;
        [SerializeField, Tooltip("\"LEVEL n\" on the PLAY button.")]
        private TMP_Text _playLevelText;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _profileButton;
        [SerializeField] private Button _storeButton;
        [SerializeField] private TMP_Text _coinsText;
        [SerializeField] private TMP_Text _livesText;
        [SerializeField, Tooltip("m:ss to the next life; hidden when full.")]
        private TMP_Text _refillTimerText;

        public event Action PlayRequested;
        public event Action SettingsRequested;

        private void Awake()
        {
            _playButton.onClick.AddListener(OnPlayClicked);
            _settingsButton.onClick.AddListener(OnSettingsClicked);
        }

        private void OnDestroy()
        {
            _playButton.onClick.RemoveListener(OnPlayClicked);
            _settingsButton.onClick.RemoveListener(OnSettingsClicked);
        }

        public void SetCoins(int coins) => _coinsText.SetText("{0}", coins);

        public void SetLives(int current, int max) => _livesText.SetText("{0}/{1}", current, max);

        public void SetRefillTimer(bool visible, int minutes, int seconds)
        {
            _refillTimerText.gameObject.SetActive(visible);
            if (visible) _refillTimerText.SetText("{0}:{1}{2}", minutes, seconds / 10, seconds % 10);
        }

        public void SetPlay(int levelNumber, bool available)
        {
            _playButton.interactable = available;
            if (levelNumber > 0) _playLevelText.SetText("LEVEL {0}", levelNumber);
            else _playLevelText.SetText(string.Empty);
        }

        public void SetSettingsAvailable(bool available) => _settingsButton.interactable = available;

        public void SetProfileAvailable(bool available) => _profileButton.interactable = available;

        public void SetStoreAvailable(bool available) => _storeButton.interactable = available;

        private void OnPlayClicked() => PlayRequested?.Invoke();

        private void OnSettingsClicked() => SettingsRequested?.Invoke();
    }
}
