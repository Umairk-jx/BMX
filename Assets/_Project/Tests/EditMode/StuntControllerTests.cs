using BMX.Gameplay.Cameras;
using BMX.Gameplay.Stunts;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class StuntControllerTests
    {
        private sealed class FakeStunt : IStunt
        {
            public FakeStunt(StuntId id) => Id = id;
            public StuntId Id { get; }
            public float Duration => 0.6f;
            public float Recovery => 0.25f;
            public int Score => 100;
            public int Coins => 5;
            public StuntCameraMode CameraMode => StuntCameraMode.None;
            public StuntCameraSettings CameraSettings => null;
        }

        private readonly FakeStunt _barspin = new FakeStunt(StuntId.Barspin);
        private readonly FakeStunt _flip = new FakeStunt(StuntId.Flip);
        private StuntController _controller;

        [SetUp]
        public void SetUp() => _controller = new StuntController(new IStunt[] { _barspin, _flip });

        [Test]
        public void TryStart_RaisesStartedOnceWithStunt()
        {
            int raised = 0;
            IStunt started = null;
            _controller.Started += stunt =>
            {
                raised++;
                started = stunt;
            };

            _controller.BeginJump();
            _controller.TryStart(StuntId.Barspin);
            _controller.TryStart(StuntId.Flip);

            Assert.AreEqual(1, raised);
            Assert.AreSame(_barspin, started);
        }

        [Test]
        public void BeforeJump_RequestsIgnored()
        {
            Assert.IsFalse(_controller.TryStart(StuntId.Barspin));
            Assert.IsFalse(_controller.IsActive);
        }

        [Test]
        public void OnlyFirstRequestPerJump()
        {
            _controller.BeginJump();
            Assert.IsTrue(_controller.TryStart(StuntId.Flip));
            Assert.IsFalse(_controller.TryStart(StuntId.Barspin));
            Assert.AreSame(_flip, _controller.Current);
        }

        [Test]
        public void NoneOrUnknown_DoesNotUseTheJump()
        {
            var controller = new StuntController(new IStunt[] { _barspin });
            controller.BeginJump();
            Assert.IsFalse(controller.TryStart(StuntId.None));
            Assert.IsFalse(controller.TryStart(StuntId.Flip));
            Assert.IsTrue(controller.TryStart(StuntId.Barspin));
        }

        [Test]
        public void Tick_TracksElapsedAndProgress()
        {
            _controller.BeginJump();
            _controller.Tick(1f);
            Assert.AreEqual(0f, _controller.Elapsed);

            _controller.TryStart(StuntId.Barspin);
            _controller.Tick(0.3f);
            Assert.AreEqual(0.3f, _controller.Elapsed, 1e-5f);
            Assert.AreEqual(0.5f, _controller.Progress, 1e-4f);
            _controller.Tick(1f);
            Assert.AreEqual(1f, _controller.Progress);
        }

        [Test]
        public void Land_NoStunt_CleanWithNullStunt()
        {
            _controller.BeginJump();
            Assert.AreEqual(LandingResult.Clean, _controller.Land(0f, out IStunt stunt));
            Assert.IsNull(stunt);
        }

        [Test]
        public void Land_EvaluatesAndResets()
        {
            _controller.BeginJump();
            _controller.TryStart(StuntId.Barspin);
            _controller.Tick(0.3f);

            Assert.AreEqual(LandingResult.Failed, _controller.Land(0f, out IStunt stunt));
            Assert.AreSame(_barspin, stunt);
            Assert.IsFalse(_controller.IsActive);
            Assert.IsFalse(_controller.TryStart(StuntId.Barspin));
        }

        [Test]
        public void Land_PassesTolerance()
        {
            _controller.BeginJump();
            _controller.TryStart(StuntId.Barspin);
            _controller.Tick(0.76f);
            Assert.AreEqual(LandingResult.Clean, _controller.Land(0.1f, out _));
        }

        [Test]
        public void NextJump_AllowsNewStunt()
        {
            _controller.BeginJump();
            _controller.TryStart(StuntId.Barspin);
            _controller.Tick(1f);
            _controller.Land(0f, out _);

            _controller.BeginJump();
            Assert.IsTrue(_controller.TryStart(StuntId.Flip));
            Assert.AreEqual(0f, _controller.Elapsed);
        }
    }
}
