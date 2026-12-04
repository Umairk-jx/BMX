using BMX.Gameplay.Pickups;
using BMX.UI.Hud;
using BMX.UI.Theme;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// D29 / G2: builds RaceHud.prefab (saved in place, GUID kept) for <see cref="RaceUiApplier"/> in the wireframe Gameplay HUD layout:
    /// top bar Pause · level progress · timer, then coins · position badge · nitro bar (+ effect timers), tutorial hint panel at the
    /// bottom. Starts from the Greybox HUD (coin flyer, popups, airtime cue, SFX kept) and wires the G2 fields on HudView.
    /// Scene references (race, world camera) are filled by the applier.
    /// </summary>
    internal static class HudLayoutBuilder
    {
        internal const string PrefabPath = UiLayoutKit.ScreensFolder + "/RaceHud.prefab";

        private const float Side = 40f;
        private const float TopBarY = -40f;
        private const float SecondRowY = -240f;
        private static readonly Color TrackColor = new Color(0f, 0f, 0f, 0.55f);
        private static readonly Color FallbackBackground = new Color(0.08f, 0.09f, 0.12f, 0.92f);

        internal static GameObject BuildPrefab(PickupFeedbackSettings feedback)
        {
            GameObject root = GreyboxHudBuilder.BuildLayout(feedback, null);
            root.name = "RaceHud";
            ApplyGameplayLayout(root);
            return UiLayoutKit.SavePrefab(root, PrefabPath);
        }

        private static void ApplyGameplayLayout(GameObject root)
        {
            UITheme theme = UiLayoutKit.FindTheme();
            Color text = theme != null ? theme.Text : Color.white;
            Color background = theme != null ? theme.Background : FallbackBackground;
            Color primary = theme != null ? theme.Primary : UiLayoutKit.FallbackPrimary;
            TMP_FontAsset titleFont = theme != null ? theme.TitleFont : null;
            TMP_FontAsset bodyFont = theme != null ? theme.BodyFont : null;

            root.AddComponent<GraphicRaycaster>();
            CanvasGroup group = root.GetComponent<CanvasGroup>();
            group.blocksRaycasts = true;
            group.interactable = true;

            RectTransform safe = UiLayoutKit.CreateSafeArea(root.transform);
            safe.SetSiblingIndex(0); // coin fly + popup layers stay on top

            Transform rootTransform = root.transform;
            MoveTo(rootTransform, "CoinsText", safe, SecondRowY);
            MoveTo(rootTransform, "NitroBar", safe, SecondRowY + 30f);
            MoveTo(rootTransform, "EffectTimers", safe, SecondRowY - 70f);
            CreatePositionBadge(rootTransform, safe, background);

            Button pause = UiLayoutKit.CreateButton("PauseButton", safe, "II", background, text, 64f, titleFont, out _);
            UiLayoutKit.Place((RectTransform)pause.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(Side, TopBarY), new Vector2(130f, 130f));

            RectTransform progressFill = CreateProgressBar(safe, primary, text, out RectTransform marker);
            GameObject timer = CreateTimer(safe, background, text, titleFont, out TextMeshProUGUI timerText);
            GameObject hint = CreateHint(safe, background, text, bodyFont, out TextMeshProUGUI hintText);

            var view = new SerializedObject(root.GetComponent<HudView>());
            view.FindProperty("_progressFill").objectReferenceValue = progressFill;
            view.FindProperty("_progressMarker").objectReferenceValue = marker;
            view.FindProperty("_timerRoot").objectReferenceValue = timer;
            view.FindProperty("_timerText").objectReferenceValue = timerText;
            view.FindProperty("_pauseButton").objectReferenceValue = pause;
            view.FindProperty("_hintPanel").objectReferenceValue = hint;
            view.FindProperty("_hintText").objectReferenceValue = hintText;
            view.FindProperty("_theme").objectReferenceValue = theme;
            view.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Greybox element → safe area, same x, new top offset.</summary>
        private static void MoveTo(Transform root, string name, Transform parent, float y)
        {
            var rect = root.Find(name) as RectTransform;
            if (rect == null)
            {
                Debug.LogError($"{nameof(HudLayoutBuilder)}: Greybox HUD has no '{name}'.");
                return;
            }

            rect.SetParent(parent, false);
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, y);
        }

        /// <summary>D13 position n/total on a badge in the middle of the second row (the label keeps its pop).</summary>
        private static void CreatePositionBadge(Transform root, RectTransform safe, Color background)
        {
            RectTransform badge = UiLayoutKit.CreatePanel("PositionBadge", safe, background);
            UiLayoutKit.Place(badge, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, SecondRowY + 70f), new Vector2(300f, 140f));

            var label = root.Find("PositionText") as RectTransform;
            if (label == null) return;

            label.SetParent(badge, false);
            UiLayoutKit.Place(label, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300f, 140f));
        }

        /// <summary>Top-centre bar: fill grows from the left, rider marker follows it, finish cap on the right.</summary>
        private static RectTransform CreateProgressBar(RectTransform safe, Color fillColor, Color markerColor, out RectTransform marker)
        {
            RectTransform bar = UiLayoutKit.CreatePanel("ProgressBar", safe, TrackColor);
            UiLayoutKit.Place(bar, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, TopBarY - 47f), new Vector2(560f, 36f));

            RectTransform fill = UiLayoutKit.CreatePanel("Fill", bar, fillColor);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(0f, 1f);
            fill.pivot = new Vector2(0f, 0.5f);
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = Vector2.zero;

            RectTransform finish = UiLayoutKit.CreatePanel("FinishCap", bar, Color.white);
            UiLayoutKit.Place(finish, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(14f, 64f));

            marker = UiLayoutKit.CreatePanel("Marker", bar, markerColor);
            UiLayoutKit.Place(marker, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(52f, 52f));
            return fill;
        }

        private static GameObject CreateTimer(RectTransform safe, Color background, Color text, TMP_FontAsset font, out TextMeshProUGUI label)
        {
            RectTransform timer = UiLayoutKit.CreatePanel("Timer", safe, background);
            UiLayoutKit.Place(timer, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-Side, TopBarY), new Vector2(220f, 110f));

            label = UiLayoutKit.CreateLabel("TimerText", "0:00", timer, 64f, text, font);
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            UiLayoutKit.Stretch(label.rectTransform);
            return timer.gameObject;
        }

        /// <summary>Tutorial hint above the thumbs; hidden until a tutorial level starts racing.</summary>
        private static GameObject CreateHint(RectTransform safe, Color background, Color text, TMP_FontAsset font, out TextMeshProUGUI label)
        {
            RectTransform panel = UiLayoutKit.CreatePanel("TutorialHint", safe, background);
            UiLayoutKit.Place(panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 380f), new Vector2(900f, 200f));

            label = UiLayoutKit.CreateLabel("HintText", "", panel, 46f, text, font);
            label.alignment = TextAlignmentOptions.Center;
            UiLayoutKit.Place(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-60f, -40f));

            panel.gameObject.SetActive(false);
            return panel.gameObject;
        }
    }
}
