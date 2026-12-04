using System;
using UnityEngine;

namespace BMX.Core.Save
{
    /// <summary><see cref="ISaveService"/> kept in memory (standalone Editor runs, tests). Load returns a copy.</summary>
    public sealed class InMemorySaveService : ISaveService
    {
        private string _json;

        public bool Exists => _json != null;

        public SaveData Load()
        {
            if (_json == null) return new SaveData();

            SaveData data = JsonUtility.FromJson<SaveData>(_json);
            data.Normalize();
            return data;
        }

        public void Save(SaveData data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));

            _json = JsonUtility.ToJson(data);
        }

        public void Delete() => _json = null;
    }
}
