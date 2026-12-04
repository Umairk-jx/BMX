using BMX.Gameplay.Track;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Editor.Setup
{
    /// <summary>Creates the Boundary with two fail zones clear of the ramp landings (110 m, 280 m), marked by red edge strips.</summary>
    internal static class GreyboxBoundaryBuilder
    {
        private const float HalfWidth = 4f;
        private const float MarkerSpacing = 2.5f;
        private static readonly Vector3 MarkerSize = new Vector3(0.3f, 0.06f, 2f);

        private static readonly FailZone[] Zones =
        {
            new FailZone(140f, 175f, BoundarySide.Right),
            new FailZone(225f, 255f, BoundarySide.Left)
        };

        public static Boundary Create(TrackPath track)
        {
            track.TryGetComponent(out SplineContainer container);
            float length = container.CalculateLength();
            Boundary boundary = new GameObject("Boundary").AddComponent<Boundary>();
            boundary.transform.SetParent(track.transform, false);
            Material material = EditorAssetUtility.LoadOrCreateMaterial("M_FailZone", new Color(0.9f, 0.1f, 0.1f));

            var serialized = new SerializedObject(boundary);
            serialized.FindProperty("_track").objectReferenceValue = track;
            SerializedProperty zones = serialized.FindProperty("_failZones");
            zones.arraySize = Zones.Length;
            for (int i = 0; i < Zones.Length; i++)
            {
                FailZone zone = Zones[i];
                SerializedProperty element = zones.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("_start").floatValue = zone.Start;
                element.FindPropertyRelative("_end").floatValue = zone.End;
                element.FindPropertyRelative("_side").enumValueIndex = (int)zone.Side;
                CreateMarkers(boundary.transform, container, length, zone, material);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return boundary;
        }

        private static void CreateMarkers(Transform parent, SplineContainer container, float length, FailZone zone, Material material)
        {
            for (float d = zone.Start; d <= zone.End; d += MarkerSpacing)
            {
                GreyboxTrackBuilder.GetFrame(container, d / length, out Vector3 position, out Vector3 right, out Vector3 up);
                Quaternion rotation = Quaternion.LookRotation(Vector3.Cross(right, up), up);
                if (zone.Side != BoundarySide.Right) CreateMarker(parent, position - right * HalfWidth + up * 0.03f, rotation, material);
                if (zone.Side != BoundarySide.Left) CreateMarker(parent, position + right * HalfWidth + up * 0.03f, rotation, material);
            }
        }

        private static void CreateMarker(Transform parent, Vector3 position, Quaternion rotation, Material material)
        {
            GameObject marker = EditorAssetUtility.CreatePrimitive(PrimitiveType.Cube, "FailEdge", parent, Vector3.zero, MarkerSize, material);
            marker.transform.SetPositionAndRotation(position, rotation);
        }
    }
}
