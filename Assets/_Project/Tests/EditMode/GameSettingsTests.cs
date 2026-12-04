using BMX.Core.Audio;
using BMX.Core.Save;
using BMX.Core.Services;
using BMX.Meta.Settings;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class GameSettingsTests
    {
        private sealed class FakeVolumes : IAudioVolumes
        {
            public bool Music = true;
            public bool Sfx = true;
            public void SetMusicOn(bool on) => Music = on;
            public void SetSfxOn(bool on) => Sfx = on;
        }

        private sealed class FakeHaptics : IHaptics
        {
            public bool Enabled { get; set; } = true;
            public void Light() { }
            public void Medium() { }
        }

        private SaveData _data;
        private InMemorySaveService _save;
        private FakeVolumes _volumes;
        private FakeHaptics _haptics;
        private GameSettings _settings;

        [SetUp]
        public void SetUp()
        {
            _data = new SaveData();
            _save = new InMemorySaveService();
            _volumes = new FakeVolumes();
            _haptics = new FakeHaptics();
            _settings = new GameSettings(_data, _save, _volumes, _haptics);
        }

        [Test]
        public void Fresh_AllOn()
        {
            Assert.IsTrue(_settings.Music);
            Assert.IsTrue(_settings.Sfx);
            Assert.IsTrue(_settings.Haptics);
        }

        [Test]
        public void Toggle_SavesAppliesAndNotifies()
        {
            int changed = 0;
            _settings.Changed += () => changed++;

            _settings.Music = false;
            _settings.Haptics = false;
            _settings.Haptics = false;

            Assert.AreEqual(2, changed);
            Assert.IsFalse(_volumes.Music);
            Assert.IsTrue(_volumes.Sfx);
            Assert.IsFalse(_haptics.Enabled);
            SaveData loaded = _save.Load();
            Assert.IsFalse(loaded.Settings.Music);
            Assert.IsTrue(loaded.Settings.Sfx);
            Assert.IsFalse(loaded.Settings.Haptics);
        }

        [Test]
        public void Apply_PushesSavedValues()
        {
            _data.Settings.Sfx = false;
            _data.Settings.Haptics = false;

            _settings.Apply();

            Assert.IsTrue(_volumes.Music);
            Assert.IsFalse(_volumes.Sfx);
            Assert.IsFalse(_haptics.Enabled);
        }

        [Test]
        public void MigrationV2_AddsSettingsAllOn()
        {
            var migration = new SaveMigrationV2Settings();

            SaveData migrated = JsonUtility.FromJson<SaveData>(migration.Migrate("{\"_version\":2,\"_coins\":40}"));
            Assert.AreEqual(40, migrated.Coins);
            Assert.IsTrue(migrated.Settings.Music);
            Assert.IsTrue(migrated.Settings.Sfx);
            Assert.IsTrue(migrated.Settings.Haptics);
            Assert.IsTrue(JsonUtility.FromJson<SaveData>(migration.Migrate("{ }")).Settings.Haptics);
        }
    }
}
