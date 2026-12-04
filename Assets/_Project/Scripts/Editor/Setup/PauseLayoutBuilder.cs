using BMX.UI.Pause;
using BMX.UI.Popups;
using BMX.UI.Theme;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static BMX.Editor.Setup.UiLayoutKit;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// D29 / G5: builds RacePause.prefab for <see cref="RaceUiApplier"/> (saved in place, GUID kept). Not on the board yet: simple UITheme
    /// layout — dimmed backdrop, card with PAUSED, Resume, Restart, Home. Root (always active) holds the PauseBinder; the child
    /// "PausePopup" is an overlay canvas above the results (CanvasGroup + PopupView + PauseView) that starts inactive.
    /// The applier fills _race, _hud and _popups.
    /// </summary>
    internal static class PauseLayoutBuilder
    {
        internal const string PrefabPath = ScreensFolder + "/RacePause.prefab";

        private const int SortingOrder = 30;
        private const float Inset = 60f;
        private static readonly Color DimColor = new Color(0f, 0f, 0f, 0.6f);
        private static readonly Color FallbackBackground = new Color(0.08f, 0.09f, 0.12f, 0.92f);

        internal static GameObject BuildPrefab()
        {
            UITheme theme = FindTheme();
            Color primary = theme != null ? theme.Primary : FallbackPrimary;
            Color background = theme != null ? theme.Background : FallbackBackground;
            Color text = theme != null ? theme.Text : Color.white;
            TMP_FontAsset titleFont = theme != null ? theme.TitleFont : null;

            var root = new GameObject("RacePause");
            GameObject popupRoot = CreateCanvasRoot("PausePopup", SortingOrder);
            popupRoot.transform.SetParent(root.transform, false);
            popupRoot.AddComponent<CanvasGroup>();

            Image dim = CreatePanel("Dim", popupRoot.transform, DimColor).GetComponent<Image>();
            dim.sprite = null;
            dim.raycastTarget = true;
            Stretch(dim.rectTransform);

            RectTransform safe = CreateSafeArea(popupRoot.transform);
            RectTransform card = CreatePanel("Card", safe, background);
            Place(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820f, 860f));

            TextMeshProUGUI title = CreateLabel("Title", "PAUSED", card, 96f, text, titleFont);
            title.fontStyle = FontStyles.Bold;
            title.alignment = TextAlignmentOptions.Center;
            PlaceRow(title.rectTransform, Inset, 140f, Inset);

            Button resume = CreateButton("ResumeButton", card, "RESUME", primary, Color.white, 60f, titleFont, out _);
            ApplySprite(resume, theme != null ? theme.PrimaryButton : null);
            PlaceRow((RectTransform)resume.transform, Inset + 200f, 160f, Inset);

            Button restart = CreateButton("RestartButton", card, "RESTART", SoftColor, InkColor, 52f, titleFont, out _);
            ApplySprite(restart, theme != null ? theme.SecondaryButton : null);
            PlaceRow((RectTransform)restart.transform, Inset + 390f, 140f, Inset);

            Button home = CreateButton("HomeButton", card, "HOME", SoftColor, InkColor, 52f, titleFont, out _);
            ApplySprite(home, theme != null ? theme.SecondaryButton : null);
            PlaceRow((RectTransform)home.transform, Inset + 560f, 140f, Inset);

            PopupView popup = popupRoot.AddComponent<PopupView>();
            var popupSerialized = new SerializedObject(popup);
            popupSerialized.FindProperty("_theme").objectReferenceValue = theme;
            popupSerialized.ApplyModifiedPropertiesWithoutUndo();

            PauseView view = popupRoot.AddComponent<PauseView>();
            var viewSerialized = new SerializedObject(view);
            viewSerialized.FindProperty("_resumeButton").objectReferenceValue = resume;
            viewSerialized.FindProperty("_restartButton").objectReferenceValue = restart;
            viewSerialized.FindProperty("_homeButton").objectReferenceValue = home;
            viewSerialized.ApplyModifiedPropertiesWithoutUndo();

            PauseBinder binder = root.AddComponent<PauseBinder>();
            var binderSerialized = new SerializedObject(binder);
            binderSerialized.FindProperty("_popup").objectReferenceValue = popup;
            binderSerialized.FindProperty("_view").objectReferenceValue = view;
            binderSerialized.ApplyModifiedPropertiesWithoutUndo();

            popupRoot.SetActive(false);
            return SavePrefab(root, PrefabPath);
        }

        private static void ApplySprite(Button button, Sprite sprite)
        {
            if (sprite == null) return;

            var image = (Image)button.targetGraphic;
            image.sprite = sprite;
            image.color = Color.white;
        }
    }
}
