namespace BMX.Core.Save
{
    /// <summary>
    /// Migration hook: upgrades raw save JSON from <see cref="FromVersion"/> to FromVersion + 1 (rename / move / convert fields).
    /// Versions without a migration just pick up defaults for new fields.
    /// </summary>
    public interface ISaveMigration
    {
        int FromVersion { get; }

        string Migrate(string json);
    }
}
