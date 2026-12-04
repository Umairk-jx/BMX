using System;
using BMX.Core.Save;

namespace BMX.Meta.Progress
{
    /// <summary>GDD: no level requires a purchase; finishing a level unlocks the next one. Reads and writes <see cref="SaveData"/>.</summary>
    public sealed class LevelProgress : ILevelProgress
    {
        private readonly SaveData _data;

        public LevelProgress(SaveData data)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
        }

        public bool IsUnlocked(string levelId, int unlockIndex) => unlockIndex == 0 || _data.IsLevelUnlocked(levelId);

        public bool TryGetBestPosition(string levelId, out int position)
        {
            if (!string.IsNullOrEmpty(levelId)) return _data.TryGetBestPosition(levelId, out position);

            position = 0;
            return false;
        }

        public bool RecordFinish(string levelId, int position, string nextLevelId)
        {
            if (string.IsNullOrEmpty(levelId)) throw new ArgumentException("Level id is empty.", nameof(levelId));

            _data.UnlockLevel(levelId);
            if (!string.IsNullOrEmpty(nextLevelId)) _data.UnlockLevel(nextLevelId);
            return _data.RecordPosition(levelId, position);
        }
    }
}
