using System;
using System.Collections.Generic;
using UnityEngine;

namespace BMX.Core.Save
{
    /// <summary>
    /// Everything persisted between launches (JsonUtility-serialized): coins, lives + refill timestamp (v2), settings (v3),
    /// upgrade levels per branch, unlocked levels and the best position per level.
    /// Bump <see cref="CurrentVersion"/> and add an <see cref="ISaveMigration"/> when the layout changes.
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 3;
        /// <summary><see cref="Lives"/> value for a full set that was never spent (fresh or migrated saves).</summary>
        public const int FullLives = -1;

        [SerializeField] private int _version = CurrentVersion;
        [SerializeField] private int _coins;
        [SerializeField] private List<UpgradeLevelRecord> _upgradeLevels = new List<UpgradeLevelRecord>();
        [SerializeField] private List<string> _unlockedLevels = new List<string>();
        [SerializeField] private List<BestPositionRecord> _bestPositions = new List<BestPositionRecord>();
        [SerializeField] private bool _adsRemoved;
        [SerializeField] private int _lives = FullLives;
        [SerializeField] private long _lastRefillUtc;
        [SerializeField] private SettingsData _settings = new SettingsData();

        public int Version
        {
            get => _version;
            internal set => _version = value;
        }

        public int Coins
        {
            get => _coins;
            set => _coins = Mathf.Max(0, value);
        }

        /// <summary>D23: Remove Ads bought (or restored). Absent in older save files = false (no migration needed).</summary>
        public bool AdsRemoved
        {
            get => _adsRemoved;
            set => _adsRemoved = value;
        }

        /// <summary>D25: lives left; <see cref="FullLives"/> (-1) = full, never spent. Interpreted by Meta Lives (max comes from LivesSettings).</summary>
        public int Lives
        {
            get => _lives;
            set => _lives = Mathf.Max(FullLives, value);
        }

        /// <summary>D25: UTC ticks when the current refill period started (meaningful only while lives are below max).</summary>
        public long LastRefillUtc
        {
            get => _lastRefillUtc;
            set => _lastRefillUtc = value;
        }

        /// <summary>G9 (v3): Music / SFX / Haptics toggles. Never null.</summary>
        public SettingsData Settings => _settings;

        public IReadOnlyList<string> UnlockedLevels => _unlockedLevels;

        /// <summary>0 when the branch was never upgraded.</summary>
        public int GetUpgradeLevel(string branchId)
        {
            int index = IndexOfUpgrade(branchId);
            return index < 0 ? 0 : _upgradeLevels[index].Level;
        }

        public void SetUpgradeLevel(string branchId, int level)
        {
            if (string.IsNullOrEmpty(branchId)) throw new ArgumentException("Branch id is empty.", nameof(branchId));

            var record = new UpgradeLevelRecord(branchId, Mathf.Max(0, level));
            int index = IndexOfUpgrade(branchId);
            if (index < 0) _upgradeLevels.Add(record);
            else _upgradeLevels[index] = record;
        }

        public bool IsLevelUnlocked(string levelId) => !string.IsNullOrEmpty(levelId) && _unlockedLevels.Contains(levelId);

        /// <summary>True when the level was newly unlocked.</summary>
        public bool UnlockLevel(string levelId)
        {
            if (string.IsNullOrEmpty(levelId)) throw new ArgumentException("Level id is empty.", nameof(levelId));
            if (_unlockedLevels.Contains(levelId)) return false;

            _unlockedLevels.Add(levelId);
            return true;
        }

        public bool TryGetBestPosition(string levelId, out int position)
        {
            int index = IndexOfBest(levelId);
            position = index < 0 ? 0 : _bestPositions[index].Position;
            return index >= 0;
        }

        /// <summary>Keeps the better (lower) position; true when <paramref name="position"/> is a new best.</summary>
        public bool RecordPosition(string levelId, int position)
        {
            if (string.IsNullOrEmpty(levelId)) throw new ArgumentException("Level id is empty.", nameof(levelId));
            if (position < 1) throw new ArgumentOutOfRangeException(nameof(position), position, "Positions start at 1.");

            int index = IndexOfBest(levelId);
            if (index >= 0 && _bestPositions[index].Position <= position) return false;

            var record = new BestPositionRecord(levelId, position);
            if (index < 0) _bestPositions.Add(record);
            else _bestPositions[index] = record;
            return true;
        }

        /// <summary>Repairs values a hand-edited or partial file may contain (null lists, negative coins).</summary>
        internal void Normalize()
        {
            _coins = Mathf.Max(0, _coins);
            _lives = Mathf.Max(FullLives, _lives);
            if (_upgradeLevels == null) _upgradeLevels = new List<UpgradeLevelRecord>();
            if (_unlockedLevels == null) _unlockedLevels = new List<string>();
            if (_bestPositions == null) _bestPositions = new List<BestPositionRecord>();
            if (_settings == null) _settings = new SettingsData();
        }

        private int IndexOfUpgrade(string branchId)
        {
            for (int i = 0; i < _upgradeLevels.Count; i++)
                if (_upgradeLevels[i].BranchId == branchId) return i;
            return -1;
        }

        private int IndexOfBest(string levelId)
        {
            for (int i = 0; i < _bestPositions.Count; i++)
                if (_bestPositions[i].LevelId == levelId) return i;
            return -1;
        }
    }
}
