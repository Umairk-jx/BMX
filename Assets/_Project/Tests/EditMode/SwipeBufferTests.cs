using BMX.Gameplay.Input;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class SwipeBufferTests
    {
        private const float Lifetime = 0.2f;

        [Test]
        public void ConsumeStunt_SwipeUpWhileAirborne_ReturnsBarspinOnce()
        {
            var buffer = new SwipeBuffer(Lifetime);
            buffer.Push(SwipeDirection.Up, 0f);
            Assert.AreEqual(StuntRequest.Barspin, buffer.ConsumeStunt(true, 0.1f));
            Assert.AreEqual(StuntRequest.None, buffer.ConsumeStunt(true, 0.1f));
        }

        [Test]
        public void ConsumeStunt_SwipeDownWhileAirborne_ReturnsFlip()
        {
            var buffer = new SwipeBuffer(Lifetime);
            buffer.Push(SwipeDirection.Down, 0f);
            Assert.AreEqual(StuntRequest.Flip, buffer.ConsumeStunt(true, 0f));
        }

        [Test]
        public void ConsumeStunt_SwipeUpOnGround_ReturnsNone()
        {
            var buffer = new SwipeBuffer(Lifetime);
            buffer.Push(SwipeDirection.Up, 0f);
            Assert.AreEqual(StuntRequest.None, buffer.ConsumeStunt(false, 0f));
        }

        [Test]
        public void ConsumeStunt_AfterLifetime_SwipeExpired()
        {
            var buffer = new SwipeBuffer(Lifetime);
            buffer.Push(SwipeDirection.Up, 0f);
            Assert.AreEqual(StuntRequest.None, buffer.ConsumeStunt(true, Lifetime + 0.01f));
        }
    }
}
