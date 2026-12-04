using System;
using UnityEngine;

namespace BMX.Core.Save
{
    /// <summary>Saved level of one upgrade branch (e.g. "tires").</summary>
    [Serializable]
    public struct UpgradeLevelRecord
    {
        [SerializeField] private string _branchId;
        [SerializeField] private int _level;

        public UpgradeLevelRecord(string branchId, int level)
        {
            _branchId = branchId;
            _level = level;
        }

        public string BranchId => _branchId;
        public int Level => _level;
    }
}
