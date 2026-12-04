using System;
using System.Collections.Generic;
using BMX.App.Boot;
using BMX.App.Flow;
using BMX.Editor.UI;
using BMX.Gameplay.Levels;
using BMX.Gameplay.Race;
using BMX.UI.Loading;
using BMX.UI.Menu;
using BMX.UI.Popups;
using BMX.UI.Settings;
using BMX.UI.Upgrades;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// §4.13 / step 36c: builds Boot.unity (GameRoot + loading screen) and Menu.unity (D27 Main Screen: backdrop camera + light,
    /// MenuBackdrop, EventSystem, MainScreen prefab, PopupStackHost, MenuBinder) as separate scenes, then orders the Build Profile
    /// Boot → Menu → Race.
    /// Create-only (D17): existing scenes, prefabs and assets are never overwritten; Race.unity is never opened for writing.
    /// </summary>
    internal static class BootMenuSceneBuilder
    {
        private const string BootPath = EditorAssetUtility.SceneFolder + "/Boot.unity";
        private const string MenuPath = EditorAssetUtility.SceneFolder + "/Menu.unity";
        private const string RacePath = EditorAssetUtility.SceneFolder + "/Race.unity";
        private const string AppFolder = EditorAssetUtility.DataFolder + "/App";
        private const string LevelFolder = EditorAssetUtility.DataFolder + "/Levels";
        private const string RideTestLevelPath = LevelFolder + "/Level_RideTest.asset";
        private const string MenuBikeModelPath = EditorAssetUtility.PrefabFolder + "/Bikes/BikeModel_Greybox.prefab";
        private const string UiSpritePath = "UI/Skin/UISprite.psd";
        private const int LoadingSortOrder = 1000;
        private static readonly Vector2 ReferenceResolution = new Vector2(1080f, 1920f);

        [MenuItem("BMX/Setup/Create Boot + Menu Scenes")]
        private static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            LevelCatalog catalog = LoadOrCreateCatalog();
            AppSceneSettings settings = LoadOrCreateSettings(catalog);

            if (SceneExists(BootPath)) Debug.Log($"{nameof(BootMenuSceneBuilder)}: '{BootPath}' exists; left unchanged.");
            else BuildBoot(settings);

            if (SceneExists(MenuPath)) Debug.Log($"{nameof(BootMenuSceneBuilder)}: '{MenuPath}' exists; left unchanged.");
            else BuildMenu(catalog);

            UpdateBuildProfile();
            AssetDatabase.SaveAssets();
            ProjectAudioWiring.Apply(AudioMixerBuilder.EnsureMixer());
            EconomyDataSetup.Apply();
            ValidateSceneSplit();
            if (SceneExists(BootPath)) EditorSceneManager.OpenScene(BootPath, OpenSceneMode.Single);
        }

        [MenuItem("BMX/Setup/Validate Scene Split")]
        private static void Validate()
        {
            if (ValidateSceneSplit()) Debug.Log($"{nameof(BootMenuSceneBuilder)}: Boot / Menu / Race split is clean.");
        }

        /// <summary>Errors when Menu.unity holds race systems or Race.unity holds menu / app systems.</summary>
        internal static bool ValidateSceneSplit()
        {
            bool menuOk = CheckScene(MenuPath, typeof(RaceInstaller), typeof(LevelRoot));
            bool raceOk = CheckScene(RacePath, typeof(MenuBinder), typeof(GameRoot));
            return menuOk && raceOk;
        }

        internal static LevelCatalog LoadOrCreateCatalog()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(LevelCatalog));
            if (guids.Length > 0)
            {
                if (guids.Length > 1) Debug.LogWarning($"{nameof(BootMenuSceneBuilder)}: {guids.Length} LevelCatalogs found; using the first.");
                return AssetDatabase.LoadAssetAtPath<LevelCatalog>(AssetDatabase.GUIDToAssetPath(guids[0]));
            }

            LevelCatalog catalog = EditorAssetUtility.LoadOrCreate<LevelCatalog>(LevelFolder, nameof(LevelCatalog));
            var rideTest = AssetDatabase.LoadAssetAtPath<LevelDefinition>(RideTestLevelPath);
            var serialized = new SerializedObject(catalog);
            SerializedProperty levels = serialized.FindProperty("_levels");
            levels.arraySize = rideTest != null ? 1 : 0;
            if (rideTest != null) levels.GetArrayElementAtIndex(0).objectReferenceValue = rideTest;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        private static AppSceneSettings LoadOrCreateSettings(LevelCatalog catalog)
        {
            AppSceneSettings settings = EditorAssetUtility.LoadOrCreate<AppSceneSettings>(AppFolder, nameof(AppSceneSettings), out bool created);
            if (!created)
            {
                if (settings.Levels == null) Debug.LogWarning($"{nameof(BootMenuSceneBuilder)}: existing AppSceneSettings has no Levels catalog.", settings);
                return settings;
            }

            var serialized = new SerializedObject(settings);
            serialized.FindProperty("_levels").objectReferenceValue = catalog;
            serialized.FindProperty("_defaultLevel").objectReferenceValue = AssetDatabase.LoadAssetAtPath<LevelDefinition>(RideTestLevelPath);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
            return settings;
        }

        private static void BuildBoot(AppSceneSettings settings)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("GameRoot");
            GameRoot gameRoot = root.AddComponent<GameRoot>();
            LoadingScreenView loading = CreateLoadingScreen(root.transform);

            var serialized = new SerializedObject(gameRoot);
            serialized.FindProperty("_scenes").objectReferenceValue = settings;
            serialized.FindProperty("_loadingScreen").objectReferenceValue = loading;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorAssetUtility.EnsureFolder(EditorAssetUtility.SceneFolder);
            EditorSceneManager.SaveScene(scene, BootPath);
        }

        /// <summary>Overlay canvas under GameRoot (persists with it): black cover, "LOADING" label and a filled progress bar.</summary>
        private static LoadingScreenView CreateLoadingScreen(Transform parent)
        {
            GameObject go = NewUi("LoadingScreen", parent);
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = LoadingSortOrder;
            AddScaler(go);
            go.AddComponent<GraphicRaycaster>();
            CanvasGroup group = go.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;

            Image background = NewUi("Background", go.transform).AddComponent<Image>();
            background.color = Color.black;
            Stretch((RectTransform)background.transform);

            TextMeshProUGUI label = ViewAutoBinder.CreateText("Label", "LOADING", go.transform);
            ((RectTransform)label.transform).anchoredPosition = new Vector2(0f, 80f);

            Image back = NewUi("ProgressBack", go.transform).AddComponent<Image>();
            back.color = new Color(1f, 1f, 1f, 0.2f);
            var backRect = (RectTransform)back.transform;
            backRect.sizeDelta = new Vector2(700f, 24f);
            backRect.anchoredPosition = new Vector2(0f, -40f);

            Image fill = NewUi("ProgressFill", back.transform).AddComponent<Image>();
            fill.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(UiSpritePath);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            fill.fillAmount = 0f;
            Stretch((RectTransform)fill.transform);

            LoadingScreenView view = go.AddComponent<LoadingScreenView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_group").objectReferenceValue = group;
            serialized.FindProperty("_progressFill").objectReferenceValue = fill;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        /// <summary>
        /// Builds and saves Menu.unity: MainScreen + SettingsPopup prefabs (re)built in the Milanote layout (D28), the popup instance
        /// inactive, and MenuBinder fully wired (main screen, popups, settings popup + view, AppLinks, standalone catalog).
        /// </summary>
        internal static void BuildMenu(LevelCatalog catalog)
        {
            GameObject screenPrefab = MainScreenLayoutBuilder.BuildPrefab();
            if (screenPrefab == null) return;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            MenuBackdrop backdrop = CreateBackdrop();
            Camera previewCamera = CreatePreviewCamera();
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var screen = (GameObject)PrefabUtility.InstantiatePrefab(screenPrefab, scene);
            MainScreenView view = screen.GetComponentInChildren<MainScreenView>(true);
            if (view == null)
            {
                Debug.LogError($"{nameof(BootMenuSceneBuilder)}: '{screenPrefab.name}' has no {nameof(MainScreenView)}; Menu.unity not saved.", screenPrefab);
                return;
            }

            PopupView settingsPopup = null;
            SettingsView settingsView = null;
            GameObject popupPrefab = SettingsPopupLayoutBuilder.BuildPrefab();
            if (popupPrefab != null)
            {
                var popup = (GameObject)PrefabUtility.InstantiatePrefab(popupPrefab, scene);
                settingsPopup = popup.GetComponent<PopupView>();
                settingsView = popup.GetComponent<SettingsView>();
                popup.SetActive(false);
            }

            PopupView upgradesPopup = null;
            UpgradesView upgradesView = null;
            GameObject upgradesPrefab = UpgradesLayoutBuilder.BuildPrefab();
            if (upgradesPrefab != null)
            {
                var upgrades = (GameObject)PrefabUtility.InstantiatePrefab(upgradesPrefab, scene);
                upgradesPopup = upgrades.GetComponent<PopupView>();
                upgradesView = upgrades.GetComponent<UpgradesView>();
                var preview = new SerializedObject(upgrades.GetComponent<UpgradesBikePreview>());
                preview.FindProperty("_camera").objectReferenceValue = previewCamera;
                preview.FindProperty("_backdrop").objectReferenceValue = backdrop;
                preview.ApplyModifiedPropertiesWithoutUndo();
                upgrades.SetActive(false);
            }

            PopupStackHost popups = new GameObject("Popups").AddComponent<PopupStackHost>();
            MenuBinder binder = new GameObject("MenuBinder").AddComponent<MenuBinder>();
            var serialized = new SerializedObject(binder);
            serialized.FindProperty("_mainScreen").objectReferenceValue = view;
            serialized.FindProperty("_popups").objectReferenceValue = popups;
            serialized.FindProperty("_settingsPopup").objectReferenceValue = settingsPopup;
            serialized.FindProperty("_settingsView").objectReferenceValue = settingsView;
            serialized.FindProperty("_upgradesPopup").objectReferenceValue = upgradesPopup;
            serialized.FindProperty("_upgradesView").objectReferenceValue = upgradesView;
            serialized.FindProperty("_appLinks").objectReferenceValue = LoadOrCreateAppLinks();
            serialized.FindProperty("_standaloneCatalog").objectReferenceValue = catalog;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorAssetUtility.EnsureFolder(EditorAssetUtility.SceneFolder);
            EditorSceneManager.SaveScene(scene, MenuPath);
        }

        /// <summary>G9: Data/UI/AppLinks (created empty if missing; fill in the Privacy Policy and Contact URLs, empty = button hidden).</summary>
        private static AppLinks LoadOrCreateAppLinks()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(AppLinks));
            if (guids.Length > 0) return AssetDatabase.LoadAssetAtPath<AppLinks>(AssetDatabase.GUIDToAssetPath(guids[0]));

            AppLinks links = EditorAssetUtility.LoadOrCreate<AppLinks>(EditorAssetUtility.DataFolder + "/UI", nameof(AppLinks));
            Debug.LogWarning($"{nameof(BootMenuSceneBuilder)}: created '{AssetDatabase.GetAssetPath(links)}'; fill in the Privacy Policy and Contact URLs.", links);
            return links;
        }

        /// <summary>D27 live 3D background: own camera (no Cinemachine, UI layer excluded), a light and the menu bike model.</summary>
        private static MenuBackdrop CreateBackdrop()
        {
            var cameraGo = new GameObject("MenuCamera");
            Camera camera = cameraGo.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.09f, 0.12f);
            camera.cullingMask = ~LayerMask.GetMask("UI");
            camera.fieldOfView = 35f;
            cameraGo.transform.SetPositionAndRotation(new Vector3(0f, 1.1f, -4.5f), Quaternion.Euler(8f, 0f, 0f));
            cameraGo.AddComponent<AudioListener>();

            var lightGo = new GameObject("MenuLight");
            lightGo.AddComponent<Light>().type = LightType.Directional;
            lightGo.transform.rotation = Quaternion.Euler(45f, -30f, 0f);

            MenuBackdrop backdrop = new GameObject("MenuBackdrop").AddComponent<MenuBackdrop>();
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(MenuBikeModelPath);
            if (model == null) Debug.LogWarning($"{nameof(BootMenuSceneBuilder)}: '{MenuBikeModelPath}' not found; assign MenuBackdrop's bike model.");

            var serialized = new SerializedObject(backdrop);
            serialized.FindProperty("_bikeModel").objectReferenceValue = model;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return backdrop;
        }

        /// <summary>G6: side-view camera on the menu bike for the Upgrades preview; disabled (UpgradesBikePreview turns it on with its render texture).</summary>
        private static Camera CreatePreviewCamera()
        {
            var cameraGo = new GameObject("UpgradesPreviewCamera");
            Camera camera = cameraGo.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.09f, 0.12f, 0f);
            camera.cullingMask = ~LayerMask.GetMask("UI");
            camera.fieldOfView = 30f;
            cameraGo.transform.position = new Vector3(3.6f, 1.2f, 0.2f);
            cameraGo.transform.LookAt(new Vector3(0f, 0.55f, 0f));
            camera.enabled = false;
            return camera;
        }

        internal static void UpdateBuildProfile()
        {
            var ordered = new List<EditorBuildSettingsScene>();
            AddIfExists(ordered, BootPath);
            AddIfExists(ordered, MenuPath);
            AddIfExists(ordered, RacePath);

            EditorBuildSettingsScene[] current = EditorBuildSettings.scenes;
            for (int i = 0; i < current.Length; i++)
                if (!Contains(ordered, current[i].path)) ordered.Add(current[i]);

            EditorBuildSettings.scenes = ordered.ToArray();
        }

        private static void AddIfExists(List<EditorBuildSettingsScene> scenes, string path)
        {
            if (SceneExists(path)) scenes.Add(new EditorBuildSettingsScene(path, true));
        }

        private static bool Contains(List<EditorBuildSettingsScene> scenes, string path)
        {
            for (int i = 0; i < scenes.Count; i++)
                if (scenes[i].path == path) return true;
            return false;
        }

        private static bool CheckScene(string path, params Type[] forbidden)
        {
            if (!SceneExists(path)) return true;

            Scene scene = SceneManager.GetSceneByPath(path);
            bool opened = !scene.isLoaded;
            if (opened) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);

            bool ok = true;
            GameObject[] roots = scene.GetRootGameObjects();
            for (int t = 0; t < forbidden.Length; t++)
            {
                for (int i = 0; i < roots.Length; i++)
                {
                    Component[] found = roots[i].GetComponentsInChildren(forbidden[t], true);
                    if (found.Length == 0) continue;

                    Debug.LogError($"{nameof(BootMenuSceneBuilder)}: '{path}' must not contain {forbidden[t].Name} (on '{found[0].name}').", found[0]);
                    ok = false;
                    break;
                }
            }

            if (opened) EditorSceneManager.CloseScene(scene, true);
            return ok;
        }

        internal static bool SceneExists(string path) => AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null;

        private static void AddScaler(GameObject go)
        {
            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static GameObject NewUi(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            int uiLayer = LayerMask.NameToLayer("UI");
            if (uiLayer >= 0) go.layer = uiLayer;
            go.transform.SetParent(parent, false);
            return go;
        }
    }
}
