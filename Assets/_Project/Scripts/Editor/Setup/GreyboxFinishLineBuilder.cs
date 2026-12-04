using BMX.Editor.Track;
using BMX.Gameplay.Track;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Editor.Setup
{
    /// <summary>Places a FinishLine marker with a greybox arch 30 m before the end of the track.</summary>
    internal static class GreyboxFinishLineBuilder
    {
        private const float DistanceFromEnd = 30f;
        private const float ArchHalfWidth = 4.6f;
        private const float ArchHeight = 4f;

        /// <param name="anchored">D19 builds: add a TrackAnchor so the arch and distance follow spline edits.</param>
        public static FinishLine Create(TrackPath track, bool anchored = false)
        {
            track.TryGetComponent(out SplineContainer container);
            float length = container.CalculateLength();
            float distance = Mathf.Max(0f, length - DistanceFromEnd);

            GreyboxTrackBuilder.GetFrame(container, distance / length, out Vector3 position, out Vector3 right, out Vector3 up);
            var root = new GameObject("FinishLine");
            root.transform.SetParent(track.transform, false);
            root.transform.SetPositionAndRotation(position, Quaternion.LookRotation(Vector3.Cross(right, up), up));

            Material arch = EditorAssetUtility.LoadOrCreateMaterial("M_FinishArch", new Color(0.95f, 0.95f, 0.95f));
            Material stripe = EditorAssetUtility.LoadOrCreateMaterial("M_FinishStripe", new Color(0.1f, 0.1f, 0.1f));
            Transform parent = root.transform;
            var postScale = new Vector3(0.3f, ArchHeight, 0.3f);
            EditorAssetUtility.CreatePrimitive(PrimitiveType.Cube, "PostLeft", parent, new Vector3(-ArchHalfWidth, ArchHeight * 0.5f, 0f), postScale, arch);
            EditorAssetUtility.CreatePrimitive(PrimitiveType.Cube, "PostRight", parent, new Vector3(ArchHalfWidth, ArchHeight * 0.5f, 0f), postScale, arch);
            EditorAssetUtility.CreatePrimitive(PrimitiveType.Cube, "Banner", parent, new Vector3(0f, ArchHeight, 0f), new Vector3(ArchHalfWidth * 2f + 0.3f, 0.8f, 0.2f), arch);
            EditorAssetUtility.CreatePrimitive(PrimitiveType.Cube, "Stripe", parent, new Vector3(0f, 0.02f, 0f), new Vector3(8f, 0.02f, 0.6f), stripe);

            FinishLine finish = root.AddComponent<FinishLine>();
            var serialized = new SerializedObject(finish);
            serialized.FindProperty("_distance").floatValue = distance;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            if (anchored) TrackAnchorTools.Attach(root, track, distance, 0f, 0f, 0f);
            return finish;
        }
    }
}
