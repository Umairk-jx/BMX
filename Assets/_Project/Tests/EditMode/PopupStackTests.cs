using System;
using System.Collections.Generic;
using BMX.UI.Popups;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class PopupStackTests
    {
        private sealed class FakePopup : IPopup
        {
            public bool Visible;
            public int Shown;
            public int Hidden;

            public void Show()
            {
                Visible = true;
                Shown++;
            }

            public void Hide()
            {
                Visible = false;
                Hidden++;
            }
        }

        private PopupStack _stack;
        private FakePopup _settings;
        private FakePopup _confirm;
        private List<IPopup> _opened;
        private List<IPopup> _closed;

        [SetUp]
        public void SetUp()
        {
            _stack = new PopupStack();
            _settings = new FakePopup();
            _confirm = new FakePopup();
            _opened = new List<IPopup>();
            _closed = new List<IPopup>();
            _stack.Opened += _opened.Add;
            _stack.Closed += _closed.Add;
        }

        [Test]
        public void Open_ShowsPopup_AndRaisesOpened()
        {
            _stack.Open(_settings);

            Assert.IsTrue(_settings.Visible);
            Assert.AreSame(_settings, _stack.Top);
            Assert.AreEqual(1, _stack.Count);
            CollectionAssert.AreEqual(new IPopup[] { _settings }, _opened);
        }

        [Test]
        public void OpenSecond_HidesFirst_OnlyOneVisible()
        {
            _stack.Open(_settings);
            _stack.Open(_confirm);

            Assert.IsFalse(_settings.Visible);
            Assert.IsTrue(_confirm.Visible);
            Assert.AreSame(_confirm, _stack.Top);
            Assert.AreEqual(2, _stack.Count);
        }

        [Test]
        public void CloseTop_ShowsPopupBelow_AndRaisesClosed()
        {
            _stack.Open(_settings);
            _stack.Open(_confirm);

            Assert.IsTrue(_stack.CloseTop());
            Assert.IsFalse(_confirm.Visible);
            Assert.IsTrue(_settings.Visible);
            Assert.AreSame(_settings, _stack.Top);
            CollectionAssert.AreEqual(new IPopup[] { _confirm }, _closed);
        }

        [Test]
        public void HandleBack_ClosesTop_FalseWhenEmpty()
        {
            Assert.IsFalse(_stack.HandleBack());

            _stack.Open(_settings);
            Assert.IsTrue(_stack.HandleBack());
            Assert.IsFalse(_settings.Visible);
            Assert.IsFalse(_stack.IsOpen);
            Assert.IsFalse(_stack.HandleBack());
        }

        [Test]
        public void OpenSameTwice_Ignored()
        {
            _stack.Open(_settings);
            _stack.Open(_settings);

            Assert.AreEqual(1, _stack.Count);
            Assert.AreEqual(1, _settings.Shown);
            Assert.AreEqual(1, _opened.Count);
        }

        [Test]
        public void ReopenLower_MovesItToTop()
        {
            _stack.Open(_settings);
            _stack.Open(_confirm);
            _stack.Open(_settings);

            Assert.AreEqual(2, _stack.Count);
            Assert.AreSame(_settings, _stack.Top);
            Assert.IsFalse(_confirm.Visible);
            Assert.IsTrue(_settings.Visible);
        }

        [Test]
        public void CloseLower_DoesNotShowAnything()
        {
            _stack.Open(_settings);
            _stack.Open(_confirm);
            int confirmShown = _confirm.Shown;

            Assert.IsTrue(_stack.Close(_settings));
            Assert.AreSame(_confirm, _stack.Top);
            Assert.AreEqual(confirmShown, _confirm.Shown);
            Assert.IsFalse(_stack.Close(_settings));
        }

        [Test]
        public void CloseAll_HidesEverything_TopFirst()
        {
            _stack.Open(_settings);
            _stack.Open(_confirm);
            _stack.CloseAll();

            Assert.AreEqual(0, _stack.Count);
            Assert.IsNull(_stack.Top);
            CollectionAssert.AreEqual(new IPopup[] { _confirm, _settings }, _closed);
        }

        [Test]
        public void Open_Null_Throws() => Assert.Throws<ArgumentNullException>(() => _stack.Open(null));
    }
}
