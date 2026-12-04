using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// D29: one command for every UI entry point — Rebuild Menu Scene, then Apply Race UI, then the audio wiring again (fills the
    /// SFX output on SfxPlayers the race UI may have added). One confirm dialog; each part is idempotent. Ends on Boot.unity.
    /// </summary>
    internal static class ApplyAllUi
    {
        private const string BootPath = EditorAssetUtility.SceneFolder + "/Boot.unity";

        [MenuItem("BMX/Setup/Apply All UI")]
        private static void Apply()
        {
            const string message =
                "Rebuilds Menu.unity (Milanote Main Screen + Settings popup), applies the race UI to Race.unity (screen prefabs, " +
                "PopupStackHost, empty fields only) and wires BMX_Mixer into Boot.unity / Race.unity.\n\n" +
                "Gameplay objects and filled fields are never changed.";
            if (!EditorUtility.DisplayDialog("Apply All UI", message, "Apply", "Cancel")) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (!MenuSceneRebuilder.RebuildScenes()) return;
            bool raceApplied = RaceUiApplier.Apply();
            ProjectAudioWiring.Apply(AudioMixerBuilder.EnsureMixer());

            if (BootMenuSceneBuilder.SceneExists(BootPath)) EditorSceneManager.OpenScene(BootPath, OpenSceneMode.Single);
            Debug.Log(raceApplied
                ? $"{nameof(ApplyAllUi)}: menu + race UI applied. Play from Boot.unity."
                : $"{nameof(ApplyAllUi)}: menu UI applied; race UI skipped (see the error above).");
        }
    }
}
