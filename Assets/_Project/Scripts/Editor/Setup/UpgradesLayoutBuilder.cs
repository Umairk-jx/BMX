using BMX.UI.Popups;
using BMX.UI.Theme;
using BMX.UI.Upgrades;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static BMX.Editor.Setup.UiLayoutKit;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// D29 / G6: builds Prefabs/UI/Screens/UpgradesScreen.prefab like the Milanote "Gear Up" wireframe (portrait 1080×1920): top bar
    /// Back · GEAR UP · Coins, bike preview (RawImage + part highlight ring), Tires / Body / Nitro tabs, branch name + LV n/max,
    /// stat bar (next-level gain behind the current fill), big UPGRADE button with the cost. Root = full-screen overlay canvas above the
    /// Main Screen and below Settings + CanvasGroup + PopupView + UpgradesView + UpgradesBikePreview, all prefab fields wired; the scene
    /// builder fills the preview's camera and backdrop. Saves in place (GUID kept). The scene instance starts inactive.
    /// </summary>
    internal static class UpgradesLayoutBuilder
    {
        internal const string PrefabPath = ScreensFolder + "/UpgradesScreen.prefab";

        private const int SortingOrder = 5;
        private const float Inset = 40f;
        private const string KnobPath = "UI/Skin/Knob.psd";
        private static readonly Color FallbackBackground = new Color(0.08f, 0.09f, 0.12f, 1f);
        private static readonly Color CoinsColor = new Color(0.72f, 0.47f, 0.12f);
        private static readonly Color BarBackColor = new Color(1f, 1f, 1f, 0.15f);
        private static readonly string[] TabNames = { "TIRES", "BODY", "NITRO" };

        internal static GameObject BuildPrefab()
        {
            UITheme theme = FindTheme();
            Color primary = theme != null ? theme.Primary : FallbackPrimary;
            Color positive = theme != null ? theme.Positive : new Color(0.3f, 0.85f, 0.35f);
            Color background = theme != null ? new Color(theme.Background.r, theme.Background.g, theme.Background.b, 1f) : FallbackBackground;
            Color text = theme != null ? theme.Text : Color.white;
            TMP_FontAsset titleFont = theme != null ? theme.TitleFont : null;
            TMP_FontAsset bodyFont = theme != null ? theme.BodyFont : null;

            GameObject root = CreateCanvasRoot("UpgradesScreen", SortingOrder);
            root.AddComponent<CanvasGroup>();

            Image backdrop = CreatePanel("Background", root.transform, background).GetComponent<Image>();
            backdrop.sprite = null;
            backdrop.raycastTarget = true;
            Stretch(backdrop.rectTransform);

            RectTransform safe = CreateSafeArea(root.transform);

            // Top bar: Back · GEAR UP · Coins
            RectTransform topBar = NewUi("TopBar", safe);
            Place(topBar, new Vector2(0f, 1f), Vector2.one, new Vector2(0.5f, 1f), new Vector2(0f, -Inset), new Vector2(-2f * Inset, 130f));

            Button back = CreateButton("BackButton", topBar, "BACK", PanelColor, InkColor, 30f, bodyFont, out _);
            Place((RectTransform)back.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(180f, 120f));

            TextMeshProUGUI title = CreateLabel("Title", "GEAR UP", topBar, 72f, text, titleFont);
            title.fontStyle = FontStyles.Bold;
            title.alignment = TextAlignmentOptions.Center;
            Stretch(title.rectTransform);

            RectTransform coins = CreatePanel("CoinsPanel", topBar, PanelColor);
            Place(coins, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(240f, 120f));
            TextMeshProUGUI coinsText = CreateLabel("CoinsText", "0", coins, 48f, CoinsColor, titleFont);
            coinsText.alignment = TextAlignmentOptions.Center;
            Stretch(coinsText.rectTransform);

            // Bike preview + highlight ring
            RectTransform previewFrame = CreatePanel("PreviewFrame", safe, BarBackColor);
            PlaceRow(previewFrame, 200f, 820f, Inset);
            RawImage preview = NewUi("Preview", previewFrame).gameObject.AddComponent<RawImage>();
            preview.raycastTarget = false;
            preview.color = Color.white;
            Place(preview.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800f, 800f));

            Image ring = CreatePanel("PartHighlight", preview.transform, new Color(primary.r, primary.g, primary.b, 0.45f)).GetComponent<Image>();
            ring.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(KnobPath);
            ring.type = Image.Type.Simple;
            Place(ring.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(170f, 170f));
            ring.gameObject.SetActive(false);

            // Branch tabs
            RectTransform tabRow = NewUi("Tabs", safe);
            PlaceRow(tabRow, 1050f, 130f, Inset);
            var tabs = new Button[TabNames.Length];
            float tabWidth = 1f / TabNames.Length;
            for (int i = 0; i < TabNames.Length; i++)
            {
                Button tab = CreateButton(TabNames[i][0] + TabNames[i].Substring(1).ToLowerInvariant() + "Tab", tabRow, TabNames[i],
                    SoftColor, InkColor, 40f, titleFont, out _);
                Place((RectTransform)tab.transform, new Vector2(i * tabWidth, 0f), new Vector2((i + 1) * tabWidth, 1f), new Vector2(0.5f, 0.5f),
                    Vector2.zero, new Vector2(-16f, 0f));
                tabs[i] = tab;
            }

            // Branch name + level
            TextMeshProUGUI branchName = CreateLabel("BranchName", "Tires", safe, 56f, text, titleFont);
            branchName.fontStyle = FontStyles.Bold;
            branchName.alignment = TextAlignmentOptions.MidlineLeft;
            PlaceRow(branchName.rectTransform, 1210f, 90f, Inset + 10f);
            TextMeshProUGUI level = CreateLabel("LevelText", "LV 0/0", safe, 48f, text, bodyFont);
            level.alignment = TextAlignmentOptions.MidlineRight;
            PlaceRow(level.rectTransform, 1210f, 90f, Inset + 10f);

            // Stat bar: back · gain (next level) · current
            RectTransform bar = CreatePanel("StatBar", safe, BarBackColor);
            PlaceRow(bar, 1320f, 64f, Inset + 10f);
            Image gain = CreateFill("GainFill", bar, new Color(positive.r, positive.g, positive.b, 0.55f));
            Image fill = CreateFill("Fill", bar, primary);

            // Upgrade button
            Button upgrade = CreateButton("UpgradeButton", safe, "UPGRADE  0", primary, Color.white, 64f, titleFont, out TextMeshProUGUI upgradeLabel);
            upgradeLabel.fontStyle = FontStyles.Bold;
            ApplySprite(upgrade, theme != null ? theme.PrimaryButton : null);
            Place((RectTransform)upgrade.transform, Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(-120f, 210f));

            PopupView popup = root.AddComponent<PopupView>();
            var popupSerialized = new SerializedObject(popup);
            popupSerialized.FindProperty("_theme").objectReferenceValue = theme;
            popupSerialized.ApplyModifiedPropertiesWithoutUndo();

            UpgradesBikePreview bikePreview = root.AddComponent<UpgradesBikePreview>();
            var previewSerialized = new SerializedObject(bikePreview);
            previewSerialized.FindProperty("_image").objectReferenceValue = preview;
            previewSerialized.FindProperty("_highlight").objectReferenceValue = ring.rectTransform;
            previewSerialized.ApplyModifiedPropertiesWithoutUndo();

            UpgradesView view = root.AddComponent<UpgradesView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_backButton").objectReferenceValue = back;
            serialized.FindProperty("_coinsText").objectReferenceValue = coinsText;
            SerializedProperty tabArray = serialized.FindProperty("_tabs");
            tabArray.arraySize = tabs.Length;
            for (int i = 0; i < tabs.Length; i++) tabArray.GetArrayElementAtIndex(i).objectReferenceValue = tabs[i];
            serialized.FindProperty("_tabSelectedColor").colorValue = primary;
            serialized.FindProperty("_tabIdleColor").colorValue = SoftColor;
            serialized.FindProperty("_branchNameText").objectReferenceValue = branchName;
            serialized.FindProperty("_levelText").objectReferenceValue = level;
            serialized.FindProperty("_statFill").objectReferenceValue = fill;
            serialized.FindProperty("_statGainFill").objectReferenceValue = gain;
            serialized.FindProperty("_upgradeButton").objectReferenceValue = upgrade;
            serialized.FindProperty("_upgradeLabel").objectReferenceValue = upgradeLabel;
            serialized.FindProperty("_preview").objectReferenceValue = bikePreview;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return SavePrefab(root, PrefabPath);
        }

        private static Image CreateFill(string name, Transform parent, Color color)
        {
            Image fill = CreatePanel(name, parent, color).GetComponent<Image>();
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            fill.fillAmount = 0f;
            Stretch(fill.rectTransform);
            return fill;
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
