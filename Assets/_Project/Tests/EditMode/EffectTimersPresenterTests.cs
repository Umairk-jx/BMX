using BMX.Gameplay.Pickups;
using BMX.UI.Effects;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class EffectTimersPresenterTests
    {
        private sealed class FakeView : IEffectTimersView
        {
            public readonly bool[] Active = new bool[ActiveEffects.Count];
            public readonly float[] Fill = new float[ActiveEffects.Count];
            public int FillCalls;

            public void SetActive(ActiveEffectId id, bool active) => Active[(int)id] = active;

            public void SetFill(ActiveEffectId id, float normalized)
            {
                FillCalls++;
                Fill[(int)id] = normalized;
            }
        }

        private FakeView _view;
        private ActiveEffects _effects;
        private EffectTimersPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _view = new FakeView();
            _effects = new ActiveEffects();
            _presenter = new EffectTimersPresenter(_view, _effects);
        }

        [TearDown]
        public void TearDown() => _presenter.Dispose();

        [Test]
        public void StartsHidden()
        {
            Assert.IsFalse(_view.Active[(int)ActiveEffectId.Magnet]);
            Assert.IsFalse(_view.Active[(int)ActiveEffectId.ScoreMultiplier]);
        }

        [Test]
        public void Started_ShowsIconWithFullFill()
        {
            _effects.Activate(ActiveEffectId.Magnet, 4f);

            Assert.IsTrue(_view.Active[(int)ActiveEffectId.Magnet]);
            Assert.AreEqual(1f, _view.Fill[(int)ActiveEffectId.Magnet]);
            Assert.IsFalse(_view.Active[(int)ActiveEffectId.ScoreMultiplier]);
        }

        [Test]
        public void Tick_UpdatesFillOfActiveEffectsOnly()
        {
            _effects.Activate(ActiveEffectId.ScoreMultiplier, 4f, 2f);
            _effects.Tick(1f);
            int callsBefore = _view.FillCalls;

            _presenter.Tick();

            Assert.AreEqual(callsBefore + 1, _view.FillCalls);
            Assert.AreEqual(0.75f, _view.Fill[(int)ActiveEffectId.ScoreMultiplier], 1e-5f);
        }

        [Test]
        public void Ended_HidesIconAndStopsFilling()
        {
            _effects.Activate(ActiveEffectId.Magnet, 1f);
            _effects.Tick(1.5f);
            int callsBefore = _view.FillCalls;

            _presenter.Tick();

            Assert.IsFalse(_view.Active[(int)ActiveEffectId.Magnet]);
            Assert.AreEqual(callsBefore, _view.FillCalls);
        }

        [Test]
        public void AlreadyActive_ShownOnConstruction()
        {
            _effects.Activate(ActiveEffectId.Magnet, 2f);
            var view = new FakeView();

            using (new EffectTimersPresenter(view, _effects))
                Assert.IsTrue(view.Active[(int)ActiveEffectId.Magnet]);
        }

        [Test]
        public void Disposed_IgnoresEffectChanges()
        {
            _presenter.Dispose();

            _effects.Activate(ActiveEffectId.Magnet, 2f);

            Assert.IsFalse(_view.Active[(int)ActiveEffectId.Magnet]);
        }
    }
}
