using BMX.Core.Audio;
using BMX.Gameplay.Race;
using BMX.Gameplay.Stunts;
using BMX.UI.Popups;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class StuntFeedbackPresenterTests
    {
        private sealed class FakePopupView : IScorePopupView
        {
            public int Shown;
            public Vector3 Position;
            public string Format;
            public int Value;

            public void Show(Vector3 worldPosition, string format, int value)
            {
                Shown++;
                Position = worldPosition;
                Format = format;
                Value = value;
            }
        }

        private sealed class FakeSfxPlayer : ISfxPlayer
        {
            public int Played;

            public void Play(AudioClip clip, float volume, float pitch) => Played++;
        }

        private FakePopupView _view;
        private FakeSfxPlayer _sfx;
        private RaceEvents _events;
        private StuntFeedbackSettings _settings;
        private StuntFeedbackPresenter _presenter;
        private GameObject _player;

        [SetUp]
        public void SetUp()
        {
            _view = new FakePopupView();
            _sfx = new FakeSfxPlayer();
            _events = new RaceEvents();
            _settings = ScriptableObject.CreateInstance<StuntFeedbackSettings>();
            _player = new GameObject("Player");
            _player.transform.position = new Vector3(1f, 2f, 3f);
            _presenter = new StuntFeedbackPresenter(_view, _sfx, _events, _settings, _player.transform);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
            Object.DestroyImmediate(_player);
            Object.DestroyImmediate(_settings);
        }

        [Test]
        public void CleanLanding_ShowsScoreOverPlayerWithStuntFormat()
        {
            _events.RaiseStuntLanded(new StuntLanding(StuntId.Flip, LandingResult.Clean, 400, 10));

            Assert.AreEqual(1, _view.Shown);
            Assert.AreEqual(400, _view.Value);
            Assert.AreEqual(_settings.FormatFor(StuntId.Flip), _view.Format);
            Assert.AreEqual(new Vector3(1f, 2f + _settings.WorldOffset, 3f), _view.Position);
            Assert.AreEqual(1, _sfx.Played);
        }

        [TestCase(LandingResult.Rough)]
        [TestCase(LandingResult.Failed)]
        public void NotClean_ShowsNothing(LandingResult result)
        {
            _events.RaiseStuntLanded(new StuntLanding(StuntId.Barspin, result, 0, 0));

            Assert.AreEqual(0, _view.Shown);
            Assert.AreEqual(0, _sfx.Played);
        }

        [Test]
        public void CleanWithoutScore_ShowsNothing()
        {
            _events.RaiseStuntLanded(new StuntLanding(StuntId.Barspin, LandingResult.Clean, 0, 0));
            Assert.AreEqual(0, _view.Shown);
        }

        [Test]
        public void Dispose_StopsListening()
        {
            _presenter.Dispose();
            _events.RaiseStuntLanded(new StuntLanding(StuntId.Barspin, LandingResult.Clean, 100, 5));
            Assert.AreEqual(0, _view.Shown);
        }
    }
}
