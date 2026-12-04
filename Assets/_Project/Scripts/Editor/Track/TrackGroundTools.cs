using System.Collections.Generic;
using System.Text;
using BMX.Gameplay.Track;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Editor.Track
{
    /// <summary>
    /// D20 Editor operations (Undo-able) that fit a <see cref="TrackBuilder"/>'s spline to the ground on its ground mask:
    /// Snap Knots to Ground (heights + optional tilt) and Conform to Ground (sample, fill, smooth, clamp slope, add / adjust knots).
    /// Rays hit the open scenes (e.g. an additive environment scene) and the builder's own scene / prefab stage, never the
    /// builder's own hierarchy. Both report missed samples, then rebuild and run validation.
    /// </summary>
    internal static class TrackGroundTools
    {
        private const float RayHeight = 500f;
        private const int MaxHits = 16;
        private const int MaxReported = 10;

        private static readonly RaycastHit[] Hits = new RaycastHit[MaxHits];

        /// <summary>Moves every knot onto the ground (+ offset), keeping XZ; tilts it to the hit normal when enabled. Missed knots stay.</summary>
        public static void SnapKnots(TrackBuilder builder)
        {
            if (!TryGetSpline(builder, out SplineContainer container, out Spline spline)) return;

            Physics.SyncTransforms();
            Undo.RecordObject(container, "Snap Knots To Ground");
            Transform space = container.transform;
            float length = spline.GetLength();
            var skipped = new List<float>();

            for (int i = 0; i < spline.Count; i++)
            {
                BezierKnot knot = spline[i];
                Vector3 world = space.TransformPoint(knot.Position);
                if (!TryGround(builder, world, out Vector3 point, out Vector3 normal))
                {
                    skipped.Add(spline.CurveToSplineT(i) * length);
                    continue;
                }

                world.y = point.y + builder.GroundHeightOffset;
                knot.Position = space.InverseTransformPoint(world);
                if (builder.AlignToGroundNormal) Tilt(ref knot, space, normal);
                spline.SetKnot(i, knot);
            }

            Finish(builder, "Snap Knots to Ground", "knots (left unchanged)", spline.Count, skipped);
        }

        /// <summary>Samples the ground every ConformStep m, fills misses, smooths, clamps slope, adds knots where none is near and sets
        /// every knot's height from that profile. Existing knots keep XZ and tangent mode; added knots are AutoSmooth.</summary>
        public static void Conform(TrackBuilder builder)
        {
            if (!TryGetSpline(builder, out SplineContainer container, out Spline spline)) return;

            Physics.SyncTransforms();
            float length = spline.GetLength();
            float step = builder.ConformStep;
            int count = Mathf.Max(2, Mathf.CeilToInt(length / step) + 1);
            var distances = new float[count];
            var heights = new float[count];
            var valid = new bool[count];
            var skipped = new List<float>();

            for (int i = 0; i < count; i++)
            {
                float d = Mathf.Min(i * step, length);
                distances[i] = d;
                Vector3 world = container.EvaluatePosition(d / length);
                valid[i] = TryGround(builder, world, out Vector3 point, out _);
                if (valid[i]) heights[i] = point.y + builder.GroundHeightOffset;
                else skipped.Add(d);
            }

            if (TrackHeightProfile.FillGaps(distances, heights, valid) == 0)
            {
                Debug.LogWarning($"Conform to Ground: no ground hit on mask {MaskNames(builder.GroundMask)}; spline unchanged. " +
                                 "Is the environment scene open and does its ground have colliders?", builder);
                return;
            }

            TrackHeightProfile.Smooth(heights, builder.SmoothPasses);
            TrackHeightProfile.ClampSlope(distances, heights, builder.GroundMaxSlope, new float[count]);

            Undo.RecordObject(container, "Conform Track To Ground");
            int added = InsertKnots(spline, length, distances, step * 0.5f);
            Transform space = container.transform;
            for (int k = 0; k < spline.Count; k++)
            {
                BezierKnot knot = spline[k];
                Vector3 world = space.TransformPoint(knot.Position);
                world.y = TrackHeightProfile.Sample(distances, heights, spline.CurveToSplineT(k) * length);
                knot.Position = space.InverseTransformPoint(world);
                spline.SetKnot(k, knot);
            }

            Finish(builder, $"Conform to Ground ({added} knots added)", "samples (filled from neighbours)", count, skipped);
        }

        /// <summary>Adds an AutoSmooth knot at each inner sample with no knot within <paramref name="minGap"/> m. Highest distance first,
        /// so lower insert positions stay valid.</summary>
        private static int InsertKnots(Spline spline, float length, float[] distances, float minGap)
        {
            var existing = new List<float>(spline.Count);
            for (int k = 0; k < spline.Count; k++) existing.Add(spline.CurveToSplineT(k) * length);

            int added = 0;
            for (int i = distances.Length - 2; i >= 1; i--)
            {
                float d = distances[i];
                if (IsNear(existing, d, minGap)) continue;

                float t = d / length;
                int curve = spline.SplineToCurveT(t, out float _);
                spline.Insert(curve + 1, new BezierKnot(spline.EvaluatePosition(t)), TangentMode.AutoSmooth);
                added++;
            }
            return added;
        }

        private static bool IsNear(List<float> distances, float distance, float gap)
        {
            for (int i = 0; i < distances.Count; i++)
                if (Mathf.Abs(distances[i] - distance) < gap) return true;
            return false;
        }

        /// <summary>Rolls / pitches the knot so its up is the ground normal, keeping its heading and world tangents.</summary>
        private static void Tilt(ref BezierKnot knot, Transform space, Vector3 normal)
        {
            Quaternion oldLocal = knot.Rotation;
            Vector3 forward = space.rotation * oldLocal * Vector3.forward;
            Vector3 flat = Vector3.ProjectOnPlane(forward, normal);
            if (flat.sqrMagnitude < 1e-6f) return;

            Quaternion newLocal = Quaternion.Inverse(space.rotation) * Quaternion.LookRotation(flat.normalized, normal);
            Quaternion toLocal = Quaternion.Inverse(newLocal);
            knot.TangentIn = toLocal * (oldLocal * (Vector3)knot.TangentIn);
            knot.TangentOut = toLocal * (oldLocal * (Vector3)knot.TangentOut);
            knot.Rotation = newLocal;
        }

        /// <summary>Nearest hit below <paramref name="world"/> (rays start RayHeight above it) on the ground mask, outside the builder.</summary>
        private static bool TryGround(TrackBuilder builder, Vector3 world, out Vector3 point, out Vector3 normal)
        {
            point = default;
            normal = Vector3.up;
            float best = float.MaxValue;
            Vector3 origin = world + Vector3.up * RayHeight;

            PhysicsScene main = Physics.defaultPhysicsScene;
            Cast(main, builder, origin, ref best, ref point, ref normal);
            PhysicsScene own = builder.gameObject.scene.GetPhysicsScene();
            if (own != main) Cast(own, builder, origin, ref best, ref point, ref normal);
            return best < float.MaxValue;
        }

        private static void Cast(PhysicsScene scene, TrackBuilder builder, Vector3 origin, ref float best, ref Vector3 point, ref Vector3 normal)
        {
            int count = scene.Raycast(origin, Vector3.down, Hits, RayHeight * 2f, builder.GroundMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = Hits[i];
                if (hit.distance >= best || hit.collider.transform.IsChildOf(builder.transform)) continue;

                best = hit.distance;
                point = hit.point;
                normal = hit.normal;
            }
        }

        private static bool TryGetSpline(TrackBuilder builder, out SplineContainer container, out Spline spline)
        {
            spline = null;
            if (builder == null || Application.isPlaying || !builder.TryGetComponent(out container) || container.Spline == null)
            {
                container = null;
                return false;
            }

            spline = container.Spline;
            return spline.Count >= 2 && spline.GetLength() > 0f;
        }

        private static void Finish(TrackBuilder builder, string operation, string what, int total, List<float> skipped)
        {
            if (skipped.Count == 0)
            {
                Debug.Log($"{operation}: all {total} samples hit the ground.", builder);
            }
            else
            {
                var text = new StringBuilder();
                for (int i = 0; i < skipped.Count && i < MaxReported; i++) text.Append(i == 0 ? "" : ", ").Append(skipped[i].ToString("0"));
                if (skipped.Count > MaxReported) text.Append(", …");
                Debug.LogWarning($"{operation}: {skipped.Count}/{total} {what} had no ground hit on mask {MaskNames(builder.GroundMask)} " +
                                 $"at {text} m.", builder);
            }

            TrackBuilderTools.Rebuild(builder);
            if (builder.TryGetComponent(out TrackPath track)) TrackValidationWindow.ShowFor(track);
        }

        private static string MaskNames(LayerMask mask)
        {
            if (mask.value == ~0) return "Everything";

            var names = new StringBuilder();
            for (int layer = 0; layer < 32; layer++)
            {
                if ((mask.value & (1 << layer)) == 0) continue;
                string name = LayerMask.LayerToName(layer);
                names.Append(names.Length == 0 ? "" : "|").Append(string.IsNullOrEmpty(name) ? layer.ToString() : name);
            }
            return names.Length == 0 ? "Nothing" : names.ToString();
        }
    }
}
