using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// D28: replaces the pre-D27 Menu.unity with the Milanote Main Screen. After a confirm dialog it moves the old Menu.unity,
    /// the old menu prefabs and the legacy level-select scripts to the OS trash (recoverable), then rebuilds MainScreen.prefab and
    /// Menu.unity through <see cref="BootMenuSceneBuilder"/> (Main Screen + Settings popup, MenuBinder fully wired), then fills the empty
    /// audio fields in Boot.unity / Race.unity (<see cref="ProjectAudioWiring"/>). Nothing else is changed.
    /// </summary>
    internal static class MenuSceneRebuilder
    {
        private const string MenuPath = EditorAssetUtility.SceneFolder + "/Menu.unity";
        private const string BootPath = EditorAssetUtility.SceneFolder + "/Boot.unity";
        private const string ScreensFolder = EditorAssetUtility.PrefabFolder + "/UI/Screens";
        private const string ScriptsFolder = EditorAssetUtility.ProjectRoot + "/Scripts/UI/Menu";

        private static readonly string[] LegacyAssets =
        {
            MenuPath,
            ScreensFolder + "/MenuScreen.prefab",
            ScreensFolder + "/MainScreenScreen.prefab",
            EditorAssetUtility.PrefabFolder + "/UI/LevelEntry.prefab",
        };

        private static readonly string[] LegacyScripts =
        {
            ScriptsFolder + "/MenuView.cs",
            ScriptsFolder + "/IMenuView.cs",
            ScriptsFolder + "/LevelEntryView.cs",
            ScriptsFolder + "/MenuPresenter.cs",
            EditorAssetUtility.ProjectRoot + "/Tests/EditMode/MenuPresenterTests.cs",
        };

        [MenuItem("BMX/Setup/Rebuild Menu Scene (Milanote Main Screen)")]
        private static void Rebuild()
        {
            const string message =
                "Replaces Menu.unity, MainScreen.prefab, SettingsPopup.prefab and UpgradesScreen.prefab with the Milanote layouts, fully " +
                "wired (Settings popup, Upgrades screen + missing Upgrade Branch assets on GameRoot, AppLinks, BMX_Mixer on GameRoot in Boot.unity and the SFX group on SfxPlayers in Race.unity; empty fields only).\n\n" +
                "The old Menu.unity, the old menu prefabs (MenuScreen, MainScreenScreen, LevelEntry) and the legacy level-select scripts " +
                "go to the trash (recoverable). Nothing else in Boot.unity or Race.unity changes.";
            if (!EditorUtility.DisplayDialog("Rebuild Menu Scene", message, "Rebuild", "Cancel")) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            RebuildScenes();
        }

        /// <summary>The rebuild without prompts (U1: also run by Apply All UI). False when Menu.unity was not rebuilt.</summary>
        internal static bool RebuildScenes()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Trash(LegacyAssets);

            BootMenuSceneBuilder.BuildMenu(BootMenuSceneBuilder.LoadOrCreateCatalog());
            if (!BootMenuSceneBuilder.SceneExists(MenuPath))
            {
                Debug.LogError($"{nameof(MenuSceneRebuilder)}: Menu.unity was not rebuilt; see the errors above. Legacy scripts kept.");
                return false;
            }

            ProjectAudioWiring.Apply(AudioMixerBuilder.EnsureMixer());
            EconomyDataSetup.Apply();
            BootMenuSceneBuilder.UpdateBuildProfile();
            AssetDatabase.SaveAssets();
            BootMenuSceneBuilder.ValidateSceneSplit();
            Trash(LegacyScripts);

            if (BootMenuSceneBuilder.SceneExists(BootPath)) EditorSceneManager.OpenScene(BootPath, OpenSceneMode.Single);
            Debug.Log($"{nameof(MenuSceneRebuilder)}: Menu.unity rebuilt with the Milanote Main Screen + Settings popup. Play from Boot.unity.");
            return true;
        }

        private static void Trash(string[] paths)
        {
            for (int i = 0; i < paths.Length; i++)
            {
                if (AssetDatabase.LoadAssetAtPath<Object>(paths[i]) == null) continue;

                if (AssetDatabase.MoveAssetToTrash(paths[i])) Debug.Log($"{nameof(MenuSceneRebuilder)}: moved '{paths[i]}' to the trash.");
                else Debug.LogWarning($"{nameof(MenuSceneRebuilder)}: could not move '{paths[i]}' to the trash.");
            }
        }
    }
}
