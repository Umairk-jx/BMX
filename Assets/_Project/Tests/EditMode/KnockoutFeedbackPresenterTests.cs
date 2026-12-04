using BMX.Core.Audio;
using BMX.Gameplay.Bikes;
using BMX.Gameplay.Race;
using BMX.UI.Popups;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class KnockoutFeedbackPresenterTests
    {
        private sealed class FakePopupView : IKnockoutPopupView
        {
            public int Shown;
            public int Hidden;
            public Vector3 Position;
            public int Coins;

            public void Show(Vector3 worldPosition, int coins)
            {
                Shown++;
                Position = worldPosition;
                Coins = coins;
            }

            public void HideAll() => Hidden++;
        }

        private sealed class FakeSfxPlayer : ISfxPlayer
        {
            public int Played;
            public AudioClip Clip;

            public void Play(AudioClip clip, float volume, float pitch)
            {
                Played++;
                Clip = clip;
            }
        }

        private FakePopupView _view;
        private FakeSfxPlayer _sfx;
        private RaceEvents _events;
        private KnockoutFeedbackSettings _settings;
        private KnockoutFeedbackPresenter _presenter;
        private Bike _victim;

        [SetUp]
        public void SetUp()
        {
            _view = new FakePopupView();
            _sfx = new FakeSfxPlayer();
            _events = new RaceEvents();
            _settings = ScriptableObject.CreateInstance<KnockoutFeedbackSettings>();
            _presenter = new KnockoutFeedbackPresenter(_view, _sfx, _events, _settings);

            var go = new GameObject("Victim");
            go.transform.position = new Vector3(1f, 2f, 3f);
            _victim = go.AddComponent<Bike>();
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
            Object.DestroyImmediate(_victim.gameObject);
            Object.DestroyImmediate(_settings);
        }

        [Test]
        public void Knockout_ShowsPopupAtVictimWithCoins()
        {
            _events.RaiseKnockout(_victim, 10);

            Assert.AreEqual(1, _view.Shown);
            Assert.AreEqual(new Vector3(1f, 2f, 3f), _view.Position);
            Assert.AreEqual(10, _view.Coins);
        }

        [Test]
        public void Knockout_PlaysConfiguredSfxOnce()
        {
            _events.RaiseKnockout(_victim, 10);

            Assert.AreEqual(1, _sfx.Played);
            Assert.AreSame(_settings.Sfx, _sfx.Clip);
        }

        [Test]
        public void RaceReset_HidesAllPopups()
        {
            _events.RaiseRaceReset();
            Assert.AreEqual(1, _view.Hidden);
        }

        [Test]
        public void Dispose_StopsListening()
        {
            _presenter.Dispose();
            _events.RaiseKnockout(_victim, 10);
            _events.RaiseRaceReset();

            Assert.AreEqual(0, _view.Shown);
            Assert.AreEqual(0, _sfx.Played);
            Assert.AreEqual(0, _view.Hidden);
        }
    }
}
