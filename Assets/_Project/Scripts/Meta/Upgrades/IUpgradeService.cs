using System;

namespace BMX.Meta.Upgrades
{
    /// <summary>D26 / §4.11: bought upgrade levels per branch, paid with wallet coins and saved at once.</summary>
    public interface IUpgradeService
    {
        /// <summary>Raised after a purchase, with the branch that changed.</summary>
        event Action<UpgradeBranch> Changed;

        /// <summary>False when no definition was given for the branch (it then reads as level 0 and maxed).</summary>
        bool Has(UpgradeBranch branch);

        UpgradeBranchDefinition GetDefinition(UpgradeBranch branch);
        int GetLevel(UpgradeBranch branch);
        int GetMaxLevel(UpgradeBranch branch);
        bool IsMaxed(UpgradeBranch branch);

        /// <summary>Price of the next level; -1 when maxed or the branch is missing.</summary>
        int GetNextCost(UpgradeBranch branch);

        /// <summary>Not maxed and the wallet holds the next cost.</summary>
        bool CanBuy(UpgradeBranch branch);

        /// <summary>Spends the next cost and raises the level by one; false (no change) when maxed or unaffordable.</summary>
        bool TryBuy(UpgradeBranch branch);

        UpgradePreview PreviewStats(UpgradeBranch branch);
    }
}
