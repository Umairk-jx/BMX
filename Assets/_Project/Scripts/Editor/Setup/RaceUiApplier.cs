using System.Collections.Generic;
using BMX.Core.Audio;
using BMX.Gameplay.Cameras;
using BMX.Gameplay.Levels;
using BMX.Gameplay.Race;
using BMX.UI.Airtime;
using BMX.UI.Effects;
using BMX.UI.Hud;
using BMX.UI.Intro;
using BMX.UI.Pause;
using BMX.UI.Popups;
using BMX.UI.Results;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// D29 entry point for Race.unity. Rebuilds every registered race screen prefab with its layout builder (saved in place), then opens
    /// Race.unity and adds a screen instance only when no binder of that screen is in the scene (Greybox HUD / Results / Intro objects
    /// are reused, never duplicated or deleted), adds an EventSystem and a PopupStackHost if missing, and fills empty fields on
    /// RaceInstaller and the binders. Gameplay objects are never touched. Idempotent: the scene is saved only when something changed.
    /// </summary>
    internal static class RaceUiApplier
    {
        internal const string RacePath = EditorAssetUtility.SceneFolder + "/Race.unity";

        [MenuItem("BMX/Setup/Apply Race UI")]
        private static void ApplyMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Apply();
        }

        /// <summary>No prompts; leaves Race.unity open. False when Race.unity or its RaceInstaller is missing.</summary>
        internal static bool Apply()
        {
            if (!BootMenuSceneBuilder.SceneExists(RacePath))
            {
                Debug.LogError($"{nameof(RaceUiApplier)}: '{RacePath}' not found. Run BMX/Setup/Create Race Scene + Level_RideTest first.");
                return false;
            }

            // Registered race screens (G2–G5 extend these builders or add a line here). Built in an empty scene so Race.unity stays clean.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject hud = HudLayoutBuilder.BuildPrefab(RaceSceneBuilder.LoadFeedback());
            GameObject results = ResultsLayoutBuilder.BuildPrefab();
            GameObject intro = IntroLayoutBuilder.BuildPrefab();
            GameObject pause = PauseLayoutBuilder.BuildPrefab();
            AssetDatabase.SaveAssets();

            Scene scene = EditorSceneManager.OpenScene(RacePath, OpenSceneMode.Single);
            RaceInstaller installer = FindInScene<RaceInstaller>(scene);
            if (installer == null)
            {
                Debug.LogError($"{nameof(RaceUiApplier)}: Race.unity has no RaceInstaller; race UI not applied.");
                return false;
            }

            int changes = FillInstaller(installer, scene);
            changes += ReplaceLegacy<HudBinder>(scene, hud, HudLayoutBuilder.PrefabPath);
            changes += ReplaceLegacy<ResultsBinder>(scene, results, ResultsLayoutBuilder.PrefabPath);
            changes += AddIfMissing<IntroBinder>(scene, intro);
            changes += AddIfMissing<PauseBinder>(scene, pause);
            changes += AddEventSystemIfMissing(scene);
            changes += AddPopupHostIfMissing(scene);
            changes += FillBinders(scene, installer);

            if (changes == 0)
            {
                Debug.Log($"{nameof(RaceUiApplier)}: Race.unity already up to date.");
                return true;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"{nameof(RaceUiApplier)}: Race.unity updated ({changes} change(s)).");
            return true;
        }

        private static int AddIfMissing<TBinder>(Scene scene, GameObject prefab) where TBinder : Component
        {
            if (prefab == null || FindInScene<TBinder>(scene) != null) return 0;

            PrefabUtility.InstantiatePrefab(prefab, scene);
            Debug.Log($"{nameof(RaceUiApplier)}: added '{prefab.name}' to Race.unity.");
            return 1;
        }

        /// <summary>
        /// Screens reworked to the wireframe (G2 HUD): a binder that is not part of an instance of <paramref name="prefabPath"/> is a
        /// legacy Greybox screen. It is disabled and renamed, never deleted, and the prefab instance is added once. Idempotent.
        /// </summary>
        private static int ReplaceLegacy<TBinder>(Scene scene, GameObject prefab, string prefabPath) where TBinder : Component
        {
            if (prefab == null) return 0;

            int changes = 0;
            bool hasInstance = false;
            foreach (TBinder binder in AllInScene<TBinder>(scene))
            {
                if (IsInstanceOf(binder, prefabPath))
                {
                    hasInstance = true;
                    continue;
                }

                GameObject legacy = binder.gameObject;
                if (!legacy.activeSelf) continue;

                legacy.SetActive(false);
                legacy.name += " (legacy, disabled)";
                Debug.Log($"{nameof(RaceUiApplier)}: disabled legacy '{legacy.name}' (replaced by '{prefab.name}'; delete it by hand when happy).");
                changes++;
            }

            if (hasInstance) return changes;

            PrefabUtility.InstantiatePrefab(prefab, scene);
            Debug.Log($"{nameof(RaceUiApplier)}: added '{prefab.name}' to Race.unity.");
            return changes + 1;
        }

        /// <summary>True when <paramref name="component"/> sits in a scene instance of the prefab asset at <paramref name="prefabPath"/>.</summary>
        private static bool IsInstanceOf(Component component, string prefabPath)
        {
            GameObject instanceRoot = PrefabUtility.GetNearestPrefabInstanceRoot(component);
            if (instanceRoot == null) return false;

            GameObject source = PrefabUtility.GetCorrespondingObjectFromSource(instanceRoot);
            return source != null && AssetDatabase.GetAssetPath(source) == prefabPath;
        }

        private static int AddEventSystemIfMissing(Scene scene)
        {
            if (FindInScene<EventSystem>(scene) != null) return 0;

            GreyboxResultsBuilder.CreateEventSystem();
            return 1;
        }

        private static int AddPopupHostIfMissing(Scene scene)
        {
            if (FindInScene<PopupStackHost>(scene) != null) return 0;

            new GameObject("Popups").AddComponent<PopupStackHost>();
            return 1;
        }

        private static int FillInstaller(RaceInstaller installer, Scene scene)
        {
            var serialized = new SerializedObject(installer);
            int filled = RideTestSceneBuilder.FillEmptyData(serialized);
            filled += FillIfEmpty(serialized, "_testLevel", () => AssetDatabase.LoadAssetAtPath<LevelDefinition>(RaceSceneBuilder.LevelAssetPath));
            filled += FillIfEmpty(serialized, "_rideCamera", () => FindInScene<RiderCameraController>(scene));
            filled += FillIfEmpty(serialized, "_introCamera", () => FindInScene<IntroCameraController>(scene));
            filled += FillIfEmpty(serialized, "_finishCamera", () => FindInScene<FinishCameraController>(scene));
            string pitch = serialized.FindProperty("_pitchParameter").stringValue;
            filled += FillIfEmpty(serialized, "_audioMixer", () => LoadMixerExposing(pitch));
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return filled;
        }

        private static int FillBinders(Scene scene, RaceInstaller installer)
        {
            int filled = 0;
            SfxPlayer sceneSfx = FindInScene<SfxPlayer>(scene);

            foreach (HudBinder binder in AllInScene<HudBinder>(scene))
            {
                var serialized = new SerializedObject(binder);
                filled += FillIfEmpty(serialized, "_race", () => installer);
                filled += FillIfEmpty(serialized, "_view", () => binder.GetComponentInChildren<HudView>(true));
                filled += FillIfEmpty(serialized, "_coinFlyer", () => binder.GetComponentInChildren<CoinFlyer>(true));
                filled += FillIfEmpty(serialized, "_knockoutPopups", () => binder.GetComponentInChildren<KnockoutPopupView>(true));
                filled += FillIfEmpty(serialized, "_airtimeCue", () => binder.GetComponentInChildren<AirtimeCueView>(true));
                filled += FillIfEmpty(serialized, "_effectTimers", () => binder.GetComponentInChildren<EffectTimersView>(true));
                filled += FillIfEmpty(serialized, "_knockoutFeedback", GreyboxKnockoutFeedbackBuilder.CreateSettings);
                filled += FillIfEmpty(serialized, "_stuntFeedback",
                    () => EditorAssetUtility.LoadOrCreate<StuntFeedbackSettings>(EditorAssetUtility.DataFolder + "/UI", "StuntFeedbackSettings_Default"));
                filled += FillIfEmpty(serialized, "_sfx", () =>
                {
                    SfxPlayer own = binder.GetComponentInChildren<SfxPlayer>(true);
                    return own != null ? own : sceneSfx;
                });
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            foreach (ResultsBinder binder in AllInScene<ResultsBinder>(scene))
            {
                var serialized = new SerializedObject(binder);
                filled += FillIfEmpty(serialized, "_race", () => installer);
                filled += FillIfEmpty(serialized, "_resultsView", () => binder.GetComponentInChildren<ResultsView>(true));
                filled += FillIfEmpty(serialized, "_failView", () => binder.GetComponentInChildren<FailView>(true));
                filled += FillIfEmpty(serialized, "_finishBanner", () => binder.GetComponentInChildren<FinishBannerView>(true));
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            foreach (IntroBinder binder in AllInScene<IntroBinder>(scene))
            {
                var serialized = new SerializedObject(binder);
                filled += FillIfEmpty(serialized, "_race", () => installer);
                filled += FillIfEmpty(serialized, "_view", () => binder.GetComponentInChildren<IntroView>(true));
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            PopupStackHost popupHost = FindInScene<PopupStackHost>(scene);
            foreach (PauseBinder binder in AllInScene<PauseBinder>(scene))
            {
                var serialized = new SerializedObject(binder);
                filled += FillIfEmpty(serialized, "_race", () => installer);
                filled += FillIfEmpty(serialized, "_hud", () => ActiveHud(scene));
                filled += FillIfEmpty(serialized, "_popups", () => popupHost);
                filled += FillIfEmpty(serialized, "_popup", () => binder.GetComponentInChildren<PopupView>(true));
                filled += FillIfEmpty(serialized, "_view", () => binder.GetComponentInChildren<PauseView>(true));
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            Camera worldCamera = WorldCamera(installer);
            filled += FillAll<CoinFlyer>(scene, "_worldCamera", worldCamera);
            filled += FillAll<KnockoutPopupView>(scene, "_worldCamera", worldCamera);
            filled += FillAll<AirtimeCueView>(scene, "_worldCamera", worldCamera);
            return filled;
        }

        /// <summary>The HUD that runs (legacy Greybox HUDs are disabled by <see cref="ReplaceLegacy{TBinder}"/>).</summary>
        private static HudBinder ActiveHud(Scene scene)
        {
            foreach (HudBinder hud in AllInScene<HudBinder>(scene))
                if (hud.gameObject.activeInHierarchy) return hud;

            return null;
        }

        private static int FillAll<T>(Scene scene, string field, Object value) where T : Component
        {
            if (value == null) return 0;

            int filled = 0;
            foreach (T component in AllInScene<T>(scene))
            {
                var serialized = new SerializedObject(component);
                filled += FillIfEmpty(serialized, field, () => value);
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            return filled;
        }

        /// <summary>Fills <paramref name="field"/> only when it is empty; <paramref name="load"/> runs only then. Caller applies.</summary>
        private static int FillIfEmpty(SerializedObject target, string field, System.Func<Object> load)
        {
            SerializedProperty property = target.FindProperty(field);
            if (property == null || property.objectReferenceValue != null) return 0;

            Object value = load();
            if (value == null) return 0;

            property.objectReferenceValue = value;
            return 1;
        }

        /// <summary>Same camera the installer uses at runtime: the ride brain's Camera.</summary>
        private static Camera WorldCamera(RaceInstaller installer)
        {
            var rideCamera = new SerializedObject(installer).FindProperty("_rideCamera").objectReferenceValue as RiderCameraController;
            if (rideCamera == null || rideCamera.Brain == null) return null;

            return rideCamera.Brain.TryGetComponent(out Camera camera) ? camera : null;
        }

        /// <summary>BMX_Mixer, only if it already exists and exposes the installer's pitch parameter (D21); never creates it.</summary>
        private static AudioMixer LoadMixerExposing(string parameter)
        {
            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(AudioMixerBuilder.MixerPath);
            if (mixer == null || string.IsNullOrEmpty(parameter)) return null;

            return mixer.GetFloat(parameter, out _) ? mixer : null;
        }

        private static T FindInScene<T>(Scene scene) where T : Component
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                T found = roots[i].GetComponentInChildren<T>(true);
                if (found != null) return found;
            }

            return null;
        }

        private static List<T> AllInScene<T>(Scene scene) where T : Component
        {
            var found = new List<T>();
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++) found.AddRange(roots[i].GetComponentsInChildren<T>(true));
            return found;
        }
    }
}
