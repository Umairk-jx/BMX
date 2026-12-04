using System;
using BMX.Meta.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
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
        [SerializeField, Tooltip("G6 branch shortcuts, in UpgradeBranch order: Tires, Body, Nitro.")]
        private Button[] _upgradeShortcuts = new Button[0];
        [SerializeField, Tooltip("\"LV n/max\" per shortcut, same order.")]
        private TMP_Text[] _upgradeShortcutLevels = new TMP_Text[0];

        private UnityAction[] _shortcutActions = new UnityAction[0];

        public event Action PlayRequested;
        public event Action SettingsRequested;
        public event Action<UpgradeBranch> UpgradeShortcutRequested;

        private void Awake()
        {
            _playButton.onClick.AddListener(OnPlayClicked);
            _settingsButton.onClick.AddListener(OnSettingsClicked);
            _shortcutActions = new UnityAction[_upgradeShortcuts.Length];
            for (int i = 0; i < _upgradeShortcuts.Length; i++)
            {
                var branch = (UpgradeBranch)i;
                _shortcutActions[i] = () => UpgradeShortcutRequested?.Invoke(branch);
                if (_upgradeShortcuts[i] != null) _upgradeShortcuts[i].onClick.AddListener(_shortcutActions[i]);
            }
        }

        private void OnDestroy()
        {
            _playButton.onClick.RemoveListener(OnPlayClicked);
            _settingsButton.onClick.RemoveListener(OnSettingsClicked);
            for (int i = 0; i < _upgradeShortcuts.Length; i++)
                if (_upgradeShortcuts[i] != null) _upgradeShortcuts[i].onClick.RemoveListener(_shortcutActions[i]);
        }

        public void SetUpgradeShortcut(UpgradeBranch branch, int level, int maxLevel, bool available)
        {
            int index = (int)branch;
            if (index >= 0 && index < _upgradeShortcuts.Length && _upgradeShortcuts[index] != null)
                _upgradeShortcuts[index].interactable = available;
            if (index >= 0 && index < _upgradeShortcutLevels.Length && _upgradeShortcutLevels[index] != null)
                _upgradeShortcutLevels[index].SetText("LV {0}/{1}", level, maxLevel);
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
