using System;
using System.Collections.Generic;
using BMX.Gameplay.Track;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class TrackValidatorTests
    {
        private const float Step = 1f;
        private const float Length = 200f;
        private const float HalfWidth = 4f;

        private readonly List<TrackIssue> _issues = new List<TrackIssue>();
        private readonly TrackValidationLimits _limits = new TrackValidationLimits();
        private TrackLayout _layout;

        [SetUp]
        public void SetUp()
        {
            _layout = new TrackLayout { FinishDistance = 180f, StartDistance = 8f };
            _issues.Clear();
        }

        [Test]
        public void StraightFlatTrack_WithStartAndFinish_HasNoIssues()
        {
            Validate(Samples(_ => (0f, 0f, 0f)));

            Assert.IsEmpty(_issues);
        }

        [Test]
        public void TightTurn_FlagsInnerEdgeFold_AsOneSpan()
        {
            // 20 deg/m between 50 m and 60 m: radius 2.9 m < 4 m half-width + margin.
            Validate(Samples(d => (d < 50f ? 0f : d > 60f ? 200f : (d - 50f) * 20f, 0f, 0f)));

            TrackIssue fold = Single(TrackIssueKind.InnerEdgeFold);
            Assert.That(fold.Start, Is.InRange(49f, 51f));
            Assert.That(fold.End, Is.InRange(59f, 61f));
            Assert.Less(fold.Value, HalfWidth);
        }

        [Test]
        public void WideTurn_IsNotAFold()
        {
            // 2 deg/m: radius 28.6 m.
            Validate(Samples(d => (d * 2f, 0f, 0f)));

            Assert.AreEqual(0, Count(TrackIssueKind.InnerEdgeFold));
        }

        [Test]
        public void SteepSection_FlagsSlope_WithWorstAngle()
        {
            Validate(Samples(d => (0f, d >= 100f && d <= 110f ? 25f : 0f, 0f)));

            TrackIssue slope = Single(TrackIssueKind.Slope);
            Assert.AreEqual(100f, slope.Start, 1e-3f);
            Assert.AreEqual(110f, slope.End, 1e-3f);
            Assert.AreEqual(25f, slope.Value, 1e-3f);
        }

        [Test]
        public void SharpCrestAndDip_AreFlagged_GentleOnesAreNot()
        {
            // Crest at 41 m: pitch falls 5 deg/m (radius 11.5 m < 20). Dip at 99-100 m: pitch rises 10 deg/m (radius 5.7 m < 10).
            Validate(Samples(d => (0f, d < 40f ? 0f : d < 42f ? -(d - 40f) * 5f : d < 100f ? -10f : 10f, 0f)));

            Assert.AreEqual(1, Count(TrackIssueKind.Crest));
            Assert.AreEqual(1, Count(TrackIssueKind.Dip));

            _issues.Clear();
            Validate(Samples(d => (0f, -Math.Min(d, 100f) * 0.05f, 0f)));
            Assert.AreEqual(0, Count(TrackIssueKind.Crest));
        }

        [Test]
        public void SteepBank_IsFlagged()
        {
            Validate(Samples(d => (0f, 0f, d >= 30f && d <= 35f ? -30f : 0f)));

            Assert.AreEqual(30f, Single(TrackIssueKind.Bank).Value, 1e-3f);
        }

        [Test]
        public void ObstacleInLandingCorridor_IsFlagged_OutsideIsNot()
        {
            _layout.AddRamp(100f, 29f); // corridor 100..137 with the 8 m run-out
            _layout.AddObstacle(130f);
            _layout.AddObstacle(150f);

            Validate(Samples(_ => (0f, 0f, 0f)));

            TrackIssue landing = Single(TrackIssueKind.LandingObstacle);
            Assert.AreEqual(100f, landing.Start, 1e-3f);
            Assert.AreEqual(130f, landing.Value, 1e-3f);
        }

        [Test]
        public void CornerInLandingCorridor_IsFlagged()
        {
            _layout.AddRamp(100f, 29f);

            Validate(Samples(d => (d < 120f ? 0f : (d - 120f) * 3f, 0f, 0f)));

            Assert.AreEqual(1, Count(TrackIssueKind.LandingCorner));
        }

        [Test]
        public void LandingCorridorPastTrackEnd_IsFlagged()
        {
            _layout.AddRamp(180f, 20f);

            Validate(Samples(_ => (0f, 0f, 0f)));

            Assert.AreEqual(8f + 20f + 180f - Length, Single(TrackIssueKind.LandingEnd).Value, 1e-3f);
        }

        [Test]
        public void MissingFinishAndStart_AreFlagged()
        {
            _layout.FinishDistance = float.NaN;
            _layout.StartDistance = float.NaN;

            Validate(Samples(_ => (0f, 0f, 0f)));

            Assert.AreEqual(1, Count(TrackIssueKind.MissingFinish));
            Assert.AreEqual(1, Count(TrackIssueKind.MissingStart));
        }

        [Test]
        public void FinishPastEnd_AndStartAfterFinish_AreFlagged()
        {
            _layout.FinishDistance = Length + 10f;
            _layout.StartDistance = Length + 20f;

            Validate(Samples(_ => (0f, 0f, 0f)));

            Assert.AreEqual(1, Count(TrackIssueKind.MissingFinish));
            Assert.AreEqual(1, Count(TrackIssueKind.MissingStart));
        }

        private void Validate(List<TrackSample> samples) => TrackValidator.Validate(samples, Length, _layout, _limits, _issues);

        private static List<TrackSample> Samples(Func<float, (float heading, float pitch, float bank)> frame)
        {
            var samples = new List<TrackSample>();
            for (float d = 0f; d <= Length; d += Step)
            {
                (float heading, float pitch, float bank) = frame(d);
                samples.Add(new TrackSample(d, heading, pitch, bank, HalfWidth));
            }
            return samples;
        }

        private int Count(TrackIssueKind kind)
        {
            int count = 0;
            for (int i = 0; i < _issues.Count; i++)
                if (_issues[i].Kind == kind) count++;
            return count;
        }

        private TrackIssue Single(TrackIssueKind kind)
        {
            Assert.AreEqual(1, Count(kind), $"Expected one {kind}; got: {string.Join(" | ", _issues.ConvertAll(i => i.Describe()))}");
            return _issues.Find(i => i.Kind == kind);
        }
    }
}
