namespace BMX.Core.Save
{
    /// <summary>
    /// G9, version 2 → 3: adds <c>"_settings"</c> with Music, SFX and Haptics on, written explicitly so existing players never
    /// load with everything muted.
    /// </summary>
    public sealed class SaveMigrationV2Settings : ISaveMigration
    {
        private const string SettingsField = "\"_settings\":{\"_music\":true,\"_sfx\":true,\"_haptics\":true}";

        public int FromVersion => 2;

        public string Migrate(string json) => SaveJson.InsertFirstField(json, SettingsField);
    }
}
