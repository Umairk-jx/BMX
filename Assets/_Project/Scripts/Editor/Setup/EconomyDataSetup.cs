using BMX.App.Boot;
using BMX.Meta.Lives;
using BMX.Meta.Upgrades;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// Step 46 placeholder economy (D25 / D26): makes sure Data holds one Upgrade Branch asset per branch (steps 60 / 120 / 200 / 300 / 450
    /// coins, deltas adding up to 1) and a LivesSettings asset (3 lives, 15 min refill), and fills an empty GameRoot._upgradeBranches /
    /// _livesSettings in Boot.unity. Race rewards stay on LevelDefinition (Day 4: 100 / 60 / 40 / 20, clean stunt 10) and knockout coins
    /// on KnockoutSettings (10). Existing assets and filled fields are never changed (D17). Run by Rebuild Menu Scene and Create Boot + Menu.
    /// </summary>
    internal static class EconomyDataSetup
    {
        private const string UpgradesFolder = EditorAssetUtility.DataFolder + "/Upgrades";
        private const string MetaFolder = EditorAssetUtility.DataFolder + "/Meta";
        private const string BootPath = EditorAssetUtility.SceneFolder + "/Boot.unity";
        private static readonly int[] PlaceholderCosts = { 60, 120, 200, 300, 450 };

        [MenuItem("BMX/Setup/Economy Data")]
        private static void ApplyFromMenu()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Apply();
        }

        internal static void Apply()
        {
            UpgradeBranchDefinition[] branches =
            {
                LoadOrCreateBranch(UpgradeBranch.Tires, "Tires"),
                LoadOrCreateBranch(UpgradeBranch.Body, "Body"),
                LoadOrCreateBranch(UpgradeBranch.Nitro, "Nitro"),
            };
            LivesSettings lives = LoadOrCreateLives();
            AssetDatabase.SaveAssets();
            FillGameRoot(branches, lives);
        }

        private static UpgradeBranchDefinition LoadOrCreateBranch(UpgradeBranch branch, string displayName)
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(UpgradeBranchDefinition));
            for (int i = 0; i < guids.Length; i++)
            {
                var existing = AssetDatabase.LoadAssetAtPath<UpgradeBranchDefinition>(AssetDatabase.GUIDToAssetPath(guids[i]));
                if (existing != null && existing.Branch == branch) return existing;
            }

            UpgradeBranchDefinition asset = EditorAssetUtility.LoadOrCreate<UpgradeBranchDefinition>(UpgradesFolder, "Upgrade_" + displayName, out bool created);
            if (!created) return asset;

            var serialized = new SerializedObject(asset);
            serialized.FindProperty("_branch").enumValueIndex = (int)branch;
            serialized.FindProperty("_displayName").stringValue = displayName;
            SerializedProperty steps = serialized.FindProperty("_steps");
            steps.arraySize = PlaceholderCosts.Length;
            for (int i = 0; i < PlaceholderCosts.Length; i++)
            {
                SerializedProperty step = steps.GetArrayElementAtIndex(i);
                step.FindPropertyRelative("_cost").intValue = PlaceholderCosts[i];
                step.FindPropertyRelative("_statDelta").floatValue = 1f / PlaceholderCosts.Length;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
            Debug.Log($"{nameof(EconomyDataSetup)}: created '{AssetDatabase.GetAssetPath(asset)}' (placeholder costs).", asset);
            return asset;
        }

        /// <summary>The project's LivesSettings, or a new Data/Meta/LivesSettings with the D25 defaults.</summary>
        private static LivesSettings LoadOrCreateLives()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(LivesSettings));
            if (guids.Length > 0) return AssetDatabase.LoadAssetAtPath<LivesSettings>(AssetDatabase.GUIDToAssetPath(guids[0]));

            LivesSettings asset = EditorAssetUtility.LoadOrCreate<LivesSettings>(MetaFolder, nameof(LivesSettings));
            Debug.Log($"{nameof(EconomyDataSetup)}: created '{AssetDatabase.GetAssetPath(asset)}' (3 lives, 15 min refill).", asset);
            return asset;
        }

        private static void FillGameRoot(UpgradeBranchDefinition[] branches, LivesSettings lives)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(BootPath) == null) return;

            Scene scene = SceneManager.GetSceneByPath(BootPath);
            bool opened = !scene.isLoaded;
            if (opened) scene = EditorSceneManager.OpenScene(BootPath, OpenSceneMode.Additive);

            int filled = 0;
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                GameRoot[] gameRoots = roots[i].GetComponentsInChildren<GameRoot>(true);
                for (int g = 0; g < gameRoots.Length; g++)
                {
                    var serialized = new SerializedObject(gameRoots[g]);
                    SerializedProperty upgrades = serialized.FindProperty("_upgradeBranches");
                    if (upgrades != null && upgrades.arraySize == 0)
                    {
                        upgrades.arraySize = branches.Length;
                        for (int b = 0; b < branches.Length; b++) upgrades.GetArrayElementAtIndex(b).objectReferenceValue = branches[b];
                        filled++;
                    }

                    SerializedProperty livesProperty = serialized.FindProperty("_livesSettings");
                    if (livesProperty != null && livesProperty.objectReferenceValue == null)
                    {
                        livesProperty.objectReferenceValue = lives;
                        filled++;
                    }

                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            if (filled > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"{nameof(EconomyDataSetup)}: filled {filled} empty economy field(s) on GameRoot in '{BootPath}'.");
            }

            if (opened) EditorSceneManager.CloseScene(scene, true);
        }
    }
}
