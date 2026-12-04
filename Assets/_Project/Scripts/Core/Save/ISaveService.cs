namespace BMX.Core.Save
{
    /// <summary>Persists the player's single <see cref="SaveData"/>. Created once by GameRoot.</summary>
    public interface ISaveService
    {
        /// <summary>True when a save (or its backup) is on disk.</summary>
        bool Exists { get; }

        /// <summary>Loads and migrates the save to <see cref="SaveData.CurrentVersion"/>; fresh data when none or unreadable.</summary>
        SaveData Load();

        /// <summary>Writes atomically; the previous save is kept as a backup.</summary>
        void Save(SaveData data);

        /// <summary>Removes the save, its backup and any leftover temp file.</summary>
        void Delete();
    }
}
