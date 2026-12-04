using BMX.UI.Menu;
using BMX.UI.Theme;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static BMX.Editor.Setup.UiLayoutKit;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// D27/D28: builds Prefabs/UI/Screens/MainScreen.prefab laid out like the Milanote Main Screen wireframe (portrait 1080×1920):
    /// top bar = Profile · Lives + refill timer · Coins · Settings, Store on the right, big PLAY + "LEVEL n" at the bottom, centre left
    /// clear for the 3D backdrop, G6 upgrade shortcuts (Tires · Body · Nitro + LV n/max) above PLAY. The Boss card (G10) comes later.
    /// Saves over the prefab in place, so its GUID and scene references are kept. Uses the project's UITheme when there is one.
    /// </summary>
    internal static class MainScreenLayoutBuilder
    {
        internal const string PrefabPath = ScreensFolder + "/MainScreen.prefab";

        private static readonly Color LivesColor = new Color(0.75f, 0.22f, 0.17f);
        private static readonly Color CoinsColor = new Color(0.72f, 0.47f, 0.12f);
        /// <summary>G6: UpgradeBranch order (Tires, Body, Nitro).</summary>
        private static readonly string[] ShortcutNames = { "Tires", "Body", "Nitro" };

        internal static GameObject BuildPrefab()
        {
            UITheme theme = FindTheme();
            Color primary = theme != null ? theme.Primary : FallbackPrimary;
            TMP_FontAsset titleFont = theme != null ? theme.TitleFont : null;
            TMP_FontAsset bodyFont = theme != null ? theme.BodyFont : null;

            GameObject root = CreateCanvasRoot("MainScreen", 0);
            RectTransform safe = CreateSafeArea(root.transform);

            // Top bar
            RectTransform topBar = NewUi("TopBar", safe);
            Place(topBar, new Vector2(0f, 1f), Vector2.one, new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(-80f, 140f));

            Button profile = CreateButton("ProfileButton", topBar, "PROFILE", PanelColor, InkColor, 26f, bodyFont, out _);
            Place((RectTransform)profile.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(140f, 140f));

            RectTransform lives = CreatePanel("LivesPanel", topBar, PanelColor);
            Place(lives, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(165f, 0f), new Vector2(330f, 120f));
            TextMeshProUGUI livesCaption = CreateLabel("LivesCaption", "LIVES", lives, 24f, MutedInkColor, bodyFont);
            Place(livesCaption.rectTransform, new Vector2(0f, 1f), new Vector2(0.55f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(0f, 34f));
            TextMeshProUGUI livesText = CreateLabel("LivesText", "3/3", lives, 46f, LivesColor, titleFont);
            Place(livesText.rectTransform, Vector2.zero, new Vector2(0.55f, 1f), new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(0f, -44f));
            TextMeshProUGUI refill = CreateLabel("RefillTimerText", "15:00", lives, 34f, InkColor, bodyFont);
            Place(refill.rectTransform, new Vector2(0.55f, 0f), Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-12f, 0f));

            RectTransform coins = CreatePanel("CoinsPanel", topBar, PanelColor);
            Place(coins, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(520f, 0f), new Vector2(260f, 120f));
            TextMeshProUGUI coinsCaption = CreateLabel("CoinsCaption", "COINS", coins, 24f, MutedInkColor, bodyFont);
            Place(coinsCaption.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(0f, 34f));
            TextMeshProUGUI coinsText = CreateLabel("CoinsText", "0", coins, 46f, CoinsColor, titleFont);
            Place(coinsText.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(0f, -44f));

            Button settings = CreateButton("SettingsButton", topBar, "SETTINGS", PanelColor, InkColor, 22f, bodyFont, out _);
            Place((RectTransform)settings.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(130f, 130f));

            // Store (right side, under the top bar)
            Button store = CreateButton("StoreButton", safe, "STORE", PanelColor, InkColor, 30f, bodyFont, out _);
            Place((RectTransform)store.transform, Vector2.one, Vector2.one, Vector2.one, new Vector2(-40f, -220f), new Vector2(190f, 190f));

            // PLAY + level number (bottom)
            Button play = CreateButton("PlayButton", safe, "PLAY", primary, Color.white, 96f, titleFont, out TextMeshProUGUI playLabel);
            Place((RectTransform)play.transform, Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(-120f, 230f));
            playLabel.fontStyle = FontStyles.Bold;
            Place(playLabel.rectTransform, new Vector2(0f, 0.35f), Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            TextMeshProUGUI playLevel = CreateLabel("PlayLevelText", "LEVEL 1", play.transform, 44f, Color.white, bodyFont);
            Place(playLevel.rectTransform, Vector2.zero, new Vector2(1f, 0.38f), new Vector2(0.5f, 0.5f), new Vector2(0f, 8f), Vector2.zero);

            // G6 upgrade shortcuts (Tires · Body · Nitro) above PLAY
            RectTransform shortcutRow = NewUi("UpgradeShortcuts", safe);
            Place(shortcutRow, Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 380f), new Vector2(-120f, 170f));
            var shortcuts = new Button[ShortcutNames.Length];
            var shortcutLevels = new TextMeshProUGUI[ShortcutNames.Length];
            float width = 1f / ShortcutNames.Length;
            for (int i = 0; i < ShortcutNames.Length; i++)
            {
                Button shortcut = CreateButton(ShortcutNames[i] + "Shortcut", shortcutRow, ShortcutNames[i].ToUpperInvariant(), PanelColor, InkColor,
                    38f, titleFont, out TextMeshProUGUI caption);
                Place((RectTransform)shortcut.transform, new Vector2(i * width, 0f), new Vector2((i + 1) * width, 1f), new Vector2(0.5f, 0.5f),
                    Vector2.zero, new Vector2(-20f, 0f));
                Place(caption.rectTransform, new Vector2(0f, 0.45f), Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                TextMeshProUGUI levelText = CreateLabel("LevelText", "LV 0/0", shortcut.transform, 32f, MutedInkColor, bodyFont);
                Place(levelText.rectTransform, Vector2.zero, new Vector2(1f, 0.45f), new Vector2(0.5f, 0.5f), new Vector2(0f, 6f), Vector2.zero);
                shortcuts[i] = shortcut;
                shortcutLevels[i] = levelText;
            }

            MainScreenView view = root.AddComponent<MainScreenView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_playButton").objectReferenceValue = play;
            serialized.FindProperty("_playLevelText").objectReferenceValue = playLevel;
            serialized.FindProperty("_settingsButton").objectReferenceValue = settings;
            serialized.FindProperty("_profileButton").objectReferenceValue = profile;
            serialized.FindProperty("_storeButton").objectReferenceValue = store;
            serialized.FindProperty("_coinsText").objectReferenceValue = coinsText;
            serialized.FindProperty("_livesText").objectReferenceValue = livesText;
            serialized.FindProperty("_refillTimerText").objectReferenceValue = refill;
            SerializedProperty shortcutArray = serialized.FindProperty("_upgradeShortcuts");
            SerializedProperty levelArray = serialized.FindProperty("_upgradeShortcutLevels");
            shortcutArray.arraySize = shortcuts.Length;
            levelArray.arraySize = shortcutLevels.Length;
            for (int i = 0; i < shortcuts.Length; i++)
            {
                shortcutArray.GetArrayElementAtIndex(i).objectReferenceValue = shortcuts[i];
                levelArray.GetArrayElementAtIndex(i).objectReferenceValue = shortcutLevels[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();

            return SavePrefab(root, PrefabPath);
        }
    }
}
