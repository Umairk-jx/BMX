namespace BMX.Meta.Progress
{
    /// <summary>Level unlocks and best positions (persisted in SaveData). Levels are keyed by their stable id.</summary>
    public interface ILevelProgress
    {
        /// <summary><paramref name="unlockIndex"/> = position in the unlock sequence; index 0 is always unlocked.</summary>
        bool IsUnlocked(string levelId, int unlockIndex);

        bool TryGetBestPosition(string levelId, out int position);

        /// <summary>Unlocks this and the next level and keeps the best position. True when the position is a new best.</summary>
        bool RecordFinish(string levelId, int position, string nextLevelId);
    }
}
