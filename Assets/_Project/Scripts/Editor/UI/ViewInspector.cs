using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BMX.Editor.UI
{
    /// <summary>
    /// D22 reusable base inspector. As a fallback (used only where no other custom editor exists) it draws Unity's default
    /// inspector for every MonoBehaviour and adds Auto-Bind buttons on Views (type name ends with "View"). Custom View
    /// inspectors can derive from it, or call <see cref="DrawAutoBindButtons"/> from their own OnInspectorGUI.
    /// </summary>
    [CustomEditor(typeof(MonoBehaviour), true, isFallback = true)]
    [CanEditMultipleObjects]
    public class ViewInspector : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);
            if (target != null && ViewAutoBinder.IsView(target.GetType())) root.Add(new IMGUIContainer(DrawAutoBindButtons));
            return root;
        }

        protected void DrawAutoBindButtons()
        {
            EditorGUILayout.Space();
            using (new EditorGUI.DisabledScope(Application.isPlaying))
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Auto-Bind")) BindTargets(false);
                if (GUILayout.Button("Auto-Bind + Create Missing")) BindTargets(true);
            }
        }

        private void BindTargets(bool createMissing)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] is MonoBehaviour view)
                    ViewAutoBinder.Bind(view, createMissing).Log($"Auto-Bind '{view.name}' ({view.GetType().Name})", view);
            }

            serializedObject.Update();
        }
    }
}
