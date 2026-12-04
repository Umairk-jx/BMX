using BMX.Gameplay.Track;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class BoundaryRuleTests
    {
        private const float HalfWidth = 4f;
        private const float Tolerance = 0.05f;

        private static readonly FailZone[] Zones =
        {
            new FailZone(100f, 150f, BoundarySide.Right),
            new FailZone(200f, 250f, BoundarySide.Left),
            new FailZone(300f, 320f, BoundarySide.Both)
        };

        private static bool OffCourse(float distance, float lateral) =>
            BoundaryRule.IsOffCourse(distance, lateral, HalfWidth, Tolerance, Zones);

        [Test]
        public void OutsideZones_EdgeIsSafe()
        {
            Assert.IsFalse(OffCourse(50f, HalfWidth));
            Assert.IsFalse(OffCourse(50f, -HalfWidth));
        }

        [Test]
        public void InsideZone_AwayFromEdge_IsSafe() => Assert.IsFalse(OffCourse(120f, 3f));

        [Test]
        public void RightZone_RightEdgeOffCourse_LeftEdgeSafe()
        {
            Assert.IsTrue(OffCourse(120f, HalfWidth));
            Assert.IsFalse(OffCourse(120f, -HalfWidth));
        }

        [Test]
        public void LeftZone_LeftEdgeOffCourse_RightEdgeSafe()
        {
            Assert.IsTrue(OffCourse(220f, -HalfWidth));
            Assert.IsFalse(OffCourse(220f, HalfWidth));
        }

        [Test]
        public void BothZone_EitherEdgeOffCourse()
        {
            Assert.IsTrue(OffCourse(310f, HalfWidth));
            Assert.IsTrue(OffCourse(310f, -HalfWidth));
        }

        [Test]
        public void Tolerance_CountsAsEdge()
        {
            Assert.IsTrue(OffCourse(120f, HalfWidth - Tolerance));
            Assert.IsFalse(OffCourse(120f, HalfWidth - Tolerance - 0.01f));
        }

        [Test]
        public void ZoneBoundsAreInclusive()
        {
            Assert.IsTrue(OffCourse(100f, HalfWidth));
            Assert.IsTrue(OffCourse(150f, HalfWidth));
            Assert.IsFalse(OffCourse(150.1f, HalfWidth));
        }

        [Test]
        public void NullOrEmptyZones_NeverOffCourse()
        {
            Assert.IsFalse(BoundaryRule.IsOffCourse(120f, HalfWidth, HalfWidth, Tolerance, null));
            Assert.IsFalse(BoundaryRule.IsOffCourse(120f, HalfWidth, HalfWidth, Tolerance, new FailZone[0]));
        }
    }
}
