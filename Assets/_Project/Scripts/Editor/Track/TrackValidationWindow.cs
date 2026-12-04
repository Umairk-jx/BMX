using System.Collections.Generic;
using BMX.Gameplay.Levels;
using BMX.Gameplay.Race;
using BMX.Gameplay.Track;
using Unity.Mathematics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Editor.Track
{
    /// <summary>
    /// D19 track validation: colours the track in the Scene view (green = ok, magenta = inner-edge fold, orange = slope,
    /// yellow = crest / dip, purple = bank; ramp landing corridors cyan = clear, red = blocked) and lists the warnings.
    /// Re-validates after spline or hierarchy changes. Editor only.
    /// </summary>
    internal sealed class TrackValidationWindow : EditorWindow
    {
        private const double DebounceSeconds = 0.3;
        private const float DrawLift = 0.15f;
        private const float FrameSize = 25f;

        private static readonly Color Ok = new Color(0.2f, 0.9f, 0.3f);
        private static readonly Color Fold = new Color(1f, 0.2f, 1f);
        private static readonly Color Slope = new Color(1f, 0.55f, 0.1f);
        private static readonly Color Vertical = new Color(1f, 0.95f, 0.1f);
        private static readonly Color Bank = new Color(0.6f, 0.3f, 1f);
        private static readonly Color CorridorClear = new Color(0.1f, 0.9f, 1f);
        private static readonly Color CorridorBlocked = new Color(1f, 0.1f, 0.1f);
        private static readonly TrackValidationLimits DefaultLimits = new TrackValidationLimits();

        [SerializeField] private TrackPath _track;
        [SerializeField] private LevelDefinition _level;

        private readonly List<TrackSample> _samples = new List<TrackSample>();
        private readonly List<TrackIssue> _issues = new List<TrackIssue>();
        private readonly TrackLayout _layout = new TrackLayout();
        private readonly List<Vector3> _centre = new List<Vector3>();
        private readonly List<Vector3> _left = new List<Vector3>();
        private readonly List<Vector3> _right = new List<Vector3>();
        private readonly List<Color> _colours = new List<Color>();
        private float _length;
        private float _runout;
        private Vector2 _scroll;
        private double _validateAt = -1d;

        [MenuItem("BMX/Track/Validate Track")]
        private static void Open()
        {
            var window = GetWindow<TrackValidationWindow>("Track Validation");
            window.UseSelection();
            window.Validate();
        }

        /// <summary>Opens (without focusing) the window on <paramref name="track"/> and validates it now.</summary>
        public static void ShowFor(TrackPath track)
        {
            var window = GetWindow<TrackValidationWindow>("Track Validation", false);
            window._track = track;
            window._level = FindLevel(track);
            window.Validate();
        }

        private void OnEnable()
        {
            SceneView.duringSceneGui += OnSceneGUI;
            Spline.Changed += OnSplineChanged;
            EditorApplication.hierarchyChanged += Schedule;
            EditorApplication.update += OnUpdate;
            Selection.selectionChanged += OnSelectionChanged;
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGUI;
            Spline.Changed -= OnSplineChanged;
            EditorApplication.hierarchyChanged -= Schedule;
            EditorApplication.update -= OnUpdate;
            Selection.selectionChanged -= OnSelectionChanged;
            SceneView.RepaintAll();
        }

        private void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            _track = (TrackPath)EditorGUILayout.ObjectField("Track", _track, typeof(TrackPath), true);
            _level = (LevelDefinition)EditorGUILayout.ObjectField(new GUIContent("Level (start grid)"), _level, typeof(LevelDefinition), false);
            if (EditorGUI.EndChangeCheck()) Validate();

            if (GUILayout.Button("Validate")) Validate();

            if (_track == null)
            {
                EditorGUILayout.HelpBox("Select a TrackPath (or a level prefab) to validate.", MessageType.Info);
                return;
            }

            EditorGUILayout.LabelField($"Length {_length:0} m · {_layout.RampCount} ramps · {_layout.ObstacleCount} obstacles · {_issues.Count} warnings");
            if (_issues.Count == 0) EditorGUILayout.HelpBox("No warnings.", MessageType.Info);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            for (int i = 0; i < _issues.Count; i++)
            {
                TrackIssue issue = _issues[i];
                if (GUILayout.Button(issue.Describe(), EditorStyles.helpBox)) Frame(issue.Start);
            }
            EditorGUILayout.EndScrollView();
        }

        private void OnSplineChanged(Spline spline, int knotIndex, SplineModification modification) => Schedule();

        private void OnSelectionChanged()
        {
            if (UseSelection()) Validate();
        }

        private void Schedule()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode) _validateAt = EditorApplication.timeSinceStartup + DebounceSeconds;
        }

        private void OnUpdate()
        {
            if (_validateAt < 0d || EditorApplication.timeSinceStartup < _validateAt) return;

            _validateAt = -1d;
            Validate();
        }

        /// <summary>Picks the TrackPath of the selection (its parents, or a LevelRoot's track). True when the track changed.</summary>
        private bool UseSelection()
        {
            GameObject selected = Selection.activeGameObject;
            if (selected == null) return false;

            TrackPath track = selected.GetComponentInParent<TrackPath>(true);
            if (track == null && selected.TryGetComponent(out LevelRoot root)) track = root.Track;
            if (track == null || track == _track) return false;

            _track = track;
            _level = FindLevel(track);
            return true;
        }

        private void Validate()
        {
            _samples.Clear();
            _layout.Clear();
            _issues.Clear();
            _centre.Clear();
            _left.Clear();
            _right.Clear();
            _colours.Clear();

            if (_track != null && _track.TryGetComponent(out SplineContainer container) && container.Spline != null && container.Spline.Count >= 2)
            {
                _track.EditorRefresh();
                _length = _track.Length;
                TrackValidationLimits limits = LimitsOf(_track);
                _runout = limits.LandingRunout;
                Sample(limits.SampleStep);
                CollectLayout(container);
                TrackValidator.Validate(_samples, _length, _layout, limits, _issues);
                Colour();
            }

            SceneView.RepaintAll();
            Repaint();
        }

        private void Sample(float step)
        {
            int count = Mathf.Max(2, Mathf.CeilToInt(_length / step) + 1);
            for (int i = 0; i < count; i++)
            {
                float d = Mathf.Min(i * step, _length);
                float halfWidth = _track.HalfWidthAt(d);
                Pose pose = _track.Evaluate(d, 0f);
                Vector3 up = pose.rotation * Vector3.up;
                Vector3 right = pose.rotation * Vector3.right;
                Vector3 centre = pose.position + up * DrawLift;

                _samples.Add(TrackSample.FromPose(d, pose, halfWidth));
                _centre.Add(centre);
                _left.Add(centre - right * halfWidth);
                _right.Add(centre + right * halfWidth);
                _colours.Add(Ok);
            }
        }

        private void CollectLayout(SplineContainer container)
        {
            LevelRoot root = _track.GetComponentInParent<LevelRoot>(true);
            Transform scope = root != null ? root.transform : _track.transform.root;

            foreach (Ramp ramp in scope.GetComponentsInChildren<Ramp>(true))
                _layout.AddRamp(DistanceOf(ramp, container), ramp.Plan(float.MaxValue).TotalLength);
            foreach (Obstacle obstacle in scope.GetComponentsInChildren<Obstacle>(true))
                _layout.AddObstacle(DistanceOf(obstacle, container));

            FinishLine finish = scope.GetComponentInChildren<FinishLine>(true);
            if (finish != null) _layout.FinishDistance = finish.Distance;
            if (_level != null) _layout.StartDistance = _level.SlotAt(0).Distance;
        }

        /// <summary>Anchor distance when anchored, else the nearest spline point (legacy, un-anchored content).</summary>
        private float DistanceOf(Component component, SplineContainer container)
        {
            if (component.TryGetComponent(out TrackAnchor anchor)) return anchor.Distance;

            float3 local = container.transform.InverseTransformPoint(component.transform.position);
            SplineUtility.GetNearestPoint(container.Spline, local, out float3 _, out float t);
            return t * _length;
        }

        private void Colour()
        {
            for (int i = 0; i < _issues.Count; i++)
            {
                TrackIssue issue = _issues[i];
                Color colour;
                switch (issue.Kind)
                {
                    case TrackIssueKind.InnerEdgeFold: colour = Fold; break;
                    case TrackIssueKind.Slope: colour = Slope; break;
                    case TrackIssueKind.Crest:
                    case TrackIssueKind.Dip: colour = Vertical; break;
                    case TrackIssueKind.Bank: colour = Bank; break;
                    default: continue;
                }

                for (int s = 0; s < _samples.Count; s++)
                    if (_samples[s].Distance >= issue.Start && _samples[s].Distance <= issue.End) _colours[s] = colour;
            }
        }

        private void OnSceneGUI(SceneView view)
        {
            if (_track == null || _centre.Count < 2 || Event.current.type != EventType.Repaint) return;

            for (int i = 1; i < _centre.Count; i++)
            {
                Handles.color = _colours[i];
                Handles.DrawAAPolyLine(5f, _centre[i - 1], _centre[i]);
                Handles.DrawAAPolyLine(2f, _left[i - 1], _left[i]);
                Handles.DrawAAPolyLine(2f, _right[i - 1], _right[i]);
            }

            for (int r = 0; r < _layout.RampCount; r++)
            {
                float foot = _layout.RampFoot(r);
                float end = foot + _layout.RampJumpLength(r) + _runout;
                Handles.color = IsBlocked(foot) ? CorridorBlocked : CorridorClear;
                for (int i = 1; i < _samples.Count; i++)
                {
                    float d = _samples[i].Distance;
                    if (d < foot || _samples[i - 1].Distance > end) continue;

                    Handles.DrawAAPolyLine(6f, _left[i - 1], _left[i]);
                    Handles.DrawAAPolyLine(6f, _right[i - 1], _right[i]);
                }
            }
        }

        private bool IsBlocked(float foot)
        {
            for (int i = 0; i < _issues.Count; i++)
            {
                TrackIssueKind kind = _issues[i].Kind;
                bool landing = kind == TrackIssueKind.LandingCorner || kind == TrackIssueKind.LandingObstacle || kind == TrackIssueKind.LandingEnd;
                if (landing && Mathf.Approximately(_issues[i].Start, foot)) return true;
            }
            return false;
        }

        private void Frame(float distance)
        {
            SceneView view = SceneView.lastActiveSceneView;
            if (view == null || _track == null) return;

            _track.EditorRefresh();
            view.Frame(new Bounds(_track.Evaluate(distance, 0f).position, Vector3.one * FrameSize), false);
        }

        private static TrackValidationLimits LimitsOf(TrackPath track) =>
            track.TryGetComponent(out TrackBuilder builder) && builder.Profile != null ? builder.Profile.Validation : DefaultLimits;

        /// <summary>The LevelDefinition whose level prefab contains this track (Prefab Mode or a prefab instance); null otherwise.</summary>
        private static LevelDefinition FindLevel(TrackPath track)
        {
            PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
            string prefabPath = stage != null && stage.scene == track.gameObject.scene
                ? stage.assetPath
                : PrefabUtility.IsPartOfPrefabInstance(track.gameObject)
                    ? PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(track.gameObject)
                    : null;
            if (string.IsNullOrEmpty(prefabPath)) return null;

            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(LevelDefinition)))
            {
                var level = AssetDatabase.LoadAssetAtPath<LevelDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                if (level != null && level.LevelPrefab != null && AssetDatabase.GetAssetPath(level.LevelPrefab) == prefabPath) return level;
            }
            return null;
        }
    }
}
