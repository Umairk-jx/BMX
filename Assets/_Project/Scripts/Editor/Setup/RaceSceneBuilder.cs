using BMX.Gameplay.Bikes;
using BMX.Gameplay.Cameras;
using BMX.Gameplay.Levels;
using BMX.Gameplay.Pickups;
using BMX.Gameplay.Race;
using BMX.Gameplay.Track;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// D18: builds Race.unity (systems only: light, cameras, UI, RaceInstaller) and Level_RideTest.prefab (greybox track, ramps,
    /// hazards, pads, pickups, finish, AI route, boundary + LevelRoot), links Level_RideTest.asset (prefab, environment None) and
    /// sets it as Race.unity's Test Level. Creates only what is missing (D17). Also behind "Create Ride Test Scene" (C1).
    /// </summary>
    internal static class RaceSceneBuilder
    {
        private const string ScenePath = EditorAssetUtility.SceneFolder + "/Race.unity";
        private const string LevelPrefabFolder = EditorAssetUtility.PrefabFolder + "/Levels";
        private const string LevelPrefabPath = LevelPrefabFolder + "/Level_RideTest.prefab";
        private const string LevelMeshFolder = LevelPrefabFolder + "/Meshes/Level_RideTest";
        internal const string LevelAssetPath = EditorAssetUtility.DataFolder + "/Levels/Level_RideTest.asset";
        private const string FeedbackPath = EditorAssetUtility.DataFolder + "/Pickups/PickupFeedbackSettings_Default.asset";

        [MenuItem("BMX/Setup/Create Race Scene + Level_RideTest")]
        internal static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            bool sceneExists = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null;
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            PickupFeedbackSettings feedback = LoadFeedback();

            LevelRoot levelPrefab = EditorAssetUtility.LoadPrefab<LevelRoot>(LevelPrefabPath);
            if (levelPrefab == null) levelPrefab = CreateLevelPrefab(feedback);
            LevelDefinition level = LinkLevel(levelPrefab);

            if (!sceneExists)
            {
                BuildSystems(level, feedback);
                EditorAssetUtility.EnsureFolder(EditorAssetUtility.SceneFolder);
                EditorSceneManager.SaveScene(scene, ScenePath);
            }

            EditorAssetUtility.AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        internal static PickupFeedbackSettings LoadFeedback()
        {
            var existing = AssetDatabase.LoadAssetAtPath<PickupFeedbackSettings>(FeedbackPath);
            return existing != null ? existing : GreyboxFeedbackBuilder.CreateSettings();
        }

        /// <summary>Gameplay + greybox art of the level under one LevelRoot (D19: TrackBuilder road baked next to the prefab, anchored
        /// ramps / hazards / pads / finish / pickup groups). Ramp meshes go to the level's own folder. Only runs when the prefab is missing.</summary>
        private static LevelRoot CreateLevelPrefab(PickupFeedbackSettings feedback)
        {
            var root = new GameObject("Level_RideTest");
            LevelRoot levelRoot = root.AddComponent<LevelRoot>();

            TrackPath track = GreyboxTrackBuilder.CreateWithBuilder(
                EditorAssetUtility.LoadOrCreateMaterial("M_Road", new Color(0.35f, 0.35f, 0.38f)),
                EditorAssetUtility.LoadOrCreateMaterial("M_Post", new Color(0.95f, 0.55f, 0.1f)),
                EditorAssetUtility.LoadOrCreateMaterial("M_Ground", new Color(0.45f, 0.6f, 0.35f)),
                EditorAssetUtility.LoadOrCreateMaterial("M_Ramp", new Color(0.95f, 0.85f, 0.2f)),
                root.transform, LevelMeshFolder, LevelPrefabFolder, root.name);
            GreyboxHazardBuilder.Create(track, true);
            GreyboxAIBuilder.CreateRoute(track);
            GreyboxFinishLineBuilder.Create(track, true);
            GreyboxBoundaryBuilder.Create(track);
            PickupSpawner pickups = GreyboxPickupBuilder.Create(feedback, track);
            pickups.transform.SetParent(root.transform, false);
            levelRoot.Collect();

            EditorAssetUtility.EnsureFolder(LevelPrefabFolder);
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(root, LevelPrefabPath);
            Object.DestroyImmediate(root);
            return asset.GetComponent<LevelRoot>();
        }

        /// <summary>Sets the level prefab and environment None; fills id / display name only when empty. AI entries untouched.</summary>
        private static LevelDefinition LinkLevel(LevelRoot levelPrefab)
        {
            var level = AssetDatabase.LoadAssetAtPath<LevelDefinition>(LevelAssetPath);
            if (level == null) level = GreyboxAIBuilder.CreateLevel(RideTestSceneBuilder.LoadBikeDefinition());

            var serialized = new SerializedObject(level);
            serialized.FindProperty("_levelPrefab").objectReferenceValue = levelPrefab;
            serialized.FindProperty("_environmentMode").enumValueIndex = (int)EnvironmentMode.None;
            SetIfEmpty(serialized.FindProperty("_id"), "ride_test");
            SetIfEmpty(serialized.FindProperty("_displayName"), "Ride Test");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(level);
            return level;
        }

        private static void SetIfEmpty(SerializedProperty property, string value)
        {
            if (string.IsNullOrWhiteSpace(property.stringValue)) property.stringValue = value;
        }

        /// <summary>Race systems only; track content comes from the Test Level's LevelRoot at runtime.</summary>
        private static void BuildSystems(LevelDefinition level, PickupFeedbackSettings feedback)
        {
            RideTestSceneBuilder.CreateLight();
            Bike bikeBase = RideTestSceneBuilder.LoadOrCreateBikeBase();
            BikeVisualRig model = EditorAssetUtility.LoadPrefab<BikeVisualRig>(RideTestSceneBuilder.GreyboxModelPath);
            if (model == null) model = RideTestSceneBuilder.CreateGreyboxModel();

            RiderCameraController rideCamera = RideTestSceneBuilder.CreateCameras(
                out Camera worldCamera, out IntroCameraController introCamera, out FinishCameraController finishCamera);
            RaceInstaller installer = RideTestSceneBuilder.CreateInstaller(bikeBase, model, rideCamera, introCamera, finishCamera, level);

            GreyboxHudBuilder.Create(installer, feedback, worldCamera);
            GreyboxResultsBuilder.Create(installer);
            GreyboxIntroBuilder.Create(installer);
        }
    }
}
