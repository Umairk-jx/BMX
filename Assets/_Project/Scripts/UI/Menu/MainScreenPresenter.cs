using System;
using System.Collections.Generic;
using BMX.Gameplay.Race;
using BMX.Meta.Economy;
using BMX.Meta.Lives;
using BMX.Meta.Progress;
using BMX.Meta.Upgrades;
using BMX.UI.Popups;
using UnityEngine;

namespace BMX.UI.Menu
{
    /// <summary>
    /// D27 Main Screen: PLAY races the furthest unlocked level (disabled at 0 lives or without a navigator), coins follow
    /// <see cref="IWallet.Changed"/>, lives + refill timer follow <see cref="ILives.Changed"/> (GameRoot ticks lives once per second),
    /// Settings opens its popup on the scene's <see cref="PopupStack"/>. Profile and Store stay disabled until designed.
    /// </summary>
    public sealed class MainScreenPresenter : IDisposable
    {
        private readonly IMainScreenView _view;
        private readonly IReadOnlyList<LevelDefinition> _levels;
        private readonly ILevelProgress _progress;
        private readonly IWallet _wallet;
        private readonly ILives _lives;
        private readonly IAppNavigator _navigator;
        private readonly PopupStack _popups;
        private readonly IPopup _settings;
        private readonly IUpgradeService _upgrades;
        private readonly Action<UpgradeBranch> _openUpgrades;

        /// <param name="navigator">Null = standalone (Play disabled).</param>
        /// <param name="popups">Optional, with <paramref name="settings"/>; either missing = Settings disabled.</param>
        /// <param name="upgrades">G6, with <paramref name="openUpgrades"/>; either missing = branch shortcuts disabled.</param>
        public MainScreenPresenter(
            IMainScreenView view, IReadOnlyList<LevelDefinition> levels, ILevelProgress progress, IWallet wallet, ILives lives,
            IAppNavigator navigator, PopupStack popups, IPopup settings, IUpgradeService upgrades = null,
            Action<UpgradeBranch> openUpgrades = null)
        {
            _upgrades = upgrades;
            _openUpgrades = openUpgrades;
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _levels = levels ?? throw new ArgumentNullException(nameof(levels));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _lives = lives ?? throw new ArgumentNullException(nameof(lives));
            _navigator = navigator;
            _popups = popups;
            _settings = settings;
            NextLevelIndex = FurthestUnlocked();

            _view.PlayRequested += OnPlayRequested;
            _view.SettingsRequested += OnSettingsRequested;
            _wallet.Changed += OnCoinsChanged;
            _lives.Changed += OnLivesChanged;
            _view.UpgradeShortcutRequested += OnUpgradeShortcutRequested;
            if (_upgrades != null) _upgrades.Changed += OnUpgradesChanged;

            _view.SetProfileAvailable(false);
            _view.SetStoreAvailable(false);
            _view.SetSettingsAvailable(_popups != null && _settings != null);
            OnCoinsChanged();
            OnLivesChanged();
            RefreshShortcuts();
        }

        /// <summary>Index of the level PLAY starts; -1 when none is unlocked (empty catalog).</summary>
        public int NextLevelIndex { get; }

        private bool CanPlay => _navigator != null && NextLevelIndex >= 0 && _lives.Current > 0;

        public void Dispose()
        {
            _view.PlayRequested -= OnPlayRequested;
            _view.SettingsRequested -= OnSettingsRequested;
            _wallet.Changed -= OnCoinsChanged;
            _lives.Changed -= OnLivesChanged;
            _view.UpgradeShortcutRequested -= OnUpgradeShortcutRequested;
            if (_upgrades != null) _upgrades.Changed -= OnUpgradesChanged;
        }

        private bool CanOpenUpgrades(UpgradeBranch branch) => _upgrades != null && _openUpgrades != null && _upgrades.Has(branch);

        private void RefreshShortcuts()
        {
            RefreshShortcut(UpgradeBranch.Tires);
            RefreshShortcut(UpgradeBranch.Body);
            RefreshShortcut(UpgradeBranch.Nitro);
        }

        private void RefreshShortcut(UpgradeBranch branch)
        {
            int level = _upgrades != null ? _upgrades.GetLevel(branch) : 0;
            int max = _upgrades != null ? _upgrades.GetMaxLevel(branch) : 0;
            _view.SetUpgradeShortcut(branch, level, max, CanOpenUpgrades(branch));
        }

        private void OnUpgradesChanged(UpgradeBranch branch) => RefreshShortcut(branch);

        private void OnUpgradeShortcutRequested(UpgradeBranch branch)
        {
            if (CanOpenUpgrades(branch)) _openUpgrades(branch);
        }

        private int FurthestUnlocked()
        {
            for (int i = _levels.Count - 1; i >= 0; i--)
                if (_levels[i] != null && _progress.IsUnlocked(_levels[i].Id, i)) return i;
            return -1;
        }

        private void OnCoinsChanged() => _view.SetCoins(_wallet.Coins);

        private void OnLivesChanged()
        {
            _view.SetLives(_lives.Current, _lives.Max);
            if (_lives.IsFull)
            {
                _view.SetRefillTimer(false, 0, 0);
            }
            else
            {
                int seconds = Mathf.CeilToInt(_lives.SecondsToNextLife);
                _view.SetRefillTimer(true, seconds / 60, seconds % 60);
            }

            _view.SetPlay(NextLevelIndex + 1, CanPlay);
        }

        private void OnPlayRequested()
        {
            if (CanPlay) _navigator.StartRace(_levels[NextLevelIndex]);
        }

        private void OnSettingsRequested()
        {
            if (_popups != null && _settings != null) _popups.Open(_settings);
        }
    }
}
