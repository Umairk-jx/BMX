using UnityEngine;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// D29: builds RaceResults.prefab (finish banner + Level Complete + Level Fail, ResultsBinder; saved in place, GUID kept) for
    /// <see cref="RaceUiApplier"/>. Greybox layout for now; G3 / G4 replace it with the Milanote screens. The applier fills _race.
    /// </summary>
    internal static class ResultsLayoutBuilder
    {
        internal const string PrefabPath = UiLayoutKit.ScreensFolder + "/RaceResults.prefab";

        internal static GameObject BuildPrefab()
        {
            GameObject root = GreyboxResultsBuilder.BuildLayout();
            root.name = "RaceResults";
            return UiLayoutKit.SavePrefab(root, PrefabPath);
        }
    }
}
