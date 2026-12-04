using BMX.Gameplay.Levels;
using UnityEditor;
using UnityEngine;

namespace BMX.Editor.Inspectors
{
    [CustomEditor(typeof(LevelRoot))]
    internal sealed class LevelRootInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var root = (LevelRoot)target;
            if (!root.IsComplete)
                EditorGUILayout.HelpBox("Missing references. Collect fills them from this hierarchy.", MessageType.Warning);

            if (!GUILayout.Button("Collect")) return;

            Undo.RecordObject(root, "Collect Level References");
            root.Collect();
            EditorUtility.SetDirty(root);
            PrefabUtility.RecordPrefabInstancePropertyModifications(root);
        }
    }
}
