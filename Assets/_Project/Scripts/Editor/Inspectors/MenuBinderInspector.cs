using BMX.Editor.UI;
using BMX.UI.Menu;
using UnityEditor;
using UnityEngine;

namespace BMX.Editor.Inspectors
{
    [CustomEditor(typeof(MenuBinder))]
    internal sealed class MenuBinderInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            if (Application.isPlaying) return;

            EditorGUILayout.Space();
            if (!GUILayout.Button("Collect Views")) return;

            var binder = (MenuBinder)target;
            SceneReferenceCollector.Collect(binder).Log($"Collect Views '{binder.name}'", binder);
            serializedObject.Update();
        }
    }
}
