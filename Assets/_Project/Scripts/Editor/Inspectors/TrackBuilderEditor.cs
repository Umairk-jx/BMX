using BMX.Editor.Track;
using BMX.Gameplay.Track;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Editor.Inspectors
{
    /// <summary>
    /// D19: live rebuild (debounced) on Spline.Changed and inspector edits, auto-bank before each rebuild, Bake / Rebuild /
    /// Refresh Edge Props buttons, and Scene-view handles for the width points. Editor only; never runs in Play mode.
    /// </summary>
    [CustomEditor(typeof(TrackBuilder))]
    internal sealed class TrackBuilderEditor : UnityEditor.Editor
    {
        private const double DebounceSeconds = 0.3;
        private const float MinHalfWidth = 0.5f;

        private double _rebuildAt = -1d;
        private bool _applyingBank;

        private TrackBuilder Builder => (TrackBuilder)target;

        private void OnEnable()
        {
            Spline.Changed += OnSplineChanged;
            EditorApplication.update += OnEditorUpdate;
        }

        private void OnDisable()
        {
            Spline.Changed -= OnSplineChanged;
            EditorApplication.update -= OnEditorUpdate;
        }

        public override void OnInspectorGUI()
        {
            EditorGUI.BeginChangeCheck();
            DrawDefaultInspector();
            if (EditorGUI.EndChangeCheck()) ScheduleRebuild();

            if (Builder.Profile == null)
            {
                EditorGUILayout.HelpBox("Assign a TrackProfile to build the road.", MessageType.Info);
                return;
            }

            EditorGUILayout.HelpBox(
                TrackBuilderTools.IsBaked(Builder)
                    ? "Road chunks use baked mesh assets."
                    : "Road chunks are live (unsaved meshes). Bake before saving the level prefab.",
                TrackBuilderTools.IsBaked(Builder) ? MessageType.None : MessageType.Warning);

            using (new EditorGUI.DisabledScope(Application.isPlaying))
            {
                if (GUILayout.Button("Rebuild Now")) RebuildNow();
                if (GUILayout.Button("Bake Meshes")) TrackBuilderTools.Bake(Builder);
                if (GUILayout.Button("Refresh Edge Props")) TrackBuilderTools.RefreshEdgeProps(Builder);

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Ground (open the environment scene first)", EditorStyles.boldLabel);
                if (GUILayout.Button("Snap Knots to Ground")) TrackGroundTools.SnapKnots(Builder);
                if (GUILayout.Button("Conform to Ground")) TrackGroundTools.Conform(Builder);
            }
        }

        private void OnSceneGUI()
        {
            TrackBuilder builder = Builder;
            if (!builder.HasWidthData || !builder.TryGetComponent(out SplineContainer container) || container.Spline == null) return;

            var data = builder.HalfWidthData;
            Spline spline = container.Spline;
            for (int i = 0; i < data.Count; i++)
            {
                var point = data[i];
                float t = spline.ConvertIndexUnit(point.Index, PathIndexUnit.Distance, PathIndexUnit.Normalized);
                container.Evaluate(t, out float3 p, out float3 tangent, out float3 upVector);
                Vector3 centre = p;
                Vector3 forward = math.normalizesafe(tangent, math.forward());
                Vector3 up = math.normalizesafe(upVector, math.up());
                Vector3 right = Vector3.Cross(up, forward).normalized;

                Handles.color = Color.cyan;
                Handles.DrawLine(centre - right * point.Value, centre + right * point.Value);
                DrawWidthHandle(builder, i, centre, right, point.Index, point.Value);
                DrawWidthHandle(builder, i, centre, -right, point.Index, point.Value);
            }
        }

        private void DrawWidthHandle(TrackBuilder builder, int index, Vector3 centre, Vector3 direction, float distance, float value)
        {
            Vector3 position = centre + direction * value;
            float size = HandleUtility.GetHandleSize(position) * 0.08f;

            EditorGUI.BeginChangeCheck();
            Vector3 moved = Handles.Slider(position, direction, size, Handles.DotHandleCap, 0f);
            if (!EditorGUI.EndChangeCheck()) return;

            Undo.RecordObject(builder, "Track Width");
            float width = Mathf.Max(MinHalfWidth, Vector3.Dot(moved - centre, direction));
            builder.HalfWidthData[index] = new DataPoint<float>(distance, width);
            EditorUtility.SetDirty(builder);
            ScheduleRebuild();
        }

        private void OnSplineChanged(Spline spline, int knotIndex, SplineModification modification)
        {
            if (_applyingBank || target == null) return;
            if (!Builder.TryGetComponent(out SplineContainer container) || container.Spline != spline) return;

            ScheduleRebuild();
        }

        private void ScheduleRebuild()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            _rebuildAt = EditorApplication.timeSinceStartup + DebounceSeconds;
        }

        private void OnEditorUpdate()
        {
            if (_rebuildAt < 0d || EditorApplication.timeSinceStartup < _rebuildAt) return;

            _rebuildAt = -1d;
            if (target != null && !EditorApplication.isPlayingOrWillChangePlaymode) RebuildNow();
        }

        private void RebuildNow()
        {
            TrackBuilder builder = Builder;
            if (builder.AutoBank && builder.TryGetComponent(out SplineContainer container))
            {
                _applyingBank = true;
                try
                {
                    Undo.RecordObject(container, "Auto Bank");
                    TrackBuilderTools.ApplyAutoBank(builder);
                }
                finally
                {
                    _applyingBank = false;
                }
            }

            TrackBuilderTools.Rebuild(builder);
            SceneView.RepaintAll();
        }
    }
}
