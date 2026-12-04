using BMX.Gameplay.Knockout;
using BMX.Gameplay.Race;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class KnockoutResolverTests
    {
        private const float Threshold = 3f;
        private const float MinApproach = 1.5f;
        private const float Cooldown = 1f;

        private sealed class FakeRacer : IRacer
        {
            public float Distance => 0f;
        }

        private KnockoutResolver _resolver;
        private FakeRacer _ai;

        [SetUp]
        public void SetUp()
        {
            _resolver = new KnockoutResolver(Threshold, AnimationCurve.Linear(0f, 0f, 1f, 1f), MinApproach, Cooldown);
            _ai = new FakeRacer();
        }

        // Player at lateral 0, AI 0.5 m to the right, both at 18 m/s unless stated.
        private static RiderMotion Player(float lateralVelocity, float speed = 18f) => new RiderMotion(0f, lateralVelocity, speed);
        private static RiderMotion AI(float lateralVelocity, float speed = 18f) => new RiderMotion(0.5f, lateralVelocity, speed);

        [Test]
        public void HardSideSwerveIntoAI_IsKnockout()
        {
            KnockoutResult result = _resolver.Resolve(Player(5f), AI(0f), _ai, 0f);
            Assert.AreEqual(KnockoutOutcome.Knockout, result.Outcome);
            Assert.GreaterOrEqual(result.Impact, Threshold);
        }

        [Test]
        public void GentleSideTouch_IsBump()
        {
            Assert.AreEqual(KnockoutOutcome.Bump, _resolver.Resolve(Player(2f), AI(0f), _ai, 0f).Outcome);
        }

        [Test]
        public void AISwervesIntoStillPlayer_IsBump_PlayerInitiatedOnly()
        {
            Assert.AreEqual(KnockoutOutcome.Bump, _resolver.Resolve(Player(0f), AI(-6f), _ai, 0f).Outcome);
        }

        [Test]
        public void RearEndAtSpeed_IsBump()
        {
            var player = new RiderMotion(0f, 0f, 24f);
            var ai = new RiderMotion(0.2f, 0f, 12f);
            KnockoutResult result = _resolver.Resolve(player, ai, _ai, 0f);
            Assert.AreEqual(KnockoutOutcome.Bump, result.Outcome);
            Assert.AreEqual(0f, result.Impact, 1e-4f);
        }

        [Test]
        public void SwervingAway_IsBump()
        {
            Assert.AreEqual(KnockoutOutcome.Bump, _resolver.Resolve(Player(-5f), AI(0f), _ai, 0f).Outcome);
        }

        [Test]
        public void Impact_SidewaysScalesWithAngle()
        {
            float side = KnockoutResolver.Impact(Player(4f), AI(0f), AnimationCurve.Linear(0f, 0f, 1f, 1f), out _, out _);
            float diagonal = KnockoutResolver.Impact(Player(4f, 22f), AI(0f), AnimationCurve.Linear(0f, 0f, 1f, 1f), out _, out _);
            Assert.AreEqual(4f, side, 1e-4f);
            Assert.Less(diagonal / Mathf.Sqrt(32f), side / 4f);
        }

        [Test]
        public void SameAI_WithinCooldown_IsNone()
        {
            _resolver.Resolve(Player(5f), AI(0f), _ai, 0f);
            Assert.AreEqual(KnockoutOutcome.None, _resolver.Resolve(Player(5f), AI(0f), _ai, 0.5f).Outcome);
            Assert.AreEqual(KnockoutOutcome.Knockout, _resolver.Resolve(Player(5f), AI(0f), _ai, 1.1f).Outcome);
        }

        [Test]
        public void Cooldown_IsPerAI()
        {
            _resolver.Resolve(Player(5f), AI(0f), _ai, 0f);
            Assert.AreEqual(KnockoutOutcome.Knockout, _resolver.Resolve(Player(5f), AI(0f), new FakeRacer(), 0.2f).Outcome);
        }

        [Test]
        public void Reset_ClearsCooldowns()
        {
            _resolver.Resolve(Player(5f), AI(0f), _ai, 0f);
            _resolver.Reset();
            Assert.AreEqual(KnockoutOutcome.Knockout, _resolver.Resolve(Player(5f), AI(0f), _ai, 0.1f).Outcome);
        }

        [Test]
        public void Overlaps_InsideContactBoxOnly()
        {
            Assert.IsTrue(KnockoutResolver.Overlaps(1f, 0.5f, 1.4f, 0.7f));
            Assert.IsFalse(KnockoutResolver.Overlaps(1.5f, 0.5f, 1.4f, 0.7f));
            Assert.IsFalse(KnockoutResolver.Overlaps(0f, -0.8f, 1.4f, 0.7f));
        }
    }
}
