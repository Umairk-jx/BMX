using System;
using BMX.Meta.Upgrades;

namespace BMX.UI.Menu
{
    /// <summary>D27 Main Screen (home): Play, Settings, lives + refill timer, coins; Profile / Store wait for their designs.</summary>
    public interface IMainScreenView
    {
        event Action PlayRequested;
        event Action SettingsRequested;
        /// <summary>G6: a branch shortcut was tapped (opens Upgrades on that branch).</summary>
        event Action<UpgradeBranch> UpgradeShortcutRequested;

        /// <summary>G6: level shown on a branch shortcut; <paramref name="available"/> false = no Upgrades screen or branch.</summary>
        void SetUpgradeShortcut(UpgradeBranch branch, int level, int maxLevel, bool available);

        void SetCoins(int coins);
        void SetLives(int current, int max);

        /// <summary>Time to the next life; hidden when full.</summary>
        void SetRefillTimer(bool visible, int minutes, int seconds);

        /// <param name="levelNumber">1-based; 0 = no level.</param>
        void SetPlay(int levelNumber, bool available);

        void SetSettingsAvailable(bool available);
        void SetProfileAvailable(bool available);
        void SetStoreAvailable(bool available);
    }
}
