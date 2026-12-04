using BMX.Gameplay.Race;
using BMX.UI.Results;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace BMX.Editor.Setup
{
    /// <summary>Builds the finish banner + Results + Fail canvas (dimmed panels, stat lines, Restart button), an EventSystem and the ResultsBinder.</summary>
    internal static class GreyboxResultsBuilder
    {
        private const int UiLayer = 5;
        private const int SortingOrder = 10;
        private static readonly Vector2 ReferenceResolution = new Vector2(1080f, 1920f);
        private static readonly Vector2 Centre = new Vector2(0.5f, 0.5f);
        private static readonly Color Dim = new Color(0f, 0f, 0f, 0.75f);
        private static readonly Color Gold = new Color(1f, 0.85f, 0.2f);
        private static readonly Color FailRed = new Color(1f, 0.3f, 0.25f);

        public static void Create(RaceInstaller race)
        {
            CreateEventSystem();
            GameObject root = BuildLayout();
            var binder = new SerializedObject(root.GetComponent<ResultsBinder>());
            binder.FindProperty("_race").objectReferenceValue = race;
            binder.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>U1: banner + Results + Fail canvas with its ResultsBinder, no scene references (_race empty, no EventSystem).
        /// Used by <see cref="Create"/> and <see cref="ResultsLayoutBuilder"/>.</summary>
        internal static GameObject BuildLayout()
        {
            var root = new GameObject("ResultsCanvas", typeof(RectTransform)) { layer = UiLayer };
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;
            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();

            ResultsView results = CreateResultsView(root);
            FailView fail = CreateFailView(root);
            FinishBannerView banner = CreateFinishBanner(root);

            ResultsBinder binder = root.AddComponent<ResultsBinder>();
            var serialized = new SerializedObject(binder);
            serialized.FindProperty("_resultsView").objectReferenceValue = results;
            serialized.FindProperty("_failView").objectReferenceValue = fail;
            serialized.FindProperty("_finishBanner").objectReferenceValue = banner;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        internal static void CreateEventSystem()
        {
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            go.transform.SetAsLastSibling();
        }

        private static ResultsView CreateResultsView(GameObject root)
        {
            RectTransform panel = CreatePanel("ResultsPanel", root.transform);
            TMP_Text title = CreateText("Title", panel, 520f, 120f, Gold);
            TMP_Text position = CreateText("Position", panel, 280f, 70f, Color.white);
            TMP_Text time = CreateText("Time", panel, 170f, 70f, Color.white);
            TMP_Text coins = CreateText("Coins", panel, 60f, 70f, Gold);
            TMP_Text stunts = CreateText("Stunts", panel, -50f, 70f, Color.white);
            TMP_Text knockouts = CreateText("Knockouts", panel, -160f, 70f, Color.white);
            Button restart = CreateButton(panel, -460f);

            ResultsView view = root.AddComponent<ResultsView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_panel").objectReferenceValue = panel.gameObject;
            serialized.FindProperty("_title").objectReferenceValue = title;
            serialized.FindProperty("_position").objectReferenceValue = position;
            serialized.FindProperty("_time").objectReferenceValue = time;
            serialized.FindProperty("_coins").objectReferenceValue = coins;
            serialized.FindProperty("_stunts").objectReferenceValue = stunts;
            serialized.FindProperty("_knockouts").objectReferenceValue = knockouts;
            serialized.FindProperty("_restartButton").objectReferenceValue = restart;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            panel.gameObject.SetActive(false);
            return view;
        }

        private static FailView CreateFailView(GameObject root)
        {
            RectTransform panel = CreatePanel("FailPanel", root.transform);
            TMP_Text reason = CreateText("Reason", panel, 480f, 130f, FailRed);
            TMP_Text coinsLost = CreateText("CoinsLost", panel, 200f, 70f, Gold);
            TMP_Text stunts = CreateText("Stunts", panel, 90f, 70f, Color.white);
            TMP_Text knockouts = CreateText("Knockouts", panel, -20f, 70f, Color.white);
            Button restart = CreateButton(panel, -460f);

            FailView view = root.AddComponent<FailView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_panel").objectReferenceValue = panel.gameObject;
            serialized.FindProperty("_reason").objectReferenceValue = reason;
            serialized.FindProperty("_coinsLost").objectReferenceValue = coinsLost;
            serialized.FindProperty("_stunts").objectReferenceValue = stunts;
            serialized.FindProperty("_knockouts").objectReferenceValue = knockouts;
            serialized.FindProperty("_restartButton").objectReferenceValue = restart;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            panel.gameObject.SetActive(false);
            return view;
        }

        private static FinishBannerView CreateFinishBanner(GameObject root)
        {
            RectTransform banner = CreateRect("FinishBanner", root.transform);
            banner.anchoredPosition = new Vector2(0f, 380f);
            banner.sizeDelta = new Vector2(1000f, 420f);
            CanvasGroup group = banner.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;

            TMP_Text title = CreateText("Title", banner, 70f, 190f, Gold);
            title.text = "FINISH!";
            TMP_Text position = CreateText("Position", banner, -110f, 130f, Color.white);

            FinishBannerView view = banner.gameObject.AddComponent<FinishBannerView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_settings").objectReferenceValue =
                EditorAssetUtility.LoadOrCreate<FinishBannerSettings>(EditorAssetUtility.DataFolder + "/UI", "FinishBannerSettings_Default");
            serialized.FindProperty("_group").objectReferenceValue = group;
            serialized.FindProperty("_title").objectReferenceValue = title;
            serialized.FindProperty("_position").objectReferenceValue = position;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        private static RectTransform CreatePanel(string name, Transform parent)
        {
            RectTransform rect = CreateRect(name, parent);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image background = rect.gameObject.AddComponent<Image>();
            background.color = Dim;
            return rect;
        }

        private static TMP_Text CreateText(string name, Transform parent, float y, float size, Color color)
        {
            RectTransform rect = CreateRect(name, parent);
            rect.anchoredPosition = new Vector2(0f, y);
            rect.sizeDelta = new Vector2(960f, size * 1.4f);

            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = name.ToUpperInvariant();
            text.fontSize = size;
            text.fontStyle = FontStyles.Bold;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            return text;
        }

        private static Button CreateButton(Transform parent, float y)
        {
            RectTransform rect = CreateRect("RestartButton", parent);
            rect.anchoredPosition = new Vector2(0f, y);
            rect.sizeDelta = new Vector2(560f, 160f);

            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.color = new Color(0.2f, 0.75f, 0.35f);
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            TMP_Text label = CreateText("Label", rect, 0f, 72f, Color.white);
            label.text = "RESTART";
            return button;
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = UiLayer };
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Centre;
            rect.anchorMax = Centre;
            rect.pivot = Centre;
            return rect;
        }
    }
}
