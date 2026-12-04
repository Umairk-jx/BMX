using System.Collections.Generic;
using BMX.Gameplay.Track;
using UnityEditor;
using UnityEngine.Splines;

namespace BMX.Editor.Track
{
    /// <summary>D19: re-snaps every <see cref="TrackAnchor"/> on a spline shortly after that spline changes (and all anchors after
    /// undo / redo). Editor only; idle in Play mode.</summary>
    [InitializeOnLoad]
    internal static class TrackAnchorSnapper
    {
        private const double DebounceSeconds = 0.1;

        private static readonly HashSet<Spline> DirtySplines = new HashSet<Spline>();
        private static bool _snapAll;
        private static double _snapAt = -1d;

        static TrackAnchorSnapper()
        {
            Spline.Changed += OnSplineChanged;
            Undo.undoRedoPerformed += OnUndoRedo;
            EditorApplication.update += OnUpdate;
        }

        private static void OnSplineChanged(Spline spline, int knotIndex, SplineModification modification)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            DirtySplines.Add(spline);
            Schedule();
        }

        private static void OnUndoRedo()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            _snapAll = true;
            Schedule();
        }

        private static void Schedule() => _snapAt = EditorApplication.timeSinceStartup + DebounceSeconds;

        private static void OnUpdate()
        {
            if (_snapAt < 0d || EditorApplication.timeSinceStartup < _snapAt) return;

            _snapAt = -1d;
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
            {
                IReadOnlyList<TrackAnchor> anchors = TrackAnchor.EditorAll;
                for (int i = 0; i < anchors.Count; i++)
                    if (_snapAll || OnDirtySpline(anchors[i])) TrackAnchorTools.Snap(anchors[i], false);
            }

            DirtySplines.Clear();
            _snapAll = false;
        }

        private static bool OnDirtySpline(TrackAnchor anchor)
        {
            TrackPath track = anchor.Track;
            return track != null && track.TryGetComponent(out SplineContainer container) && DirtySplines.Contains(container.Spline);
        }
    }
}
