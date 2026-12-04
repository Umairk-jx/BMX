using BMX.Gameplay.Pickups;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class ActiveEffectsTests
    {
        private ActiveEffects _effects;
        private int _started;
        private int _ended;
        private ActiveEffectId _lastEnded;

        [SetUp]
        public void SetUp()
        {
            _effects = new ActiveEffects();
            _started = 0;
            _ended = 0;
            _effects.Started += _ => _started++;
            _effects.Ended += id =>
            {
                _ended++;
                _lastEnded = id;
            };
        }

        [Test]
        public void StartsInactive()
        {
            Assert.IsFalse(_effects.IsActive(ActiveEffectId.Magnet));
            Assert.AreEqual(0f, _effects.Normalized(ActiveEffectId.Magnet));
        }

        [Test]
        public void Activate_TracksRemainingValueAndRaisesStarted()
        {
            _effects.Activate(ActiveEffectId.ScoreMultiplier, 8f, 2f);

            Assert.IsTrue(_effects.IsActive(ActiveEffectId.ScoreMultiplier));
            Assert.IsFalse(_effects.IsActive(ActiveEffectId.Magnet));
            Assert.AreEqual(8f, _effects.Remaining(ActiveEffectId.ScoreMultiplier));
            Assert.AreEqual(2f, _effects.Value(ActiveEffectId.ScoreMultiplier));
            Assert.AreEqual(1, _started);
        }

        [Test]
        public void Tick_CountsDownAndNormalizes()
        {
            _effects.Activate(ActiveEffectId.Magnet, 6f);
            _effects.Tick(1.5f);

            Assert.AreEqual(4.5f, _effects.Remaining(ActiveEffectId.Magnet), 1e-5f);
            Assert.AreEqual(0.75f, _effects.Normalized(ActiveEffectId.Magnet), 1e-5f);
        }

        [Test]
        public void Tick_PastDuration_EndsOnce()
        {
            _effects.Activate(ActiveEffectId.Magnet, 1f);
            _effects.Tick(0.6f);
            _effects.Tick(0.6f);
            _effects.Tick(0.6f);

            Assert.IsFalse(_effects.IsActive(ActiveEffectId.Magnet));
            Assert.AreEqual(1, _ended);
            Assert.AreEqual(ActiveEffectId.Magnet, _lastEnded);
            Assert.AreEqual(0f, _effects.Remaining(ActiveEffectId.Magnet));
        }

        [Test]
        public void Reactivate_RefreshesWithoutSecondStarted()
        {
            _effects.Activate(ActiveEffectId.Magnet, 6f);
            _effects.Tick(5f);
            _effects.Activate(ActiveEffectId.Magnet, 6f);

            Assert.AreEqual(6f, _effects.Remaining(ActiveEffectId.Magnet));
            Assert.AreEqual(1, _started);
            Assert.AreEqual(0, _ended);
        }

        [Test]
        public void EffectsAreIndependent()
        {
            _effects.Activate(ActiveEffectId.Magnet, 1f);
            _effects.Activate(ActiveEffectId.ScoreMultiplier, 3f, 2f);
            _effects.Tick(2f);

            Assert.IsFalse(_effects.IsActive(ActiveEffectId.Magnet));
            Assert.IsTrue(_effects.IsActive(ActiveEffectId.ScoreMultiplier));
            Assert.AreEqual(1, _ended);
        }

        [Test]
        public void Clear_EndsOnlyActiveEffects()
        {
            _effects.Activate(ActiveEffectId.ScoreMultiplier, 8f, 2f);
            _effects.Clear();

            Assert.IsFalse(_effects.IsActive(ActiveEffectId.ScoreMultiplier));
            Assert.AreEqual(1, _ended);
            Assert.AreEqual(ActiveEffectId.ScoreMultiplier, _lastEnded);
        }

        [Test]
        public void NonPositiveDuration_Ignored()
        {
            _effects.Activate(ActiveEffectId.Magnet, 0f);
            _effects.Activate(ActiveEffectId.Magnet, -1f);

            Assert.IsFalse(_effects.IsActive(ActiveEffectId.Magnet));
            Assert.AreEqual(0, _started);
        }
    }
}
