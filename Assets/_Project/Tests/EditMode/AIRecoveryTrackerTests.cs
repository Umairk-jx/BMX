using BMX.Gameplay.AI;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class AIRecoveryTrackerTests
    {
        private const float StuckSpeed = 1.5f;
        private const float StuckLimit = 3f;

        private static void Ride(AIRecoveryTracker tracker, float distance, float speed, float dt = 0.5f, bool grounded = true, bool offCourse = false) =>
            tracker.Observe(grounded, offCourse, distance, speed, dt, StuckSpeed, StuckLimit);

        [Test]
        public void Riding_RemembersFurthestSafeDistance()
        {
            var tracker = new AIRecoveryTracker();
            tracker.Reset(10f);
            Ride(tracker, 40f, 15f);
            Ride(tracker, 35f, 15f);
            Assert.AreEqual(40f, tracker.SafeDistance);
            Assert.IsFalse(tracker.NeedsRecovery);
        }

        [Test]
        public void SlowForStuckTime_NeedsRecovery_SafePointKept()
        {
            var tracker = new AIRecoveryTracker();
            tracker.Reset(0f);
            Ride(tracker, 50f, 15f);
            for (int i = 0; i < 5; i++) Ride(tracker, 52f, 0.2f);
            Assert.IsFalse(tracker.NeedsRecovery);
            Ride(tracker, 52f, 0.2f);
            Assert.IsTrue(tracker.NeedsRecovery);
            Assert.AreEqual(50f, tracker.SafeDistance);
        }

        [Test]
        public void SpeedingUpAgain_ClearsStuck()
        {
            var tracker = new AIRecoveryTracker();
            tracker.Reset(0f);
            for (int i = 0; i < 4; i++) Ride(tracker, 5f, 0f);
            Ride(tracker, 6f, 10f);
            Assert.AreEqual(0f, tracker.StuckTime);
            Assert.IsFalse(tracker.NeedsRecovery);
        }

        [Test]
        public void OffCourse_NeedsRecoveryAtOnce_WithoutMovingSafePoint()
        {
            var tracker = new AIRecoveryTracker();
            tracker.Reset(0f);
            Ride(tracker, 30f, 15f);
            Ride(tracker, 33f, 15f, offCourse: true);
            Assert.IsTrue(tracker.NeedsRecovery);
            Assert.AreEqual(30f, tracker.SafeDistance);
        }

        [Test]
        public void Airborne_NotJudged()
        {
            var tracker = new AIRecoveryTracker();
            tracker.Reset(0f);
            for (int i = 0; i < 10; i++) Ride(tracker, 80f, 0f, grounded: false);
            Assert.AreEqual(0f, tracker.StuckTime);
            Assert.AreEqual(0f, tracker.SafeDistance);
            Assert.IsFalse(tracker.NeedsRecovery);
        }
    }
}
