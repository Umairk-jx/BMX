namespace BMX.Core.Save
{
    /// <summary>
    /// D25, version 1 → 2: adds <c>"_lives":-1</c> (full; the refill timer starts on the first lost life) so existing players keep
    /// a full set instead of 0. <c>_lastRefillUtc</c> needs nothing (0 is unused while lives are full).
    /// </summary>
    public sealed class SaveMigrationV1Lives : ISaveMigration
    {
        private const string LivesField = "\"_lives\":-1";

        public int FromVersion => 1;

        public string Migrate(string json) => SaveJson.InsertFirstField(json, LivesField);
    }
}
