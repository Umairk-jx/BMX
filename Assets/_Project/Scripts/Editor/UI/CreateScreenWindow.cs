using System;
using System.Collections.Generic;
using BMX.Editor.Setup;
using BMX.UI.Layout;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace BMX.Editor.UI
{
    /// <summary>
    /// D22: BMX → UI → Create Screen…: a View type from BMX.UI + a name → Prefabs/UI/Screens/&lt;Name&gt;.prefab with an overlay
    /// Canvas (CanvasScaler 1080×1920, match 0.5), GraphicRaycaster, SafeArea panel, title, the View, then Auto-Bind + Create
    /// Missing. Never overwrites an existing prefab (D17).
    /// </summary>
    internal sealed class CreateScreenWindow : EditorWindow
    {
        private const string Folder = EditorAssetUtility.PrefabFolder + "/UI/Screens";
        private const string UiNamespace = "BMX.UI";
        private const string ViewSuffix = "View";
        private static readonly Vector2 ReferenceResolution = new Vector2(1080f, 1920f);

        private Type[] _types = new Type[0];
        private string[] _labels = new string[0];
        private int _index;
        private string _name = "";

        [MenuItem("BMX/UI/Create Screen…")]
        private static void Open()
        {
            var window = GetWindow<CreateScreenWindow>(true, "Create Screen");
            window.minSize = new Vector2(380f, 140f);
        }

        private void OnEnable()
        {
            var types = new List<Type>();
            foreach (Type type in TypeCache.GetTypesDerivedFrom<MonoBehaviour>())
            {
                if (type.IsAbstract || type.Namespace == null || !type.Namespace.StartsWith(UiNamespace, StringComparison.Ordinal)) continue;
                if (type.Name.EndsWith(ViewSuffix, StringComparison.Ordinal)) types.Add(type);
            }

            types.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
            _types = types.ToArray();
            _labels = new string[_types.Length];
            for (int i = 0; i < _types.Length; i++) _labels[i] = _types[i].Name;
            if (_types.Length > 0) _name = DefaultName(_types[0]);
        }

        private void OnGUI()
        {
            if (_types.Length == 0)
            {
                EditorGUILayout.HelpBox($"No MonoBehaviour named *{ViewSuffix} in {UiNamespace}.", MessageType.Info);
                return;
            }

            EditorGUI.BeginChangeCheck();
            _index = EditorGUILayout.Popup("View", _index, _labels);
            if (EditorGUI.EndChangeCheck()) _name = DefaultName(_types[_index]);
            _name = EditorGUILayout.TextField("Name", _name).Trim();

            string path = $"{Folder}/{_name}.prefab";
            EditorGUILayout.LabelField("Prefab", path, EditorStyles.miniLabel);

            bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(path) != null;
            if (exists) EditorGUILayout.HelpBox("A prefab with this name exists; it is never overwritten.", MessageType.Warning);

            using (new EditorGUI.DisabledScope(exists || string.IsNullOrEmpty(_name) || EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (GUILayout.Button("Create")) Create(_types[_index], _name, path);
            }
        }

        private static string DefaultName(Type viewType) =>
            viewType.Name.Substring(0, viewType.Name.Length - ViewSuffix.Length) + "Screen";

        private static void Create(Type viewType, string name, string path)
        {
            GameObject prefab = CreatePrefab(viewType, name);
            if (prefab == null) return;

            EditorGUIUtility.PingObject(prefab);
            Selection.activeObject = prefab;
        }

        /// <summary>
        /// Prefabs/UI/Screens/&lt;name&gt;.prefab for <paramref name="viewType"/> (Auto-Bind + Create Missing). Returns the existing
        /// prefab untouched when there is one (D17); null when saving failed.
        /// </summary>
        internal static GameObject CreatePrefab(Type viewType, string name)
        {
            string path = $"{Folder}/{name}.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            GameObject root = BuildScreen(viewType, name, out ViewBindReport report);
            EditorAssetUtility.EnsureFolder(Folder);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path, out bool saved);
            Object.DestroyImmediate(root);

            if (!saved)
            {
                Debug.LogError($"{nameof(CreateScreenWindow)}: could not save '{path}'.");
                return null;
            }

            report.Log($"Created screen '{path}' ({viewType.Name})", prefab);
            return prefab;
        }

        private static GameObject BuildScreen(Type viewType, string name, out ViewBindReport report)
        {
            var root = new GameObject(name, typeof(RectTransform));
            int uiLayer = LayerMask.NameToLayer("UI");
            if (uiLayer >= 0) root.layer = uiLayer;
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();

            var safeArea = new GameObject("SafeArea", typeof(RectTransform), typeof(SafeArea)) { layer = root.layer };
            var safeRect = (RectTransform)safeArea.transform;
            safeRect.SetParent(root.transform, false);
            safeRect.anchorMin = Vector2.zero;
            safeRect.anchorMax = Vector2.one;
            safeRect.offsetMin = Vector2.zero;
            safeRect.offsetMax = Vector2.zero;

            TextMeshProUGUI title = ViewAutoBinder.CreateText("Title", name, safeRect);
            title.fontSize = 72f;
            var titleRect = (RectTransform)title.transform;
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = Vector2.one;
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.sizeDelta = new Vector2(0f, 160f);
            titleRect.anchoredPosition = new Vector2(0f, -40f);

            var view = (MonoBehaviour)root.AddComponent(viewType);
            report = ViewAutoBinder.Bind(view, true, false);
            return root;
        }
    }
}
