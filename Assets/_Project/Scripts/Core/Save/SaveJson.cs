namespace BMX.Core.Save
{
    /// <summary>Text helpers for <see cref="ISaveMigration"/>s (JsonUtility has no DOM).</summary>
    internal static class SaveJson
    {
        /// <summary>Inserts <paramref name="field"/> (<c>"name":value</c>) as the first member of the root object; no object = unchanged.</summary>
        public static string InsertFirstField(string json, string field)
        {
            int brace = json.IndexOf('{');
            if (brace < 0) return json;

            int next = brace + 1;
            while (next < json.Length && char.IsWhiteSpace(json[next])) next++;
            bool empty = next < json.Length && json[next] == '}';
            return json.Insert(brace + 1, empty ? field : field + ",");
        }
    }
}
