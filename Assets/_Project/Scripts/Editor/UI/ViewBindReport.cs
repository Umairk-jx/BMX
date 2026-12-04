using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace BMX.Editor.UI
{
    /// <summary>Result of an Auto-Bind or Collect run, logged once.</summary>
    public sealed class ViewBindReport
    {
        public readonly List<string> Bound = new List<string>();
        public readonly List<string> Created = new List<string>();
        public readonly List<string> AlreadySet = new List<string>();
        public readonly List<string> Missing = new List<string>();
        public readonly List<string> Notes = new List<string>();

        public void Log(string title, Object context)
        {
            var text = new StringBuilder(title);
            Append(text, "bound", Bound);
            Append(text, "created", Created);
            Append(text, "already set", AlreadySet);
            Append(text, "missing", Missing);
            for (int i = 0; i < Notes.Count; i++) text.Append("\n  ").Append(Notes[i]);

            if (Missing.Count > 0) Debug.LogWarning(text.ToString(), context);
            else Debug.Log(text.ToString(), context);
        }

        private static void Append(StringBuilder text, string label, List<string> names)
        {
            if (names.Count > 0) text.Append("\n  ").Append(label).Append(": ").Append(string.Join(", ", names));
        }
    }
}
