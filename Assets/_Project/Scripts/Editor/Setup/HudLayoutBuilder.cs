using BMX.Gameplay.Pickups;
using UnityEngine;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// D29: builds RaceHud.prefab (saved in place, GUID kept) for <see cref="RaceUiApplier"/>. Greybox HUD layout for now;
    /// G2 replaces it with the Milanote Gameplay HUD. Scene references (race, world camera) are filled by the applier.
    /// </summary>
    internal static class HudLayoutBuilder
    {
        internal const string PrefabPath = UiLayoutKit.ScreensFolder + "/RaceHud.prefab";

        internal static GameObject BuildPrefab(PickupFeedbackSettings feedback)
        {
            GameObject root = GreyboxHudBuilder.BuildLayout(feedback, null);
            root.name = "RaceHud";
            return UiLayoutKit.SavePrefab(root, PrefabPath);
        }
    }
}
