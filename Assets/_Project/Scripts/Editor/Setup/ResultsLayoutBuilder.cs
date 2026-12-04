using BMX.UI.Results;
using BMX.UI.Theme;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// D29: builds RaceResults.prefab (finish banner + Level Complete + Level Fail, ResultsBinder; saved in place, GUID kept) for
    /// <see cref="RaceUiApplier"/>. G3: ResultsPanel is the wireframe Level Complete (WELL DONE, place, coin stack with shine, coin
    /// breakdown, Placement / Stunts / Knocks tiles, 2x Coins, No thanks, Home, Store, pooled confetti). Fail stays Greybox until G4.
    /// The applier fills _race.
    /// </summary>
    internal static class ResultsLayoutBuilder
    {
        internal const string PrefabPath = UiLayoutKit.ScreensFolder + "/RaceResults.prefab";

        private const string KnobPath = "UI/Skin/Knob.psd";
        private static readonly Color Dim = new Color(0f, 0f, 0f, 0.8f);
        private static readonly Color Gold = new Color(1f, 0.82f, 0.2f);
        private static readonly Color FallbackBackground = new Color(0.08f, 0.09f, 0.12f, 0.92f);

        internal static GameObject BuildPrefab()
        {
            GameObject root = GreyboxResultsBuilder.BuildLayout();
            root.name = "RaceResults";
            BuildLevelComplete(root);
            return UiLayoutKit.SavePrefab(root, PrefabPath);
        }

        private static void BuildLevelComplete(GameObject root)
        {
            UITheme theme = UiLayoutKit.FindTheme();
            var style = new Style(theme);

            Transform old = root.transform.Find("ResultsPanel");
            int siblingIndex = old != null ? old.GetSiblingIndex() : 0;
            if (old != null) Object.DestroyImmediate(old.gameObject);

            RectTransform panel = UiLayoutKit.CreatePanel("ResultsPanel", root.transform, Dim);
            panel.GetComponent<Image>().raycastTarget = true; // blocks the race behind
            UiLayoutKit.Stretch(panel);
            panel.SetSiblingIndex(siblingIndex);
            RectTransform safe = UiLayoutKit.CreateSafeArea(panel);

            TextMeshProUGUI header = Label("Header", "WELL DONE!", safe, 110f, style.Primary, style.TitleFont, 140f, 150f);
            header.fontStyle = FontStyles.Bold;
            TextMeshProUGUI title = Label("Title", "1ST PLACE!", safe, 56f, style.Text, style.TitleFont, 290f, 80f);

            RectTransform stack = CreateCoinStack(safe, style, out TextMeshProUGUI coins, out RectTransform shine);
            TextMeshProUGUI finish = BreakdownRow("FinishReward", safe, style, 640f);
            TextMeshProUGUI stunts = BreakdownRow("StuntBonus", safe, style, 700f);
            TextMeshProUGUI knockoutCoins = BreakdownRow("KnockoutCoins", safe, style, 760f);
            TextMeshProUGUI collected = BreakdownRow("CollectedCoins", safe, style, 820f);

            TextMeshProUGUI placement = Tile("PlacementTile", "PLACEMENT", safe, style, -330f);
            TextMeshProUGUI stuntCount = Tile("StuntsTile", "STUNTS", safe, style, 0f);
            TextMeshProUGUI knocks = Tile("KnocksTile", "KNOCKS", safe, style, 330f);

            Button doubleCoins = UiLayoutKit.CreateButton("DoubleCoinsButton", safe, "2X COINS (AD)", style.Primary, Color.white, 64f,
                style.TitleFont, out _);
            ApplySprite(doubleCoins, theme != null ? theme.PrimaryButton : null);
            UiLayoutKit.PlaceRow((RectTransform)doubleCoins.transform, 1230f, 170f, 190f);

            Button noThanks = UiLayoutKit.CreateButton("NoThanksButton", safe, "No thanks", Color.clear, style.Text, 52f, style.BodyFont, out _);
            UiLayoutKit.PlaceRow((RectTransform)noThanks.transform, 1430f, 110f, 300f);
            noThanks.gameObject.SetActive(false);

            Button home = BottomButton("HomeButton", "HOME", safe, style, theme, new Vector2(0f, 0f), new Vector2(60f, 80f));
            Button store = BottomButton("StoreButton", "STORE", safe, style, theme, new Vector2(1f, 0f), new Vector2(-60f, 80f));
            store.interactable = false;

            ConfettiBurst confetti = CreateConfetti(panel, style);

            var view = new SerializedObject(root.GetComponent<ResultsView>());
            Set(view, "_panel", panel.gameObject);
            Set(view, "_title", title);
            Set(view, "_position", placement);
            Set(view, "_time", null);
            Set(view, "_coins", coins);
            Set(view, "_stunts", stuntCount);
            Set(view, "_knockouts", knocks);
            Set(view, "_finishReward", finish);
            Set(view, "_stuntBonus", stunts);
            Set(view, "_knockoutCoins", knockoutCoins);
            Set(view, "_collectedCoins", collected);
            Set(view, "_restartButton", null);
            Set(view, "_nextButton", null);
            Set(view, "_menuButton", home);
            Set(view, "_doubleCoinsButton", doubleCoins);
            Set(view, "_noThanksButton", noThanks);
            Set(view, "_storeButton", store);
            Set(view, "_confetti", confetti);
            Set(view, "_coinStack", stack);
            Set(view, "_coinShine", shine);
            view.ApplyModifiedPropertiesWithoutUndo();

            panel.gameObject.SetActive(false);
        }

        /// <summary>Coin icon + amount on a fixed-size masked card; a slanted shine bar waits off-left.</summary>
        private static RectTransform CreateCoinStack(RectTransform safe, Style style, out TextMeshProUGUI amount, out RectTransform shine)
        {
            RectTransform stack = UiLayoutKit.CreatePanel("CoinStack", safe, style.Background);
            UiLayoutKit.Place(stack, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -510f),
                new Vector2(560f, 200f));
            stack.gameObject.AddComponent<RectMask2D>();

            RectTransform icon = UiLayoutKit.CreatePanel("CoinIcon", stack, Gold);
            Image iconImage = icon.GetComponent<Image>();
            iconImage.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(KnobPath);
            iconImage.type = Image.Type.Simple;
            UiLayoutKit.Place(icon, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(50f, 0f), new Vector2(140f, 140f));

            amount = UiLayoutKit.CreateLabel("Coins", "+0", stack, 96f, Gold, style.TitleFont);
            amount.fontStyle = FontStyles.Bold;
            amount.alignment = TextAlignmentOptions.MidlineLeft;
            UiLayoutKit.Place(amount.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), new Vector2(220f, 0f), new Vector2(-240f, 0f));

            shine = UiLayoutKit.CreatePanel("Shine", stack, new Color(1f, 1f, 1f, 0.35f));
            UiLayoutKit.Place(shine, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-400f, 0f),
                new Vector2(70f, 320f));
            shine.localRotation = Quaternion.Euler(0f, 0f, -20f);
            return stack;
        }

        private static TextMeshProUGUI BreakdownRow(string name, RectTransform safe, Style style, float top)
        {
            TextMeshProUGUI row = UiLayoutKit.CreateLabel(name, name.ToUpperInvariant(), safe, 40f, style.Text, style.BodyFont);
            row.alignment = TextAlignmentOptions.Center;
            UiLayoutKit.PlaceRow(row.rectTransform, top, 56f, 120f);
            return row;
        }

        /// <summary>Stat tile: caption on top, big value below. Returns the value label.</summary>
        private static TextMeshProUGUI Tile(string name, string caption, RectTransform safe, Style style, float x)
        {
            RectTransform tile = UiLayoutKit.CreatePanel(name, safe, style.Background);
            UiLayoutKit.Place(tile, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(x, -930f), new Vector2(300f, 230f));

            TextMeshProUGUI label = UiLayoutKit.CreateLabel("Caption", caption, tile, 36f, style.Secondary, style.BodyFont);
            label.alignment = TextAlignmentOptions.Center;
            UiLayoutKit.Place(label.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(0f, 60f));

            TextMeshProUGUI value = UiLayoutKit.CreateLabel("Value", "0", tile, 84f, style.Text, style.TitleFont);
            value.fontStyle = FontStyles.Bold;
            value.alignment = TextAlignmentOptions.Center;
            UiLayoutKit.Place(value.rectTransform, Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(0f, 120f));
            return value;
        }

        private static Button BottomButton(string name, string label, RectTransform safe, Style style, UITheme theme, Vector2 corner, Vector2 offset)
        {
            Button button = UiLayoutKit.CreateButton(name, safe, label, style.Background, style.Text, 52f, style.TitleFont, out _);
            ApplySprite(button, theme != null ? theme.SecondaryButton : null);
            UiLayoutKit.Place((RectTransform)button.transform, corner, corner, corner, offset, new Vector2(320f, 140f));
            return button;
        }

        /// <summary>Full-panel layer above the content with an inactive template piece; the pool is made at runtime.</summary>
        private static ConfettiBurst CreateConfetti(RectTransform panel, Style style)
        {
            RectTransform layer = UiLayoutKit.NewUi("Confetti", panel);
            UiLayoutKit.Place(layer, new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            RectTransform piece = UiLayoutKit.CreatePanel("ConfettiPiece", layer, Color.white);
            UiLayoutKit.Place(piece, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(26f, 14f));
            piece.gameObject.SetActive(false);

            ConfettiBurst confetti = layer.gameObject.AddComponent<ConfettiBurst>();
            var serialized = new SerializedObject(confetti);
            Set(serialized, "_piecePrefab", piece);
            Set(serialized, "_layer", layer);
            SerializedProperty colors = serialized.FindProperty("_colors");
            Color[] palette = { style.Primary, style.Secondary, style.Positive, style.Negative, Gold };
            colors.arraySize = palette.Length;
            for (int i = 0; i < palette.Length; i++) colors.GetArrayElementAtIndex(i).colorValue = palette[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return confetti;
        }

        private static TextMeshProUGUI Label(string name, string text, RectTransform parent, float size, Color color, TMP_FontAsset font,
            float top, float height)
        {
            TextMeshProUGUI label = UiLayoutKit.CreateLabel(name, text, parent, size, color, font);
            label.alignment = TextAlignmentOptions.Center;
            UiLayoutKit.PlaceRow(label.rectTransform, top, height, 60f);
            return label;
        }

        private static void ApplySprite(Button button, Sprite sprite)
        {
            if (sprite == null) return;

            var image = (Image)button.targetGraphic;
            image.sprite = sprite;
            image.color = Color.white;
        }

        private static void Set(SerializedObject target, string field, Object value) => target.FindProperty(field).objectReferenceValue = value;

        /// <summary>Theme colours / fonts with fallbacks when no UITheme asset exists.</summary>
        private readonly struct Style
        {
            public Style(UITheme theme)
            {
                Primary = theme != null ? theme.Primary : UiLayoutKit.FallbackPrimary;
                Secondary = theme != null ? theme.Secondary : new Color(0.15f, 0.55f, 0.95f);
                Background = theme != null ? theme.Background : FallbackBackground;
                Text = theme != null ? theme.Text : Color.white;
                Positive = theme != null ? theme.Positive : new Color(0.3f, 0.85f, 0.35f);
                Negative = theme != null ? theme.Negative : new Color(0.95f, 0.25f, 0.25f);
                TitleFont = theme != null ? theme.TitleFont : null;
                BodyFont = theme != null ? theme.BodyFont : null;
            }

            public Color Primary { get; }
            public Color Secondary { get; }
            public Color Background { get; }
            public Color Text { get; }
            public Color Positive { get; }
            public Color Negative { get; }
            public TMP_FontAsset TitleFont { get; }
            public TMP_FontAsset BodyFont { get; }
        }
    }
}
