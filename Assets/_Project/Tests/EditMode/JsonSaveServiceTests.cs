using System;
using System.IO;
using BMX.Core.Save;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class JsonSaveServiceTests
    {
        private sealed class RenameCoinMigration : ISaveMigration
        {
            public int Calls;

            public int FromVersion => 0;

            public string Migrate(string json)
            {
                Calls++;
                return json.Replace("\"coin\"", "\"_coins\"");
            }
        }

        private string _directory;
        private JsonSaveService _service;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "bmx_save_tests_" + Guid.NewGuid().ToString("N"));
            _service = new JsonSaveService(_directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
        }

        [Test]
        public void NoFile_LoadsFreshDataAtCurrentVersion()
        {
            Assert.IsFalse(_service.Exists);

            SaveData data = _service.Load();

            Assert.AreEqual(SaveData.CurrentVersion, data.Version);
            Assert.AreEqual(0, data.Coins);
            Assert.AreEqual(0, data.UnlockedLevels.Count);
        }

        [Test]
        public void RoundTrip_PreservesEveryField()
        {
            SaveData data = CreateSample();

            _service.Save(data);
            SaveData loaded = new JsonSaveService(_directory).Load();

            Assert.AreEqual(SaveData.CurrentVersion, loaded.Version);
            Assert.AreEqual(1250, loaded.Coins);
            Assert.AreEqual(3, loaded.GetUpgradeLevel("tires"));
            Assert.AreEqual(1, loaded.GetUpgradeLevel("body"));
            Assert.AreEqual(0, loaded.GetUpgradeLevel("nitro"));
            Assert.IsTrue(loaded.IsLevelUnlocked("ride_test"));
            Assert.IsTrue(loaded.IsLevelUnlocked("canyon"));
            Assert.IsFalse(loaded.IsLevelUnlocked("city"));
            Assert.IsTrue(loaded.TryGetBestPosition("ride_test", out int best));
            Assert.AreEqual(2, best);
            Assert.IsFalse(loaded.TryGetBestPosition("canyon", out _));
        }

        [Test]
        public void SecondSave_Overwrites_KeepsBackup_AndLeavesNoTempFile()
        {
            SaveData data = CreateSample();
            _service.Save(data);
            data.Coins = 99;
            _service.Save(data);

            Assert.AreEqual(99, _service.Load().Coins);
            Assert.IsTrue(File.Exists(_service.FilePath + ".bak"));
            Assert.IsFalse(File.Exists(_service.FilePath + ".tmp"));
        }

        [Test]
        public void CorruptMainFile_FallsBackToBackup()
        {
            SaveData data = CreateSample();
            _service.Save(data);
            data.Coins = 99;
            _service.Save(data);
            File.WriteAllText(_service.FilePath, "{ not json");

            Assert.AreEqual(1250, _service.Load().Coins);
        }

        [Test]
        public void CorruptFile_WithoutBackup_LoadsFreshData()
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(_service.FilePath, "{ not json");

            SaveData data = _service.Load();

            Assert.AreEqual(0, data.Coins);
            Assert.AreEqual(SaveData.CurrentVersion, data.Version);
        }

        [Test]
        public void Version0_RunsMigration_AndStampsCurrentVersion()
        {
            var migration = new RenameCoinMigration();
            var service = new JsonSaveService(_directory, new ISaveMigration[] { migration });
            File.WriteAllText(service.FilePath, "{\"coin\":40,\"_unlockedLevels\":[\"ride_test\"]}");

            SaveData data = service.Load();

            Assert.AreEqual(1, migration.Calls);
            Assert.AreEqual(40, data.Coins);
            Assert.IsTrue(data.IsLevelUnlocked("ride_test"));
            Assert.AreEqual(SaveData.CurrentVersion, data.Version);
        }

        [Test]
        public void CurrentVersion_SkipsMigrations()
        {
            var migration = new RenameCoinMigration();
            new JsonSaveService(_directory).Save(CreateSample());

            new JsonSaveService(_directory, new ISaveMigration[] { migration }).Load();

            Assert.AreEqual(0, migration.Calls);
        }

        [Test]
        public void NewerVersion_LoadsKnownFields_AndKeepsItsVersion()
        {
            int newer = SaveData.CurrentVersion + 5;
            File.WriteAllText(_service.FilePath, $"{{\"_version\":{newer},\"_coins\":7,\"_futureField\":true}}");

            SaveData data = _service.Load();

            Assert.AreEqual(7, data.Coins);
            Assert.AreEqual(newer, data.Version);
        }

        [Test]
        public void NegativeCoinsInFile_AreClampedToZero()
        {
            File.WriteAllText(_service.FilePath, $"{{\"_version\":{SaveData.CurrentVersion},\"_coins\":-30}}");

            Assert.AreEqual(0, _service.Load().Coins);
        }

        [Test]
        public void Delete_RemovesSaveAndBackup()
        {
            _service.Save(CreateSample());
            _service.Save(CreateSample());

            _service.Delete();

            Assert.IsFalse(_service.Exists);
            Assert.AreEqual(0, _service.Load().Coins);
        }

        [Test]
        public void SaveData_RecordPosition_KeepsBest_AndUnlockIsIdempotent()
        {
            var data = new SaveData();

            Assert.IsTrue(data.RecordPosition("ride_test", 3));
            Assert.IsFalse(data.RecordPosition("ride_test", 4));
            Assert.IsTrue(data.RecordPosition("ride_test", 1));
            Assert.IsTrue(data.TryGetBestPosition("ride_test", out int best));
            Assert.AreEqual(1, best);

            Assert.IsTrue(data.UnlockLevel("canyon"));
            Assert.IsFalse(data.UnlockLevel("canyon"));
            Assert.AreEqual(1, data.UnlockedLevels.Count);

            data.SetUpgradeLevel("tires", 2);
            data.SetUpgradeLevel("tires", 4);
            Assert.AreEqual(4, data.GetUpgradeLevel("tires"));
        }

        private static SaveData CreateSample()
        {
            var data = new SaveData { Coins = 1250 };
            data.SetUpgradeLevel("tires", 3);
            data.SetUpgradeLevel("body", 1);
            data.UnlockLevel("ride_test");
            data.UnlockLevel("canyon");
            data.RecordPosition("ride_test", 2);
            return data;
        }
    }
}
