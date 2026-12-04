using System;
using System.Collections.Generic;
using BMX.Core.Save;
using BMX.Meta.Economy;
using UnityEngine;

namespace BMX.Meta.Upgrades
{
    /// <summary>
    /// D26 / §4.11: levels stored in <see cref="SaveData"/> (by <see cref="UpgradeBranchIds"/>) and clamped to the definition's max.
    /// <see cref="TryBuy"/> spends through <see cref="IWallet"/> and saves the new level at once.
    /// </summary>
    public sealed class UpgradeService : IUpgradeService
    {
        private readonly UpgradeBranchDefinition[] _branches = new UpgradeBranchDefinition[UpgradeBranchIds.Count];
        private readonly SaveData _data;
        private readonly ISaveService _save;
        private readonly IWallet _wallet;

        public UpgradeService(IReadOnlyList<UpgradeBranchDefinition> branches, SaveData data, ISaveService save, IWallet wallet)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _save = save ?? throw new ArgumentNullException(nameof(save));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            if (branches == null) return;

            for (int i = 0; i < branches.Count; i++)
            {
                UpgradeBranchDefinition definition = branches[i];
                if (definition == null) continue;

                int index = Index(definition.Branch);
                if (_branches[index] == null) _branches[index] = definition;
                else Debug.LogWarning($"{nameof(UpgradeService)}: two definitions for the {definition.Branch} branch; '{definition.name}' ignored.", definition);
            }
        }

        public event Action<UpgradeBranch> Changed;

        public bool Has(UpgradeBranch branch) => _branches[Index(branch)] != null;

        public UpgradeBranchDefinition GetDefinition(UpgradeBranch branch) => _branches[Index(branch)];

        public int GetLevel(UpgradeBranch branch)
        {
            UpgradeBranchDefinition definition = _branches[Index(branch)];
            if (definition == null) return 0;

            int saved = _data.GetUpgradeLevel(branch.ToId());
            return saved < 0 ? 0 : saved > definition.MaxLevel ? definition.MaxLevel : saved;
        }

        public int GetMaxLevel(UpgradeBranch branch)
        {
            UpgradeBranchDefinition definition = _branches[Index(branch)];
            return definition != null ? definition.MaxLevel : 0;
        }

        public bool IsMaxed(UpgradeBranch branch) => GetLevel(branch) >= GetMaxLevel(branch);

        public int GetNextCost(UpgradeBranch branch)
        {
            if (IsMaxed(branch)) return -1;
            return _branches[Index(branch)].GetStep(GetLevel(branch) + 1).Cost;
        }

        public bool CanBuy(UpgradeBranch branch)
        {
            int cost = GetNextCost(branch);
            return cost >= 0 && cost <= _wallet.Coins;
        }

        public bool TryBuy(UpgradeBranch branch)
        {
            int cost = GetNextCost(branch);
            if (cost < 0 || !_wallet.TrySpend(cost)) return false;

            _data.SetUpgradeLevel(branch.ToId(), GetLevel(branch) + 1);
            _save.Save(_data);
            Changed?.Invoke(branch);
            return true;
        }

        public UpgradePreview PreviewStats(UpgradeBranch branch)
        {
            UpgradeBranchDefinition definition = _branches[Index(branch)];
            if (definition == null) return new UpgradePreview(0, 0, 0f, 0f);

            int level = GetLevel(branch);
            float current = definition.StatTotal(level);
            float next = level < definition.MaxLevel ? definition.StatTotal(level + 1) : current;
            return new UpgradePreview(level, definition.MaxLevel, current, next);
        }

        private static int Index(UpgradeBranch branch)
        {
            int index = (int)branch;
            if (index < 0 || index >= UpgradeBranchIds.Count)
                throw new ArgumentOutOfRangeException(nameof(branch), branch, "Unknown upgrade branch.");
            return index;
        }
    }
}
