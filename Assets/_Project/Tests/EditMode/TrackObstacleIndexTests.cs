using BMX.Gameplay.Track;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class TrackObstacleIndexTests
    {
        private static TrackObstacleIndex Create()
        {
            var index = new TrackObstacleIndex();
            index.Add(new TrackObstacle(170f, -2f, 0.5f, ImpactSeverity.Minor));
            index.Add(new TrackObstacle(60f, 2f, 0.5f, ImpactSeverity.Minor));
            index.Add(new TrackObstacle(215f, 2.5f, 1f, ImpactSeverity.Major));
            index.Add(new TrackObstacle(60f, -2f, 0.5f, ImpactSeverity.Major));
            return index;
        }

        [Test]
        public void Add_KeepsDistanceOrder_StableForEqualDistances()
        {
            TrackObstacleIndex index = Create();
            Assert.AreEqual(4, index.Count);
            Assert.AreEqual(60f, index[0].Distance);
            Assert.AreEqual(2f, index[0].Lateral);
            Assert.AreEqual(-2f, index[1].Lateral);
            Assert.AreEqual(170f, index[2].Distance);
            Assert.AreEqual(215f, index[3].Distance);
        }

        [Test]
        public void FirstAtOrAfter_BinarySearch()
        {
            TrackObstacleIndex index = Create();
            Assert.AreEqual(0, index.FirstAtOrAfter(0f));
            Assert.AreEqual(0, index.FirstAtOrAfter(60f));
            Assert.AreEqual(2, index.FirstAtOrAfter(60.1f));
            Assert.AreEqual(4, index.FirstAtOrAfter(300f));
        }

        [Test]
        public void TryFindBlocking_NearestInRangeThatTouchesTheLine()
        {
            TrackObstacleIndex index = Create();
            Assert.IsTrue(index.TryFindBlocking(50f, 80f, 1.5f, 0.9f, out TrackObstacle hit));
            Assert.AreEqual(2f, hit.Lateral);

            Assert.IsTrue(index.TryFindBlocking(50f, 80f, -1.5f, 0.9f, out hit));
            Assert.AreEqual(ImpactSeverity.Major, hit.Severity);
        }

        [Test]
        public void TryFindBlocking_ClearLineOrOutOfRange_FindsNothing()
        {
            TrackObstacleIndex index = Create();
            Assert.IsFalse(index.TryFindBlocking(50f, 80f, 0f, 0.9f, out _));
            Assert.IsFalse(index.TryFindBlocking(61f, 160f, 2f, 0.9f, out _));
            Assert.IsFalse(new TrackObstacleIndex().TryFindBlocking(0f, 1000f, 0f, 1f, out _));
        }
    }
}
