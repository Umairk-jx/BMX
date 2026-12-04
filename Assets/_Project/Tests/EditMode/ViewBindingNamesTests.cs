using BMX.Editor.UI;
using BMX.UI.Layout;
using BMX.UI.Menu;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.Tests
{
    public sealed class ViewBindingNamesTests
    {
        [TestCase("_playButton", "PlayButton")]
        [TestCase("_playButton", "playbutton")]
        [TestCase("_playButton", "Play Button")]
        [TestCase("_playButton", "play_button")]
        [TestCase("_playButton", "Play-Button")]
        [TestCase("m_Title", "Title")]
        [TestCase("_title", "TITLE")]
        [TestCase("publicField", "PublicField")]
        public void Matches_IgnoresPrefixCaseAndSeparators(string field, string objectName) =>
            Assert.IsTrue(ViewBindingNames.Matches(field, objectName));

        [TestCase("_playButton", "PlayButton2")]
        [TestCase("_playButton", "Play")]
        [TestCase("_play", "PlayButton")]
        [TestCase("_title", "Subtitle")]
        [TestCase("_", "")]
        [TestCase("", "")]
        public void Matches_RejectsDifferentNames(string field, string objectName) =>
            Assert.IsFalse(ViewBindingNames.Matches(field, objectName));

        [TestCase("_playButton", "PlayButton")]
        [TestCase("m_title", "Title")]
        [TestCase("__levelList", "LevelList")]
        [TestCase("garage", "Garage")]
        public void ToObjectName_StripsPrefix_AndCapitalizes(string field, string expected) =>
            Assert.AreEqual(expected, ViewBindingNames.ToObjectName(field));

        [Test]
        public void ToObjectName_RoundTripsThroughMatches()
        {
            const string field = "_nitroFill";
            Assert.IsTrue(ViewBindingNames.Matches(field, ViewBindingNames.ToObjectName(field)));
        }

        [Test]
        public void Bindable_UiTypesAndViews_Only()
        {
            Assert.IsTrue(ViewAutoBinder.IsBindable(typeof(Button)));
            Assert.IsTrue(ViewAutoBinder.IsBindable(typeof(TMP_Text)));
            Assert.IsTrue(ViewAutoBinder.IsBindable(typeof(RectTransform)));
            Assert.IsTrue(ViewAutoBinder.IsBindable(typeof(CanvasGroup)));
            Assert.IsTrue(ViewAutoBinder.IsBindable(typeof(MainScreenView)));
            Assert.IsFalse(ViewAutoBinder.IsBindable(typeof(MenuBinder)));
            Assert.IsFalse(ViewAutoBinder.IsBindable(typeof(Transform)));
            Assert.IsFalse(ViewAutoBinder.IsBindable(typeof(GameObject)));
        }

        [Test]
        public void SafeArea_ToAnchors_NormalizesAndClamps()
        {
            SafeAreaMath.ToAnchors(new Rect(0f, 100f, 1080f, 1700f), new Vector2(1080f, 1920f), out Vector2 min, out Vector2 max);
            Assert.AreEqual(0f, min.x, 1e-5f);
            Assert.AreEqual(100f / 1920f, min.y, 1e-5f);
            Assert.AreEqual(1f, max.x, 1e-5f);
            Assert.AreEqual(1800f / 1920f, max.y, 1e-5f);

            SafeAreaMath.ToAnchors(new Rect(0f, 0f, 10f, 10f), Vector2.zero, out min, out max);
            Assert.AreEqual(Vector2.zero, min);
            Assert.AreEqual(Vector2.one, max);
        }
    }
}
