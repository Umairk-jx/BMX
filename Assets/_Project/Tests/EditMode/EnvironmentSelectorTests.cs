using BMX.Gameplay.Levels;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class EnvironmentSelectorTests
    {
        [TestCase(EnvironmentMode.None, true, true, EnvironmentMode.None)]
        [TestCase(EnvironmentMode.Prefab, true, false, EnvironmentMode.Prefab)]
        [TestCase(EnvironmentMode.Prefab, false, true, EnvironmentMode.None)]
        [TestCase(EnvironmentMode.AdditiveScene, false, true, EnvironmentMode.AdditiveScene)]
        [TestCase(EnvironmentMode.AdditiveScene, true, false, EnvironmentMode.None)]
        public void Resolve_UsesRequestedModeOnlyWhenItsContentExists(
            EnvironmentMode requested, bool hasPrefab, bool hasScene, EnvironmentMode expected)
        {
            Assert.AreEqual(expected, EnvironmentSelector.Resolve(requested, hasPrefab, hasScene));
        }

        [TestCase(EnvironmentMode.Prefab, true, true)]
        [TestCase(EnvironmentMode.Prefab, false, false)]
        [TestCase(EnvironmentMode.AdditiveScene, true, false)]
        [TestCase(EnvironmentMode.None, true, false)]
        public void AppliesTheme_OnlyInPrefabModeWithTheme(EnvironmentMode resolved, bool hasTheme, bool expected)
        {
            Assert.AreEqual(expected, EnvironmentSelector.AppliesTheme(resolved, hasTheme));
        }
    }
}
