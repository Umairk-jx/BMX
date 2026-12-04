using BMX.Gameplay.Levels;
using BMX.Gameplay.Race;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class LevelDefinitionTests
    {
        private static LevelIssues Validate(
            string id = "forest_01", string displayName = "Forest", int unlockOrder = 0, bool hasLevelPrefab = true,
            EnvironmentMode mode = EnvironmentMode.None, bool hasPrefab = false, bool hasScene = false, bool hasTheme = false) =>
            LevelValidator.Validate(id, displayName, unlockOrder, hasLevelPrefab, mode, hasPrefab, hasScene, hasTheme);

        [Test]
        public void Validate_CompleteLevel_NoIssues()
        {
            Assert.AreEqual(LevelIssues.None, Validate());
        }

        [Test]
        public void Validate_BlankIdAndName_ReportsBoth()
        {
            LevelIssues issues = Validate(id: " ", displayName: "");
            Assert.IsTrue((issues & LevelIssues.MissingId) != 0);
            Assert.IsTrue((issues & LevelIssues.MissingDisplayName) != 0);
            Assert.IsTrue(LevelValidator.HasErrors(issues));
        }

        [Test]
        public void Validate_NegativeUnlockOrder_IsError()
        {
            Assert.IsTrue(LevelValidator.HasErrors(Validate(unlockOrder: -1)));
        }

        [Test]
        public void Validate_PrefabModeWithoutPrefab_ReportsMissingEnvironmentPrefab()
        {
            Assert.AreEqual(LevelIssues.MissingEnvironmentPrefab, Validate(mode: EnvironmentMode.Prefab));
        }

        [Test]
        public void Validate_SceneModeWithoutScene_ReportsMissingEnvironmentScene()
        {
            Assert.AreEqual(LevelIssues.MissingEnvironmentScene, Validate(mode: EnvironmentMode.AdditiveScene));
        }

        [Test]
        public void Validate_ThemeOutsidePrefabMode_IsWarningOnly()
        {
            LevelIssues issues = Validate(mode: EnvironmentMode.AdditiveScene, hasScene: true, hasTheme: true);
            Assert.AreEqual(LevelIssues.ThemeIgnored, issues);
            Assert.IsFalse(LevelValidator.HasErrors(issues));
        }

        [Test]
        public void Validate_NoLevelPrefab_IsLegacyWarningOnly()
        {
            LevelIssues issues = Validate(hasLevelPrefab: false);
            Assert.AreEqual(LevelIssues.NoLevelPrefab, issues);
            Assert.IsFalse(LevelValidator.HasErrors(issues));
        }

        [Test]
        public void LevelDefinition_NewAsset_DefaultsToLegacyNoneEnvironmentAndNeedsIdentity()
        {
            var level = ScriptableObject.CreateInstance<LevelDefinition>();
            try
            {
                Assert.AreEqual(EnvironmentMode.None, level.EnvironmentMode);
                Assert.IsNull(level.LevelPrefab);
                LevelIssues issues = level.Validate();
                Assert.IsTrue((issues & LevelIssues.NoLevelPrefab) != 0);
                Assert.IsTrue((issues & LevelIssues.MissingId) != 0);
            }
            finally
            {
                Object.DestroyImmediate(level);
            }
        }

        [Test]
        public void LevelDefinition_SerializedIdentity_IsExposed()
        {
            var level = ScriptableObject.CreateInstance<LevelDefinition>();
            try
            {
                var serialized = new SerializedObject(level);
                serialized.FindProperty("_id").stringValue = "forest_01";
                serialized.FindProperty("_displayName").stringValue = "Forest";
                serialized.FindProperty("_unlockOrder").intValue = 2;
                serialized.ApplyModifiedPropertiesWithoutUndo();

                Assert.AreEqual("forest_01", level.Id);
                Assert.AreEqual("Forest", level.DisplayName);
                Assert.AreEqual(2, level.UnlockOrder);
                Assert.IsFalse(LevelValidator.HasErrors(level.Validate()));
            }
            finally
            {
                Object.DestroyImmediate(level);
            }
        }
    }
}
