using UnityEngine;

namespace BMX.Meta.Upgrades
{
    /// <summary>
    /// D26: tuning of one branch. Level 0 = nothing bought; level n = the first n <see cref="UpgradeStep"/>s bought.
    /// Data only; the bought level lives in SaveData.
    /// </summary>
    [CreateAssetMenu(menuName = "BMX/Meta/Upgrade Branch", fileName = "UpgradeBranch")]
    public sealed class UpgradeBranchDefinition : ScriptableObject
    {
        [SerializeField] private UpgradeBranch _branch;
        [SerializeField] private string _displayName = "Tires";
        [SerializeField, Tooltip("One entry per purchasable level, cheapest first.")]
        private UpgradeStep[] _steps = new UpgradeStep[0];

        public UpgradeBranch Branch => _branch;
        public string DisplayName => _displayName;
        public int MaxLevel => _steps != null ? _steps.Length : 0;

        /// <summary>Step bought to reach <paramref name="level"/> (1..MaxLevel).</summary>
        public UpgradeStep GetStep(int level) => _steps[Mathf.Clamp(level, 1, MaxLevel) - 1];

        /// <summary>Sum of the stat deltas of the first <paramref name="level"/> steps (0 at level 0).</summary>
        public float StatTotal(int level)
        {
            int count = Mathf.Clamp(level, 0, MaxLevel);
            float total = 0f;
            for (int i = 0; i < count; i++) total += _steps[i].StatDelta;
            return total;
        }

        /// <summary>Part model of the highest bought step that has one; null at level 0 or when none is set.</summary>
        public GameObject PartVisual(int level)
        {
            for (int i = Mathf.Clamp(level, 0, MaxLevel) - 1; i >= 0; i--)
                if (_steps[i].PartVisual != null) return _steps[i].PartVisual;
            return null;
        }
    }
}
