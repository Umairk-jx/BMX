using BMX.Gameplay.Track;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class TrackMarkerIndexTests
    {
        private static TrackMarkerIndex Create()
        {
            var index = new TrackMarkerIndex();
            index.Add(new TrackMarker(280f, 0f, 2f));
            index.Add(new TrackMarker(110f, 0f, 1.5f));
            index.Add(new TrackMarker(150f, 3f, 1.25f));
            return index;
        }

        [Test]
        public void Add_KeepsDistanceOrder()
        {
            TrackMarkerIndex index = Create();
            Assert.AreEqual(110f, index[0].Distance);
            Assert.AreEqual(150f, index[1].Distance);
            Assert.AreEqual(280f, index[2].Distance);
            Assert.AreEqual(1, index.FirstAtOrAfter(111f));
        }

        [Test]
        public void TryFindInReach_LaneReachesMarker_ReturnsIndexAndMarker()
        {
            TrackMarkerIndex index = Create();
            Assert.IsTrue(index.TryFindInReach(100f, 130f, 2.5f, 1.5f, out int found, out TrackMarker marker));
            Assert.AreEqual(0, found);
            Assert.AreEqual(110f, marker.Distance);
        }

        [Test]
        public void TryFindInReach_SkipsMarkersOutOfReach()
        {
            TrackMarkerIndex index = Create();
            Assert.IsTrue(index.TryFindInReach(100f, 200f, 4f, 1f, out int found, out TrackMarker marker));
            Assert.AreEqual(1, found);
            Assert.AreEqual(3f, marker.Lateral);

            Assert.IsFalse(index.TryFindInReach(100f, 200f, -4f, 1f, out found, out _));
            Assert.AreEqual(-1, found);
        }

        [Test]
        public void TryFindInReach_BehindOrBeyondRange_FindsNothing()
        {
            TrackMarkerIndex index = Create();
            Assert.IsFalse(index.TryFindInReach(111f, 140f, 0f, 1f, out _, out _));
            Assert.IsFalse(index.TryFindInReach(0f, 100f, 0f, 1f, out _, out _));
        }
    }
}
