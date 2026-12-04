using BMX.Gameplay.Race;
using BMX.UI.Intro;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.Editor.Setup
{
    /// <summary>Builds the D12 intro canvas: full-screen tap catcher, controls card, Start button, IntroView + IntroBinder.</summary>
    internal static class GreyboxIntroBuilder
    {
        private const int UiLayer = 5;
        private const int SortingOrder = 5;
        private static readonly Vector2 ReferenceResolution = new Vector2(1080f, 1920f);
        private static readonly Vector2 Centre = new Vector2(0.5f, 0.5f);
        private static readonly Color Gold = new Color(1f, 0.85f, 0.2f);

        private static readonly string[] ControlLines =
        {
            "HOLD  —  accelerate",
            "DRAG  —  steer",
            "SWIPE UP / DOWN in air  —  stunts",
            "RIDE OVER BOOST PADS  —  nitro"
        };

        /// <summary>Needs an EventSystem in the scene (GreyboxResultsBuilder adds one).</summary>
        public static void Create(RaceInstaller race)
        {
            GameObject root = BuildLayout();
            var binder = new SerializedObject(root.GetComponent<IntroBinder>());
            binder.FindProperty("_race").objectReferenceValue = race;
            binder.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>U1: intro canvas with IntroView + IntroBinder, no scene references (_race empty).
        /// Used by <see cref="Create"/> and <see cref="IntroLayoutBuilder"/>.</summary>
        internal static GameObject BuildLayout()
        {
            var root = new GameObject("IntroCanvas", typeof(RectTransform)) { layer = UiLayer };
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;
            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();

            RectTransform panel = CreateRect("IntroPanel", root.transform, Vector2.zero, Vector2.zero);
            Stretch(panel);
            CanvasGroup group = panel.gameObject.AddComponent<CanvasGroup>();

            Button tapCatcher = CreateTapCatcher(panel);
            CreateControlsCard(panel);
            Button start = CreateStartButton(panel);

            IntroView view = root.AddComponent<IntroView>();
            var viewSerialized = new SerializedObject(view);
            viewSerialized.FindProperty("_settings").objectReferenceValue =
                EditorAssetUtility.LoadOrCreate<IntroSettings>(EditorAssetUtility.DataFolder + "/UI", "IntroSettings_Default");
            viewSerialized.FindProperty("_group").objectReferenceValue = group;
            viewSerialized.FindProperty("_startButton").objectReferenceValue = start;
            viewSerialized.FindProperty("_tapCatcher").objectReferenceValue = tapCatcher;
            viewSerialized.ApplyModifiedPropertiesWithoutUndo();

            IntroBinder binder = root.AddComponent<IntroBinder>();
            var binderSerialized = new SerializedObject(binder);
            binderSerialized.FindProperty("_view").objectReferenceValue = view;
            binderSerialized.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        private static Button CreateTapCatcher(RectTransform parent)
        {
            RectTransform rect = CreateRect("TapAnywhere", parent, Vector2.zero, Vector2.zero);
            Stretch(rect);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = new Color(0f, 0f, 0f, 0.25f);
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            return button;
        }

        private static void CreateControlsCard(RectTransform parent)
        {
            RectTransform card = CreateRect("ControlsCard", parent, new Vector2(0f, -330f), new Vector2(940f, 560f));
            Image background = card.gameObject.AddComponent<Image>();
            background.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            background.type = Image.Type.Sliced;
            background.color = new Color(0f, 0f, 0f, 0.7f);
            background.raycastTarget = false;

            CreateText("Title", card, new Vector2(0f, 200f), new Vector2(880f, 100f), 72f, Gold, "CONTROLS");
            for (int i = 0; i < ControlLines.Length; i++)
                CreateText("Line" + i, card, new Vector2(0f, 80f - i * 95f), new Vector2(880f, 90f), 46f, Color.white, ControlLines[i]);
        }

        private static Button CreateStartButton(RectTransform parent)
        {
            RectTransform rect = CreateRect("StartButton", parent, new Vector2(0f, -740f), new Vector2(560f, 170f));
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.color = new Color(0.2f, 0.75f, 0.35f);
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            CreateText("Label", rect, Vector2.zero, new Vector2(540f, 150f), 80f, Color.white, "START");
            CreateText("Hint", parent, new Vector2(0f, -870f), new Vector2(900f, 70f), 40f, new Color(1f, 1f, 1f, 0.75f), "or tap anywhere");
            return button;
        }

        private static void CreateText(string name, Transform parent, Vector2 position, Vector2 size, float fontSize, Color color, string value)
        {
            RectTransform rect = CreateRect(name, parent, position, size);
            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = fontSize;
            text.fontStyle = FontStyles.Bold;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
        }

        private static RectTransform CreateRect(string name, Transform parent, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = UiLayer };
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Centre;
            rect.anchorMax = Centre;
            rect.pivot = Centre;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
