using System.Collections.Generic;
using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>
    /// D19 track checks (pure): inner-edge fold, slope, crest / dip radius and bank per sample (merged into spans), ramp landing
    /// corridors (corner, obstacle, track end) and finish / start presence. Editor tooling; never runs per frame.
    /// </summary>
    public static class TrackValidator
    {
        private const int ShapeKinds = 5;
        private const float MinRate = 1e-4f;

        public static void Validate(
            IReadOnlyList<TrackSample> samples, float length, TrackLayout layout, TrackValidationLimits limits, List<TrackIssue> issues)
        {
            issues.Clear();
            var start = new float[ShapeKinds];
            var end = new float[ShapeKinds];
            var worst = new float[ShapeKinds];
            var open = new bool[ShapeKinds];

            for (int i = 0; i < samples.Count; i++)
            {
                TrackSample sample = samples[i];
                float d = sample.Distance;
                float turnRadius = Radius(HeadingRate(samples, i));
                float pitchRate = PitchRate(samples, i);
                float verticalRadius = Radius(pitchRate);
                float slope = Mathf.Abs(sample.Pitch);
                float bank = Mathf.Abs(sample.Bank);

                Step(TrackIssueKind.InnerEdgeFold, turnRadius < sample.HalfWidth + limits.FoldMargin, d, turnRadius, true, start, end, worst, open, issues);
                Step(TrackIssueKind.Slope, slope > limits.MaxSlope, d, slope, false, start, end, worst, open, issues);
                Step(TrackIssueKind.Crest, pitchRate < 0f && verticalRadius < limits.MinCrestRadius, d, verticalRadius, true, start, end, worst, open, issues);
                Step(TrackIssueKind.Dip, pitchRate > 0f && verticalRadius < limits.MinDipRadius, d, verticalRadius, true, start, end, worst, open, issues);
                Step(TrackIssueKind.Bank, bank > limits.MaxBank, d, bank, false, start, end, worst, open, issues);
            }

            for (int k = 0; k < ShapeKinds; k++)
                if (open[k]) issues.Add(new TrackIssue((TrackIssueKind)k, start[k], end[k], worst[k]));

            CheckLandings(samples, length, layout, limits, issues);
            CheckFinishAndStart(length, layout, issues);
        }

        /// <summary>Signed heading change (deg/m) at a sample, central difference.</summary>
        public static float HeadingRate(IReadOnlyList<TrackSample> samples, int index)
        {
            Neighbours(samples, index, out TrackSample a, out TrackSample b);
            float span = b.Distance - a.Distance;
            return span > 0f ? Mathf.DeltaAngle(a.Heading, b.Heading) / span : 0f;
        }

        /// <summary>Pitch change (deg/m) at a sample; negative = crest (nose dropping), positive = dip.</summary>
        public static float PitchRate(IReadOnlyList<TrackSample> samples, int index)
        {
            Neighbours(samples, index, out TrackSample a, out TrackSample b);
            float span = b.Distance - a.Distance;
            return span > 0f ? (b.Pitch - a.Pitch) / span : 0f;
        }

        private static void Neighbours(IReadOnlyList<TrackSample> samples, int index, out TrackSample a, out TrackSample b)
        {
            a = samples[Mathf.Max(0, index - 1)];
            b = samples[Mathf.Min(samples.Count - 1, index + 1)];
        }

        private static float Radius(float rateDegreesPerMetre)
        {
            float rate = Mathf.Abs(rateDegreesPerMetre);
            return rate < MinRate ? float.PositiveInfinity : Mathf.Rad2Deg / rate;
        }

        private static void Step(
            TrackIssueKind kind, bool flagged, float distance, float value, bool lowerIsWorse,
            float[] start, float[] end, float[] worst, bool[] open, List<TrackIssue> issues)
        {
            int k = (int)kind;
            if (flagged)
            {
                if (!open[k])
                {
                    open[k] = true;
                    start[k] = distance;
                    worst[k] = value;
                }

                end[k] = distance;
                worst[k] = lowerIsWorse ? Mathf.Min(worst[k], value) : Mathf.Max(worst[k], value);
                return;
            }

            if (!open[k]) return;

            open[k] = false;
            issues.Add(new TrackIssue(kind, start[k], end[k], worst[k]));
        }

        private static void CheckLandings(
            IReadOnlyList<TrackSample> samples, float length, TrackLayout layout, TrackValidationLimits limits, List<TrackIssue> issues)
        {
            for (int r = 0; r < layout.RampCount; r++)
            {
                float foot = layout.RampFoot(r);
                float corridorEnd = foot + layout.RampJumpLength(r) + limits.LandingRunout;

                if (corridorEnd > length) issues.Add(new TrackIssue(TrackIssueKind.LandingEnd, foot, corridorEnd, corridorEnd - length));

                float maxTurn = 0f;
                for (int i = 0; i < samples.Count; i++)
                {
                    float d = samples[i].Distance;
                    if (d >= foot && d <= corridorEnd) maxTurn = Mathf.Max(maxTurn, Mathf.Abs(HeadingRate(samples, i)));
                }

                if (maxTurn > limits.MaxLandingTurnRate) issues.Add(new TrackIssue(TrackIssueKind.LandingCorner, foot, corridorEnd, maxTurn));

                for (int o = 0; o < layout.ObstacleCount; o++)
                {
                    float obstacle = layout.Obstacle(o);
                    if (obstacle > foot && obstacle <= corridorEnd)
                        issues.Add(new TrackIssue(TrackIssueKind.LandingObstacle, foot, corridorEnd, obstacle));
                }
            }
        }

        private static void CheckFinishAndStart(float length, TrackLayout layout, List<TrackIssue> issues)
        {
            float finish = layout.FinishDistance;
            if (float.IsNaN(finish)) issues.Add(new TrackIssue(TrackIssueKind.MissingFinish, 0f, 0f, 0f));
            else if (finish > length) issues.Add(new TrackIssue(TrackIssueKind.MissingFinish, finish, finish, finish));

            float start = layout.StartDistance;
            if (float.IsNaN(start)) issues.Add(new TrackIssue(TrackIssueKind.MissingStart, 0f, 0f, 0f));
            else if (!float.IsNaN(finish) && start >= finish) issues.Add(new TrackIssue(TrackIssueKind.MissingStart, start, start, start));
        }
    }
}
