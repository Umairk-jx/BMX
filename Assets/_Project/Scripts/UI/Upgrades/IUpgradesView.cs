using System;
using BMX.Meta.Upgrades;

namespace BMX.UI.Upgrades
{
    /// <summary>G6 Upgrades ("Gear Up", D27): Back, coins, bike preview, branch tabs, level + stat bar, Upgrade button.</summary>
    public interface IUpgradesView
    {
        event Action BackRequested;
        event Action UpgradeRequested;
        event Action<UpgradeBranch> BranchSelected;

        void SetCoins(int coins);

        /// <param name="available">False = the branch has no definition (tab disabled).</param>
        void SetTab(UpgradeBranch branch, bool selected, bool available);

        /// <summary>Selected branch: name, level n / max, stat bar now (0..1) and after the next purchase (0..1).</summary>
        void SetBranch(string displayName, int level, int maxLevel, float current, float next);

        /// <param name="cost">Price of the next level; ignored when <paramref name="maxed"/>.</param>
        void SetUpgradeButton(int cost, bool maxed, bool interactable);

        /// <summary>Preview camera on (screen open) or off, and the part to highlight.</summary>
        void SetPreview(bool visible, UpgradeBranch part);
    }
}
