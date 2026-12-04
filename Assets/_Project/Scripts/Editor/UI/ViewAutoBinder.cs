using System;
using System.Collections.Generic;
using System.Reflection;
using BMX.UI.Layout;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace BMX.Editor.UI
{
    /// <summary>
    /// D22: binds a View's empty [SerializeField] UI fields (Button, TMP_Text, Image, Slider, Toggle, RectTransform, CanvasGroup,
    /// other Views) to children by <see cref="ViewBindingNames"/>. Nested Views' children are skipped (they bind their own).
    /// Already-set fields are never overwritten. Create Missing adds default UGUI/TMP elements under "Generated" (inside the
    /// SafeArea when there is one). Undo-aware; never deletes anything (D17).
    /// </summary>
    public static class ViewAutoBinder
    {
        public const string GeneratedName = "Generated";
        private const string ViewSuffix = "View";
        /// <summary>Fields such as _entryPrefab reference assets, never children.</summary>
        private const string PrefabNamePart = "prefab";

        private static readonly Type[] UiTypes =
        {
            typeof(Button), typeof(TMP_Text), typeof(Image), typeof(Slider), typeof(Toggle), typeof(RectTransform), typeof(CanvasGroup)
        };

        public static bool IsView(Type type) =>
            type != null && typeof(MonoBehaviour).IsAssignableFrom(type) && type.Name.EndsWith(ViewSuffix, StringComparison.Ordinal);

        public static bool IsBindable(Type fieldType) => Array.IndexOf(UiTypes, fieldType) >= 0 || IsView(fieldType);

        public static ViewBindReport Bind(MonoBehaviour view, bool createMissing, bool recordUndo = true)
        {
            var report = new ViewBindReport();
            if (recordUndo) Undo.SetCurrentGroupName(createMissing ? "Auto-Bind + Create Missing" : "Auto-Bind");

            bool canCreate = createMissing && CanCreate(view, report);
            var candidates = new List<Transform>();
            CollectCandidates(view.transform, candidates);

            var serialized = new SerializedObject(view);
            Transform generated = null;
            List<FieldInfo> fields = SerializedFieldScanner.Fields(view.GetType(), IsBindable);
            for (int i = 0; i < fields.Count; i++)
            {
                FieldInfo field = fields[i];
                SerializedProperty property = serialized.FindProperty(field.Name);
                if (property == null || property.propertyType != SerializedPropertyType.ObjectReference) continue;
                if (property.objectReferenceValue != null)
                {
                    report.AlreadySet.Add(field.Name);
                    continue;
                }

                if (field.Name.IndexOf(PrefabNamePart, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    report.Notes.Add($"{field.Name}: prefab reference, assign it by hand.");
                    continue;
                }

                Component match = FindMatch(field, candidates);
                if (match != null)
                {
                    property.objectReferenceValue = match;
                    report.Bound.Add(field.Name);
                    continue;
                }

                if (!canCreate)
                {
                    report.Missing.Add(field.Name);
                    continue;
                }

                if (generated == null) generated = GetOrCreateGenerated(view, recordUndo);
                property.objectReferenceValue = CreateDefault(field, generated, recordUndo);
                report.Created.Add(field.Name);
            }

            if (recordUndo) serialized.ApplyModifiedProperties();
            else serialized.ApplyModifiedPropertiesWithoutUndo();
            return report;
        }

        /// <summary>Plain TMP label (also used for screen titles).</summary>
        public static TextMeshProUGUI CreateText(string name, string text, Transform parent)
        {
            GameObject go = NewUi(name, parent);
            ((RectTransform)go.transform).sizeDelta = new Vector2(600f, 100f);
            TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = 48f;
            label.alignment = TextAlignmentOptions.Center;
            return label;
        }

        private static bool CanCreate(MonoBehaviour view, ViewBindReport report)
        {
            if (!PrefabUtility.IsPartOfPrefabAsset(view)) return true;

            report.Notes.Add("Open the prefab (Prefab Mode) to create missing elements.");
            return false;
        }

        private static void CollectCandidates(Transform parent, List<Transform> candidates)
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                candidates.Add(child);
                if (!HasView(child)) CollectCandidates(child, candidates);
            }
        }

        private static bool HasView(Transform transform)
        {
            MonoBehaviour[] behaviours = transform.GetComponents<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
                if (behaviours[i] != null && IsView(behaviours[i].GetType())) return true;
            return false;
        }

        private static Component FindMatch(FieldInfo field, List<Transform> candidates)
        {
            for (int i = 0; i < candidates.Count; i++)
            {
                if (!ViewBindingNames.Matches(field.Name, candidates[i].name)) continue;

                Component component = candidates[i].GetComponent(field.FieldType);
                if (component != null) return component;
            }

            return null;
        }

        private static Transform GetOrCreateGenerated(MonoBehaviour view, bool recordUndo)
        {
            SafeArea safeArea = view.GetComponentInChildren<SafeArea>(true);
            Transform root = safeArea != null ? safeArea.transform : view.transform;
            Transform existing = root.Find(GeneratedName);
            if (existing != null) return existing;

            GameObject go = NewUi(GeneratedName, root);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = new Vector2(0f, -200f); // below a screen title
            VerticalLayoutGroup layout = go.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.spacing = 24f;
            layout.padding = new RectOffset(40, 40, 40, 40);
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            if (recordUndo) Undo.RegisterCreatedObjectUndo(go, "Create " + GeneratedName);
            return go.transform;
        }

        private static Component CreateDefault(FieldInfo field, Transform parent, bool recordUndo)
        {
            string name = ViewBindingNames.ToObjectName(field.Name);
            Type type = field.FieldType;
            GameObject go;

            if (type == typeof(Button)) go = CreateButton(name, parent);
            else if (type == typeof(TMP_Text)) go = CreateText(name, name, parent).gameObject;
            else if (type == typeof(Slider)) go = Attach(DefaultControls.CreateSlider(new DefaultControls.Resources()), name, parent);
            else if (type == typeof(Toggle)) go = CreateToggle(name, parent);
            else
            {
                go = NewUi(name, parent);
                if (type == typeof(Image)) go.AddComponent<Image>();
                else if (type != typeof(RectTransform)) go.AddComponent(type); // CanvasGroup or a View
            }

            if (recordUndo) Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            return go.GetComponent(type);
        }

        private static GameObject CreateButton(string name, Transform parent)
        {
            GameObject go = NewUi(name, parent);
            ((RectTransform)go.transform).sizeDelta = new Vector2(420f, 120f);
            Image background = go.AddComponent<Image>();
            go.AddComponent<Button>().targetGraphic = background;

            TextMeshProUGUI label = CreateText("Label", name, go.transform);
            label.color = Color.black;
            var labelRect = (RectTransform)label.transform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            return go;
        }

        /// <summary>UGUI default toggle with its legacy Text label swapped for TMP.</summary>
        private static GameObject CreateToggle(string name, Transform parent)
        {
            GameObject go = Attach(DefaultControls.CreateToggle(new DefaultControls.Resources()), name, parent);
            Transform label = go.transform.Find("Label");
            if (label == null) return go;

            Text legacy = label.GetComponent<Text>();
            if (legacy != null) Object.DestroyImmediate(legacy);
            TextMeshProUGUI text = label.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = name;
            text.fontSize = 36f;
            return go;
        }

        private static GameObject Attach(GameObject go, string name, Transform parent)
        {
            go.name = name;
            go.transform.SetParent(parent, false);
            return go;
        }

        private static GameObject NewUi(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            return go;
        }
    }
}
