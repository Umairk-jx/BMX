using BMX.Editor.Track;
using BMX.Gameplay.Track;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Editor.Setup
{
    /// <summary>Places greybox obstacles and boost pads clear of the ramp landing corridors (ramps at 110 m and 280 m).</summary>
    internal static class GreyboxHazardBuilder
    {
        private static readonly Vector3 CrateSize = new Vector3(1f, 0.8f, 1f);
        private static readonly Vector3 BarrierSize = new Vector3(3f, 1.2f, 0.6f);
        private static readonly Vector3 PadSize = new Vector3(2.5f, 0.05f, 4f);

        /// <param name="anchored">D19 builds: add a TrackAnchor to every hazard and pad so they follow spline edits.</param>
        public static void Create(TrackPath track, bool anchored = false)
        {
            track.TryGetComponent(out SplineContainer container);
            float length = container.CalculateLength();
            Transform root = new GameObject("Hazards").transform;
            root.SetParent(track.transform, false);
            TrackPath anchorTrack = anchored ? track : null;

            Material crate = EditorAssetUtility.LoadOrCreateMaterial("M_ObstacleMinor", new Color(0.55f, 0.35f, 0.15f));
            Material barrier = EditorAssetUtility.LoadOrCreateMaterial("M_ObstacleMajor", new Color(0.7f, 0.05f, 0.1f));
            Material pad = EditorAssetUtility.LoadOrCreateMaterial("M_BoostPad", new Color(0.1f, 0.9f, 0.95f));

            CreateObstacle(root, container, length, anchorTrack, "Crate_01", 60f, 2f, ImpactSeverity.Minor, CrateSize, crate);
            CreateBoostPad(root, container, length, anchorTrack, "BoostPad_01", 88f, pad);
            CreateObstacle(root, container, length, anchorTrack, "Crate_02", 170f, -2f, ImpactSeverity.Minor, CrateSize, crate);
            CreateObstacle(root, container, length, anchorTrack, "Barrier_01", 215f, 2.5f, ImpactSeverity.Major, BarrierSize, barrier);
            CreateBoostPad(root, container, length, anchorTrack, "BoostPad_02", 258f, pad);
            CreateObstacle(root, container, length, anchorTrack, "Crate_03", 350f, 1.5f, ImpactSeverity.Minor, CrateSize, crate);
        }

        private static void CreateObstacle(
            Transform root, SplineContainer container, float length, TrackPath anchorTrack, string name, float distance, float lateral,
            ImpactSeverity severity, Vector3 size, Material material)
        {
            GameObject go = CreateBlock(root, container, length, anchorTrack, name, distance, lateral, size, material);
            Obstacle obstacle = go.AddComponent<Obstacle>();
            var serialized = new SerializedObject(obstacle);
            serialized.FindProperty("_severity").enumValueIndex = (int)severity;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateBoostPad(
            Transform root, SplineContainer container, float length, TrackPath anchorTrack, string name, float distance, Material material)
        {
            GameObject go = CreateBlock(root, container, length, anchorTrack, name, distance, 0f, PadSize, material);
            go.GetComponent<BoxCollider>().size = new Vector3(1f, 40f, 1f);
            go.AddComponent<BoostPad>();
        }

        /// <param name="anchorTrack">Non-null: add a TrackAnchor on this track (lifted by half the block height).</param>
        private static GameObject CreateBlock(
            Transform root, SplineContainer container, float length, TrackPath anchorTrack, string name, float distance, float lateral,
            Vector3 size, Material material)
        {
            GreyboxTrackBuilder.GetFrame(container, distance / length, out Vector3 position, out Vector3 right, out Vector3 up);
            Vector3 forward = Vector3.Cross(right, up);

            GameObject go = EditorAssetUtility.CreatePrimitive(PrimitiveType.Cube, name, root, Vector3.zero, size, material);
            go.transform.SetPositionAndRotation(position + right * lateral + up * (size.y * 0.5f), Quaternion.LookRotation(forward, up));
            go.AddComponent<BoxCollider>().isTrigger = true;
            if (anchorTrack != null) TrackAnchorTools.Attach(go, anchorTrack, distance, lateral, size.y * 0.5f, 0f);
            return go;
        }
    }
}
