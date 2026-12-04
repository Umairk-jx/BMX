using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace BMX.Core.Save
{
    /// <summary>
    /// <see cref="ISaveService"/> writing <see cref="SaveData"/> as JSON (default: Application.persistentDataPath/save.json).
    /// Save: write + flush a temp file, then swap it in (File.Replace keeps the previous save as .bak; copy fallback where Replace
    /// is unsupported). Load: main file, else the backup, else fresh data; older versions run the <see cref="ISaveMigration"/> chain.
    /// The default constructor registers the game's migrations (v1 → v2 lives).
    /// </summary>
    public sealed class JsonSaveService : ISaveService
    {
        public const string DefaultFileName = "save.json";
        private const string TempSuffix = ".tmp";
        private const string BackupSuffix = ".bak";

        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        private readonly string _path;
        private readonly string _tempPath;
        private readonly string _backupPath;
        private readonly IReadOnlyList<ISaveMigration> _migrations;

        public JsonSaveService() : this(Application.persistentDataPath, new ISaveMigration[] { new SaveMigrationV1Lives(), new SaveMigrationV2Settings() })
        {
        }

        /// <param name="migrations">Optional; at most one per FromVersion.</param>
        public JsonSaveService(string directory, IReadOnlyList<ISaveMigration> migrations = null, string fileName = DefaultFileName)
        {
            if (string.IsNullOrEmpty(directory)) throw new ArgumentException("Save directory is empty.", nameof(directory));
            if (string.IsNullOrEmpty(fileName)) throw new ArgumentException("Save file name is empty.", nameof(fileName));

            Directory.CreateDirectory(directory);
            _path = Path.Combine(directory, fileName);
            _tempPath = _path + TempSuffix;
            _backupPath = _path + BackupSuffix;
            _migrations = migrations ?? Array.Empty<ISaveMigration>();
        }

        public string FilePath => _path;
        public bool Exists => File.Exists(_path) || File.Exists(_backupPath);

        public SaveData Load()
        {
            if (TryRead(_path, out SaveData data)) return data;

            if (TryRead(_backupPath, out data))
            {
                Debug.LogWarning($"{nameof(JsonSaveService)}: '{_path}' missing or unreadable; restored the backup.");
                return data;
            }

            return new SaveData();
        }

        public void Save(SaveData data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));

            WriteFlushed(_tempPath, JsonUtility.ToJson(data));
            if (!File.Exists(_path))
            {
                File.Move(_tempPath, _path);
                return;
            }

            try
            {
                File.Replace(_tempPath, _path, _backupPath);
            }
            catch (Exception e) when (e is PlatformNotSupportedException || e is IOException)
            {
                File.Copy(_path, _backupPath, true);
                File.Copy(_tempPath, _path, true);
                File.Delete(_tempPath);
            }
        }

        public void Delete()
        {
            DeleteIfExists(_path);
            DeleteIfExists(_tempPath);
            DeleteIfExists(_backupPath);
        }

        private bool TryRead(string path, out SaveData data)
        {
            data = null;
            if (!File.Exists(path)) return false;

            try
            {
                data = Parse(File.ReadAllText(path, Utf8NoBom));
            }
            catch (Exception e) when (e is ArgumentException || e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"{nameof(JsonSaveService)}: could not read '{path}': {e.Message}");
                return false;
            }

            return data != null;
        }

        private SaveData Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;

            int version = JsonUtility.FromJson<SaveVersionHeader>(json).Version;
            if (version > SaveData.CurrentVersion)
                Debug.LogWarning($"{nameof(JsonSaveService)}: save version {version} is newer than {SaveData.CurrentVersion}; unknown fields are ignored.");

            for (int from = version; from < SaveData.CurrentVersion; from++)
            {
                ISaveMigration migration = FindMigration(from);
                if (migration != null) json = migration.Migrate(json);
            }

            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data == null) return null;

            data.Normalize();
            data.Version = Mathf.Max(version, SaveData.CurrentVersion);
            return data;
        }

        private ISaveMigration FindMigration(int fromVersion)
        {
            for (int i = 0; i < _migrations.Count; i++)
                if (_migrations[i] != null && _migrations[i].FromVersion == fromVersion) return _migrations[i];
            return null;
        }

        private static void WriteFlushed(string path, string json)
        {
            byte[] bytes = Utf8NoBom.GetBytes(json);
            using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }
        }

        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
