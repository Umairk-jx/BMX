using BMX.Editor.Track;
using BMX.Gameplay.Track;
using UnityEditor;
using UnityEngine;

namespace BMX.Editor.Inspectors
{
    /// <summary>D19: snaps on Inspector edits; Scene arrows move the anchor along the track (blue = distance) and across it (red = lateral).
    /// The Move tool is hidden while an anchor is selected, since the anchor owns the transform.</summary>
    [CustomEditor(typeof(TrackAnchor))]
    [CanEditMultipleObjects]
    internal sealed class TrackAnchorEditor : UnityEditor.Editor
    {
        private bool _toolsWereHidden;

        private void OnEnable()
        {
            _toolsWereHidden = Tools.hidden;
            Tools.hidden = true;
        }

        private void OnDisable() => Tools.hidden = _toolsWereHidden;

        public override void OnInspectorGUI()
        {
            if (DrawDefaultInspector()) SnapTargets();

            if (((TrackAnchor)target).Track == null)
                EditorGUILayout.HelpBox("No TrackPath assigned or in the parents; the anchor cannot snap.", MessageType.Warning);

            using (new EditorGUI.DisabledScope(Application.isPlaying))
            {
                if (GUILayout.Button("Snap Now")) SnapTargets();
            }
        }

        private void OnSceneGUI()
        {
            var anchor = (TrackAnchor)target;
            TrackPath track = anchor.Track;
            if (track == null || Application.isPlaying) return;

            track.EditorRefresh();
            Pose frame = track.Evaluate(anchor.Distance, anchor.Lateral);
            Vector3 position = anchor.transform.position;
            float size = HandleUtility.GetHandleSize(position);

            Handles.color = Handles.zAxisColor;
            DrawSlider(anchor, "_distance", position, frame.rotation * Vector3.forward, size, anchor.Distance, true);
            Handles.color = Handles.xAxisColor;
            DrawSlider(anchor, "_lateral", position, frame.rotation * Vector3.right, size, anchor.Lateral, false);
        }

        private static void DrawSlider(TrackAnchor anchor, string property, Vector3 position, Vector3 direction, float size, float value, bool positive)
        {
            EditorGUI.BeginChangeCheck();
            Vector3 moved = Handles.Slider(position, direction, size, Handles.ArrowHandleCap, 0f);
            if (!EditorGUI.EndChangeCheck()) return;

            float next = value + Vector3.Dot(moved - position, direction);
            var serialized = new SerializedObject(anchor);
            serialized.FindProperty(property).floatValue = positive ? Mathf.Max(0f, next) : next;
            serialized.ApplyModifiedProperties();
            TrackAnchorTools.Snap(anchor, true);
        }

        private void SnapTargets()
        {
            for (int i = 0; i < targets.Length; i++) TrackAnchorTools.Snap((TrackAnchor)targets[i], true);
        }
    }
}
