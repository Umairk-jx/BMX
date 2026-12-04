using BMX.Editor.UI;
using BMX.UI.Layout;
using BMX.UI.Theme;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.Editor.Setup
{
    /// <summary>D28: small helpers the screen layout builders share (overlay canvas, safe area, panels, buttons, labels, toggles).</summary>
    internal static class UiLayoutKit
    {
        internal const string ScreensFolder = EditorAssetUtility.PrefabFolder + "/UI/Screens";
        internal static readonly Color PanelColor = new Color(1f, 1f, 1f, 0.94f);
        internal static readonly Color SoftColor = new Color(0.93f, 0.92f, 0.9f);
        internal static readonly Color InkColor = new Color(0.12f, 0.12f, 0.11f);
        internal static readonly Color MutedInkColor = new Color(0.33f, 0.33f, 0.31f);
        internal static readonly Color FallbackPrimary = new Color(0.85f, 0.28f, 0.06f);

        private const string UiSpritePath = "UI/Skin/UISprite.psd";
        private const string CheckmarkPath = "UI/Skin/Checkmark.psd";
        private static readonly Vector2 ReferenceResolution = new Vector2(1080f, 1920f);

        internal static UITheme FindTheme()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(UITheme));
            return guids.Length > 0 ? AssetDatabase.LoadAssetAtPath<UITheme>(AssetDatabase.GUIDToAssetPath(guids[0])) : null;
        }

        internal static GameObject CreateCanvasRoot(string name, int sortingOrder)
        {
            var root = new GameObject(name, typeof(RectTransform));
            SetUiLayer(root);
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();
            return root;
        }

        internal static RectTransform CreateSafeArea(Transform parent)
        {
            RectTransform rect = NewUi("SafeArea", parent);
            rect.gameObject.AddComponent<SafeArea>();
            Stretch(rect);
            return rect;
        }

        internal static RectTransform CreatePanel(string name, Transform parent, Color color)
        {
            RectTransform rect = NewUi(name, parent);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(UiSpritePath);
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }

        internal static Button CreateButton(
            string name, Transform parent, string label, Color color, Color labelColor, float fontSize, TMP_FontAsset font,
            out TextMeshProUGUI text)
        {
            RectTransform rect = CreatePanel(name, parent, color);
            Image image = rect.GetComponent<Image>();
            image.raycastTarget = true;
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            text = CreateLabel("Label", label, rect, fontSize, labelColor, font);
            Stretch(text.rectTransform);
            return button;
        }

        internal static TextMeshProUGUI CreateLabel(string name, string value, Transform parent, float fontSize, Color color, TMP_FontAsset font)
        {
            TextMeshProUGUI label = ViewAutoBinder.CreateText(name, value, parent);
            SetUiLayer(label.gameObject);
            label.fontSize = fontSize;
            label.color = color;
            label.raycastTarget = false;
            if (font != null) label.font = font;
            return label;
        }

        /// <summary>A row: caption on the left, a check box on the right; the whole row is the toggle's hit area.</summary>
        internal static Toggle CreateToggleRow(string name, Transform parent, string caption, Color onColor, TMP_FontAsset font)
        {
            RectTransform row = CreatePanel(name, parent, SoftColor);
            Image rowImage = row.GetComponent<Image>();
            rowImage.raycastTarget = true;

            TextMeshProUGUI label = CreateLabel("Label", caption, row, 44f, InkColor, font);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            Place(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), new Vector2(40f, 0f), new Vector2(-200f, 0f));

            RectTransform box = CreatePanel("Background", row, Color.white);
            Place(box, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-40f, 0f), new Vector2(84f, 84f));
            Image check = CreatePanel("Checkmark", box, onColor).GetComponent<Image>();
            check.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(CheckmarkPath);
            check.type = Image.Type.Simple;
            Place(check.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-12f, -12f));

            Toggle toggle = row.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = rowImage;
            toggle.graphic = check;
            toggle.isOn = true;
            return toggle;
        }

        internal static RectTransform NewUi(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            SetUiLayer(go);
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        internal static void Place(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        /// <summary>Full-width row hanging from the top of its parent at <paramref name="top"/> px.</summary>
        internal static void PlaceRow(RectTransform rect, float top, float height, float sideInset) =>
            Place(rect, new Vector2(0f, 1f), Vector2.one, new Vector2(0.5f, 1f), new Vector2(0f, -top), new Vector2(-2f * sideInset, height));

        internal static void Stretch(RectTransform rect) =>
            Place(rect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        /// <summary>Saves <paramref name="root"/> over <paramref name="path"/> (GUID kept) and destroys the temporary object.</summary>
        internal static GameObject SavePrefab(GameObject root, string path)
        {
            EditorAssetUtility.EnsureFolder(ScreensFolder);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path, out bool saved);
            Object.DestroyImmediate(root);
            if (saved) return prefab;

            Debug.LogError($"{nameof(UiLayoutKit)}: could not save '{path}'.");
            return null;
        }

        private static void SetUiLayer(GameObject go)
        {
            int uiLayer = LayerMask.NameToLayer("UI");
            if (uiLayer >= 0) go.layer = uiLayer;
        }
    }
}
