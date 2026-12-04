using BMX.UI.Popups;
using BMX.UI.Settings;
using BMX.UI.Theme;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static BMX.Editor.Setup.UiLayoutKit;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// G9/D28: builds Prefabs/UI/Screens/SettingsPopup.prefab laid out like the Milanote Settings wireframe: dimmed backdrop, panel
    /// with title + Close (X), Music / SFX / Haptics toggle rows, Remove Ads, Restore Purchase, Privacy Policy + Contact Us.
    /// Root = overlay canvas above the Main Screen + CanvasGroup + PopupView + SettingsView, all fields wired. Saves over the prefab
    /// in place (GUID kept). The scene instance must start inactive (PopupView.Show activates it).
    /// </summary>
    internal static class SettingsPopupLayoutBuilder
    {
        internal const string PrefabPath = ScreensFolder + "/SettingsPopup.prefab";

        private const int SortingOrder = 10;
        private const float Inset = 50f;
        private static readonly Color DimColor = new Color(0f, 0f, 0f, 0.55f);

        internal static GameObject BuildPrefab()
        {
            UITheme theme = FindTheme();
            Color primary = theme != null ? theme.Primary : FallbackPrimary;
            TMP_FontAsset titleFont = theme != null ? theme.TitleFont : null;
            TMP_FontAsset bodyFont = theme != null ? theme.BodyFont : null;

            GameObject root = CreateCanvasRoot("SettingsPopup", SortingOrder);
            root.AddComponent<CanvasGroup>();

            Image dim = CreatePanel("Dim", root.transform, DimColor).GetComponent<Image>();
            dim.sprite = null;
            dim.raycastTarget = true;
            Stretch(dim.rectTransform);

            RectTransform safe = CreateSafeArea(root.transform);
            RectTransform panel = CreatePanel("Panel", safe, Color.white);
            Place(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(940f, 1220f));

            TextMeshProUGUI title = CreateLabel("Title", "Settings", panel, 64f, InkColor, titleFont);
            title.fontStyle = FontStyles.Bold;
            title.alignment = TextAlignmentOptions.MidlineLeft;
            PlaceRow(title.rectTransform, Inset, 120f, Inset);

            Button close = CreateButton("CloseButton", panel, "X", SoftColor, InkColor, 48f, titleFont, out _);
            Place((RectTransform)close.transform, Vector2.one, Vector2.one, Vector2.one, new Vector2(-Inset, -Inset - 5f), new Vector2(110f, 110f));

            float top = Inset + 150f;
            Toggle music = CreateToggleRow("MusicToggle", panel, "Music", primary, bodyFont);
            PlaceRow((RectTransform)music.transform, top, 140f, Inset);
            top += 156f;
            Toggle sfx = CreateToggleRow("SfxToggle", panel, "SFX", primary, bodyFont);
            PlaceRow((RectTransform)sfx.transform, top, 140f, Inset);
            top += 156f;
            Toggle haptics = CreateToggleRow("HapticsToggle", panel, "Haptics", primary, bodyFont);
            PlaceRow((RectTransform)haptics.transform, top, 140f, Inset);
            top += 170f;

            Button removeAds = CreateButton("RemoveAdsButton", panel, "Remove Ads", primary, Color.white, 50f, titleFont, out TextMeshProUGUI removeAdsLabel);
            removeAdsLabel.fontStyle = FontStyles.Bold;
            PlaceRow((RectTransform)removeAds.transform, top, 150f, Inset);
            top += 170f;

            Button restore = CreateButton("RestoreButton", panel, "Restore Purchase", SoftColor, InkColor, 42f, bodyFont, out _);
            PlaceRow((RectTransform)restore.transform, top, 130f, Inset);
            top += 160f;

            RectTransform links = NewUi("Links", panel);
            PlaceRow(links, top, 120f, Inset);
            Button privacy = CreateButton("PrivacyButton", links, "Privacy Policy", SoftColor, InkColor, 36f, bodyFont, out _);
            Place((RectTransform)privacy.transform, Vector2.zero, new Vector2(0.5f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(-10f, 0f));
            Button contact = CreateButton("ContactButton", links, "Contact Us", SoftColor, InkColor, 36f, bodyFont, out _);
            Place((RectTransform)contact.transform, new Vector2(0.5f, 0f), Vector2.one, new Vector2(1f, 0.5f), Vector2.zero, new Vector2(-10f, 0f));

            PopupView popup = root.AddComponent<PopupView>();
            if (theme != null)
            {
                var popupSerialized = new SerializedObject(popup);
                popupSerialized.FindProperty("_theme").objectReferenceValue = theme;
                popupSerialized.ApplyModifiedPropertiesWithoutUndo();
            }

            SettingsView view = root.AddComponent<SettingsView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_musicToggle").objectReferenceValue = music;
            serialized.FindProperty("_sfxToggle").objectReferenceValue = sfx;
            serialized.FindProperty("_hapticsToggle").objectReferenceValue = haptics;
            serialized.FindProperty("_removeAdsButton").objectReferenceValue = removeAds;
            serialized.FindProperty("_restoreButton").objectReferenceValue = restore;
            serialized.FindProperty("_privacyButton").objectReferenceValue = privacy;
            serialized.FindProperty("_contactButton").objectReferenceValue = contact;
            serialized.FindProperty("_closeButton").objectReferenceValue = close;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return SavePrefab(root, PrefabPath);
        }
    }
}
