using System.Text;

namespace BMX.Editor.UI
{
    /// <summary>
    /// D22 name rule: a serialized field binds to a child whose name equals the field name without its prefix ("_" or "m_"),
    /// ignoring case, underscores, spaces and dashes. "_playButton" ↔ "PlayButton", "play_button", "Play Button".
    /// </summary>
    public static class ViewBindingNames
    {
        public static bool Matches(string fieldName, string objectName)
        {
            string field = Normalize(fieldName);
            return field.Length > 0 && field == Normalize(objectName);
        }

        /// <summary>Lower-case key without prefix and separators.</summary>
        public static string Normalize(string name)
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;

            var builder = new StringBuilder(name.Length);
            for (int i = PrefixLength(name); i < name.Length; i++)
            {
                char c = name[i];
                if (c == '_' || c == ' ' || c == '-') continue;
                builder.Append(char.ToLowerInvariant(c));
            }

            return builder.ToString();
        }

        /// <summary>Child name for a created element: "_playButton" → "PlayButton".</summary>
        public static string ToObjectName(string fieldName)
        {
            if (string.IsNullOrEmpty(fieldName)) return string.Empty;

            int start = PrefixLength(fieldName);
            while (start < fieldName.Length && fieldName[start] == '_') start++;
            if (start >= fieldName.Length) return fieldName;

            return char.ToUpperInvariant(fieldName[start]) + fieldName.Substring(start + 1);
        }

        private static int PrefixLength(string name) =>
            name.Length > 2 && name[0] == 'm' && name[1] == '_' ? 2 : 0;
    }
}
