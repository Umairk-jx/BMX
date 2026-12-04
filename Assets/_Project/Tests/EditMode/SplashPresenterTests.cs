using BMX.UI.Splash;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class SplashPresenterTests
    {
        private sealed class FakeView : ISplashView
        {
            public int Shown;

            public void Show(Sprite art, Sprite logo) => Shown++;
        }

        private FakeView _view;
        private SplashSettings _settings;
        private bool _ready;
        private int _finished;

        [SetUp]
        public void SetUp()
        {
            _view = new FakeView();
            _settings = ScriptableObject.CreateInstance<SplashSettings>(); // MinSeconds = 2
            _ready = true;
            _finished = 0;
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_settings);

        private SplashPresenter Create() => new SplashPresenter(_view, _settings, () => _ready, () => _finished++);

        [Test]
        public void Constructor_ShowsView()
        {
            Create();
            Assert.AreEqual(1, _view.Shown);
        }

        [Test]
        public void WaitsForMinSeconds()
        {
            SplashPresenter splash = Create();

            splash.Tick(1.9f);
            Assert.AreEqual(0, _finished);

            splash.Tick(0.1f);
            Assert.AreEqual(1, _finished);
            Assert.IsTrue(splash.IsFinished);
        }

        [Test]
        public void WaitsForServices_ThenFinishesOnce()
        {
            _ready = false;
            SplashPresenter splash = Create();

            splash.Tick(5f);
            Assert.AreEqual(0, _finished);

            _ready = true;
            splash.Tick(0.01f);
            splash.Tick(0.01f);
            Assert.AreEqual(1, _finished);
        }
    }
}
