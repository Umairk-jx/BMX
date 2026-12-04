using UnityEngine;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// D29: builds RaceIntro.prefab (D12 controls card + Start, IntroBinder; saved in place, GUID kept) for <see cref="RaceUiApplier"/>.
    /// The applier fills _race.
    /// </summary>
    internal static class IntroLayoutBuilder
    {
        internal const string PrefabPath = UiLayoutKit.ScreensFolder + "/RaceIntro.prefab";

        internal static GameObject BuildPrefab()
        {
            GameObject root = GreyboxIntroBuilder.BuildLayout();
            root.name = "RaceIntro";
            return UiLayoutKit.SavePrefab(root, PrefabPath);
        }
    }
}
