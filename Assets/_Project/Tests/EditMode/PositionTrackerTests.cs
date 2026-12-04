using BMX.Gameplay.Race;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class PositionTrackerTests
    {
        private sealed class FakeRacer : IRacer
        {
            public FakeRacer(float distance) { Distance = distance; }
            public float Distance { get; set; }
        }

        [Test]
        public void Register_SortsByDistanceDescending()
        {
            var tracker = new PositionTracker(1);
            var slow = new FakeRacer(10f);
            var fast = new FakeRacer(50f);
            tracker.Register(slow);
            tracker.Register(fast);
            Assert.AreEqual(1, tracker.PositionOf(fast));
            Assert.AreEqual(2, tracker.PositionOf(slow));
        }

        [Test]
        public void Tick_SortsOnlyEveryInterval()
        {
            var tracker = new PositionTracker(3);
            var a = new FakeRacer(20f);
            var b = new FakeRacer(10f);
            tracker.Register(a);
            tracker.Register(b);

            b.Distance = 30f;
            tracker.Tick();
            tracker.Tick();
            Assert.AreEqual(1, tracker.PositionOf(a));
            tracker.Tick();
            Assert.AreEqual(1, tracker.PositionOf(b));
        }

        [Test]
        public void Sort_RaisesPositionChangedForMovedRacers()
        {
            var tracker = new PositionTracker(1);
            var a = new FakeRacer(20f);
            var b = new FakeRacer(10f);
            tracker.Register(a);
            tracker.Register(b);
            int changes = 0;
            int bPosition = 0;
            tracker.PositionChanged += (racer, position) =>
            {
                changes++;
                if (racer == b) bPosition = position;
            };

            b.Distance = 30f;
            tracker.Tick();
            Assert.AreEqual(2, changes);
            Assert.AreEqual(1, bPosition);

            tracker.Tick();
            Assert.AreEqual(2, changes);
        }

        [Test]
        public void MarkFinished_LocksAheadOfRacersStillRacing()
        {
            var tracker = new PositionTracker(1);
            var finisher = new FakeRacer(100f);
            var chaser = new FakeRacer(90f);
            tracker.Register(finisher);
            tracker.Register(chaser);
            tracker.MarkFinished(finisher);

            chaser.Distance = 120f;
            tracker.Tick();
            Assert.AreEqual(1, tracker.PositionOf(finisher));
            Assert.IsTrue(tracker.HasFinished(finisher));
        }

        [Test]
        public void MarkFinished_KeepsFinishOrder()
        {
            var tracker = new PositionTracker(1);
            var first = new FakeRacer(100f);
            var second = new FakeRacer(100f);
            tracker.Register(first);
            tracker.Register(second);
            tracker.MarkFinished(second);
            tracker.MarkFinished(first);

            first.Distance = 130f;
            tracker.Tick();
            Assert.AreEqual(1, tracker.PositionOf(second));
            Assert.AreEqual(2, tracker.PositionOf(first));
        }

        [Test]
        public void Reset_ClearsFinishOrder()
        {
            var tracker = new PositionTracker(1);
            var a = new FakeRacer(100f);
            var b = new FakeRacer(50f);
            tracker.Register(a);
            tracker.Register(b);
            tracker.MarkFinished(b);
            tracker.Reset();
            Assert.AreEqual(1, tracker.PositionOf(a));
            Assert.IsFalse(tracker.HasFinished(b));
        }

        [Test]
        public void PositionOf_Unregistered_ReturnsZero()
        {
            var tracker = new PositionTracker(1);
            Assert.AreEqual(0, tracker.PositionOf(new FakeRacer(0f)));
        }
    }
}
