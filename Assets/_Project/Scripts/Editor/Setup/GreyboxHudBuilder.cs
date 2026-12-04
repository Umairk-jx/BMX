using BMX.Core.Audio;
using BMX.Gameplay.Pickups;
using BMX.Gameplay.Race;
using BMX.UI.Airtime;
using BMX.UI.Effects;
using BMX.UI.Hud;
using BMX.UI.Popups;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.Editor.Setup
{
    /// <summary>Builds a portrait HUD canvas (run coins top-left, nitro bar top-right, coin fly layer, knockout popups + SFX) bound to the race installer.</summary>
    internal static class GreyboxHudBuilder
    {
        private const int UiLayer = 5;
        private const string CoinIconPath = EditorAssetUtility.PrefabFolder + "/UI/CoinIcon.prefab";
        private const string KnockoutPopupPath = EditorAssetUtility.PrefabFolder + "/UI/KnockoutPopup.prefab";
        private static readonly Vector2 ReferenceResolution = new Vector2(1080f, 1920f);
        private static readonly Vector2 Centre = new Vector2(0.5f, 0.5f);

        public static void Create(RaceInstaller race, PickupFeedbackSettings feedback, Camera worldCamera)
        {
            GameObject root = BuildLayout(feedback, worldCamera);
            var binder = new SerializedObject(root.GetComponent<HudBinder>());
            binder.FindProperty("_race").objectReferenceValue = race;
            binder.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>U1: the HUD without scene references (HudBinder._race empty, SFX as a child; <paramref name="worldCamera"/> may be null).
        /// Used by <see cref="Create"/> and <see cref="HudLayoutBuilder"/>; coin icon / knockout popup prefabs are created only when missing.</summary>
        internal static GameObject BuildLayout(PickupFeedbackSettings feedback, Camera worldCamera)
        {
            var root = new GameObject("HUD", typeof(RectTransform)) { layer = UiLayer };
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;

            TMP_Text coins = CreateCoinsText(root.transform);
            TMP_Text position = CreatePositionText(root.transform);
            Image fill = CreateNitroBar(root.transform);
            RectTransform flyLayer = CreateLayer("CoinFlyLayer", root.transform);
            RectTransform popupLayer = CreateLayer("PopupLayer", root.transform);
            KnockoutFeedbackSettings knockoutFeedback = GreyboxKnockoutFeedbackBuilder.CreateSettings();
            KnockoutPopupView popups = CreateKnockoutPopups(root, knockoutFeedback, popupLayer, worldCamera);
            AirtimeCueView airtimeCue = CreateAirtimeCue(root, popupLayer, worldCamera);
            SfxPlayer sfx = new GameObject("SFX").AddComponent<SfxPlayer>();
            sfx.transform.SetParent(root.transform, false);

            HudView view = root.AddComponent<HudView>();
            var viewSerialized = new SerializedObject(view);
            viewSerialized.FindProperty("_coinsText").objectReferenceValue = coins;
            viewSerialized.FindProperty("_positionText").objectReferenceValue = position;
            viewSerialized.FindProperty("_nitroFill").objectReferenceValue = fill.rectTransform;
            viewSerialized.FindProperty("_nitroFillGraphic").objectReferenceValue = fill;
            viewSerialized.FindProperty("_feedback").objectReferenceValue = feedback;
            CanvasGroup group = root.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            viewSerialized.FindProperty("_group").objectReferenceValue = group;
            viewSerialized.ApplyModifiedPropertiesWithoutUndo();

            CoinFlyer flyer = root.AddComponent<CoinFlyer>();
            var flyerSerialized = new SerializedObject(flyer);
            flyerSerialized.FindProperty("_settings").objectReferenceValue = feedback;
            RectTransform coinIcon = EditorAssetUtility.LoadPrefab<RectTransform>(CoinIconPath);
            flyerSerialized.FindProperty("_iconPrefab").objectReferenceValue =
                coinIcon != null ? coinIcon : GreyboxFeedbackBuilder.CreateCoinIconPrefab();
            flyerSerialized.FindProperty("_layer").objectReferenceValue = flyLayer;
            flyerSerialized.FindProperty("_target").objectReferenceValue = coins.rectTransform;
            flyerSerialized.FindProperty("_worldCamera").objectReferenceValue = worldCamera;
            flyerSerialized.ApplyModifiedPropertiesWithoutUndo();

            HudBinder binder = root.AddComponent<HudBinder>();
            var binderSerialized = new SerializedObject(binder);
            binderSerialized.FindProperty("_view").objectReferenceValue = view;
            binderSerialized.FindProperty("_coinFlyer").objectReferenceValue = flyer;
            binderSerialized.FindProperty("_knockoutPopups").objectReferenceValue = popups;
            binderSerialized.FindProperty("_knockoutFeedback").objectReferenceValue = knockoutFeedback;
            binderSerialized.FindProperty("_stuntFeedback").objectReferenceValue =
                EditorAssetUtility.LoadOrCreate<StuntFeedbackSettings>(EditorAssetUtility.DataFolder + "/UI", "StuntFeedbackSettings_Default");
            binderSerialized.FindProperty("_sfx").objectReferenceValue = sfx;
            binderSerialized.FindProperty("_airtimeCue").objectReferenceValue = airtimeCue;
            binderSerialized.FindProperty("_effectTimers").objectReferenceValue = CreateEffectTimers(root);
            binderSerialized.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        private static TMP_Text CreateCoinsText(Transform parent)
        {
            RectTransform rect = CreateRect("CoinsText", parent, new Vector2(0f, 1f), new Vector2(40f, -60f), new Vector2(420f, 100f));
            rect.pivot = new Vector2(0.15f, 0.5f);
            rect.anchoredPosition = new Vector2(40f + 420f * 0.15f, -110f);

            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = "0";
            text.fontSize = 72f;
            text.fontStyle = FontStyles.Bold;
            text.color = new Color(1f, 0.85f, 0.2f);
            text.alignment = TextAlignmentOptions.Left;
            text.raycastTarget = false;
            return text;
        }

        private static TMP_Text CreatePositionText(Transform parent)
        {
            var top = new Vector2(0.5f, 1f);
            RectTransform rect = CreateRect("PositionText", parent, top, new Vector2(0f, -110f), new Vector2(360f, 130f));
            rect.pivot = new Vector2(0.5f, 0.5f);

            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = "1/4";
            text.fontSize = 96f;
            text.fontStyle = FontStyles.Bold;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            return text;
        }

        private static Image CreateNitroBar(Transform parent)
        {
            RectTransform bar = CreateRect("NitroBar", parent, new Vector2(1f, 1f), new Vector2(-40f, -80f), new Vector2(420f, 44f));
            Image background = bar.gameObject.AddComponent<Image>();
            background.color = new Color(0f, 0f, 0f, 0.55f);
            background.raycastTarget = false;

            var fillGo = new GameObject("Fill", typeof(RectTransform)) { layer = UiLayer };
            var fillRect = (RectTransform)fillGo.transform;
            fillRect.SetParent(bar, false);
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(4f, 4f);
            fillRect.offsetMax = new Vector2(-4f, -4f);
            Image fill = fillGo.AddComponent<Image>();
            fill.color = new Color(0.2f, 0.6f, 1f);
            fill.raycastTarget = false;
            return fill;
        }

        /// <summary>Small cue (airtime text over a trick progress bar) following the rider; starts hidden.</summary>
        private static AirtimeCueView CreateAirtimeCue(GameObject root, RectTransform layer, Camera worldCamera)
        {
            RectTransform cue = CreateRect("AirtimeCue", layer, Centre, Vector2.zero, new Vector2(200f, 90f));

            RectTransform bar = CreateRect("Bar", cue, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(200f, 22f));
            Image background = bar.gameObject.AddComponent<Image>();
            background.color = new Color(0f, 0f, 0f, 0.55f);
            background.raycastTarget = false;

            var fillGo = new GameObject("Fill", typeof(RectTransform)) { layer = UiLayer };
            var fillRect = (RectTransform)fillGo.transform;
            fillRect.SetParent(bar, false);
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(0f, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            Image fill = fillGo.AddComponent<Image>();
            fill.raycastTarget = false;

            RectTransform labelRect = CreateRect("Label", cue, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(200f, 64f));
            TextMeshProUGUI label = labelRect.gameObject.AddComponent<TextMeshProUGUI>();
            label.text = "0.0s";
            label.fontSize = 52f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;

            AirtimeCueView view = root.AddComponent<AirtimeCueView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_settings").objectReferenceValue =
                EditorAssetUtility.LoadOrCreate<AirtimeCueSettings>(EditorAssetUtility.DataFolder + "/UI", "AirtimeCueSettings_Default");
            serialized.FindProperty("_cue").objectReferenceValue = cue;
            serialized.FindProperty("_layer").objectReferenceValue = layer;
            serialized.FindProperty("_label").objectReferenceValue = label;
            serialized.FindProperty("_fill").objectReferenceValue = fillRect;
            serialized.FindProperty("_fillGraphic").objectReferenceValue = fill;
            serialized.FindProperty("_worldCamera").objectReferenceValue = worldCamera;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            cue.gameObject.SetActive(false);
            return view;
        }

        /// <summary>Row of effect icons under the nitro bar (index = ActiveEffectId); hidden until an effect starts.</summary>
        private static EffectTimersView CreateEffectTimers(GameObject root)
        {
            RectTransform row = CreateRect("EffectTimers", root.transform, new Vector2(1f, 1f), new Vector2(-40f, -140f), new Vector2(420f, 110f));
            HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperRight;
            layout.spacing = 16f;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            EffectTimersView view = root.AddComponent<EffectTimersView>();
            var serialized = new SerializedObject(view);
            SerializedProperty icons = serialized.FindProperty("_icons");
            SerializedProperty fills = serialized.FindProperty("_fills");
            icons.arraySize = ActiveEffects.Count;
            fills.arraySize = ActiveEffects.Count;
            CreateEffectIcon(row, ActiveEffectId.Magnet, "M", new Color(0.95f, 0.15f, 0.2f), icons, fills);
            CreateEffectIcon(row, ActiveEffectId.ScoreMultiplier, "x2", new Color(0.7f, 0.25f, 1f), icons, fills);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        private static void CreateEffectIcon(
            RectTransform row, ActiveEffectId id, string label, Color color, SerializedProperty icons, SerializedProperty fills)
        {
            RectTransform icon = CreateRect(id.ToString(), row, new Vector2(1f, 1f), Vector2.zero, new Vector2(100f, 100f));
            Image background = icon.gameObject.AddComponent<Image>();
            background.color = color;
            background.raycastTarget = false;

            RectTransform textRect = CreateRect("Label", icon, Centre, new Vector2(0f, 8f), new Vector2(100f, 80f));
            TextMeshProUGUI text = textRect.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = label;
            text.fontSize = 48f;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;

            RectTransform bar = CreateRect("Bar", icon, new Vector2(0.5f, 0f), new Vector2(0f, 6f), new Vector2(88f, 12f));
            Image barBackground = bar.gameObject.AddComponent<Image>();
            barBackground.color = new Color(0f, 0f, 0f, 0.55f);
            barBackground.raycastTarget = false;

            var fillGo = new GameObject("Fill", typeof(RectTransform)) { layer = UiLayer };
            var fillRect = (RectTransform)fillGo.transform;
            fillRect.SetParent(bar, false);
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            Image fill = fillGo.AddComponent<Image>();
            fill.color = Color.white;
            fill.raycastTarget = false;

            icons.GetArrayElementAtIndex((int)id).objectReferenceValue = icon.gameObject;
            fills.GetArrayElementAtIndex((int)id).objectReferenceValue = fillRect;
            icon.gameObject.SetActive(false);
        }

        private static KnockoutPopupView CreateKnockoutPopups(
            GameObject root, KnockoutFeedbackSettings settings, RectTransform layer, Camera worldCamera)
        {
            KnockoutPopupView view = root.AddComponent<KnockoutPopupView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_settings").objectReferenceValue = settings;
            TMP_Text popupPrefab = EditorAssetUtility.LoadPrefab<TMP_Text>(KnockoutPopupPath);
            serialized.FindProperty("_popupPrefab").objectReferenceValue =
                popupPrefab != null ? popupPrefab : GreyboxKnockoutFeedbackBuilder.CreatePopupPrefab();
            serialized.FindProperty("_layer").objectReferenceValue = layer;
            serialized.FindProperty("_worldCamera").objectReferenceValue = worldCamera;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        private static RectTransform CreateLayer(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = UiLayer };
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = Centre;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static RectTransform CreateRect(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = UiLayer };
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }
    }
}
