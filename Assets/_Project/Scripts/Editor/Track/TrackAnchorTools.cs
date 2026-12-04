using BMX.Gameplay.Track;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Editor.Track
{
    /// <summary>D19 Editor helpers for <see cref="TrackAnchor"/>: attach (setup builders) and snap (position, slope, bank) to the track.
    /// A FinishLine on the anchor gets its distance synced.</summary>
    internal static class TrackAnchorTools
    {
        private const float PositionTolerance = 1e-4f;
        private const float AngleTolerance = 0.01f;

        public static TrackAnchor Attach(GameObject go, TrackPath track, float distance, float lateral, float height, float yaw)
        {
            TrackAnchor anchor = go.AddComponent<TrackAnchor>();
            var serialized = new SerializedObject(anchor);
            serialized.FindProperty("_track").objectReferenceValue = track;
            serialized.FindProperty("_distance").floatValue = distance;
            serialized.FindProperty("_lateral").floatValue = lateral;
            serialized.FindProperty("_heightOffset").floatValue = height;
            serialized.FindProperty("_yawOffset").floatValue = yaw;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Snap(anchor, false);
            return anchor;
        }

        /// <summary>Moves the anchor's object onto its track. Without undo (spline-change re-snap) the object is only marked dirty.</summary>
        public static void Snap(TrackAnchor anchor, bool recordUndo)
        {
            if (anchor == null || Application.isPlaying) return;

            TrackPath track = anchor.Track;
            if (track == null || !track.TryGetComponent(out SplineContainer container) || container.Spline == null || container.Spline.Count < 2) return;

            track.EditorRefresh();
            Pose pose = anchor.Resolve(track);
            Transform transform = anchor.transform;
            bool moved = (transform.position - pose.position).sqrMagnitude > PositionTolerance * PositionTolerance ||
                         Quaternion.Angle(transform.rotation, pose.rotation) > AngleTolerance;
            if (moved)
            {
                if (recordUndo) Undo.RecordObject(transform, "Snap To Track");
                transform.SetPositionAndRotation(pose.position, pose.rotation);
                if (!recordUndo) MarkDirty(transform);
            }

            SyncFinishLine(anchor, recordUndo);
        }

        private static void SyncFinishLine(TrackAnchor anchor, bool recordUndo)
        {
            if (!anchor.TryGetComponent(out FinishLine finish) || Mathf.Approximately(finish.Distance, anchor.Distance)) return;

            var serialized = new SerializedObject(finish);
            serialized.FindProperty("_distance").floatValue = anchor.Distance;
            if (recordUndo) serialized.ApplyModifiedProperties();
            else
            {
                serialized.ApplyModifiedPropertiesWithoutUndo();
                MarkDirty(finish);
            }
        }

        private static void MarkDirty(Object target)
        {
            EditorUtility.SetDirty(target);
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            Component component = target as Component;
            if (component != null && component.gameObject.scene.IsValid()) EditorSceneManager.MarkSceneDirty(component.gameObject.scene);
        }
    }
}
