using BMX.Core.Save;
using BMX.Gameplay.Bikes;
using BMX.Meta.Economy;
using BMX.Meta.Upgrades;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class BikeStatsCalculatorTests
    {
        private const float Tolerance = 1e-5f;

        private static readonly BikeStats Base = new BikeStats(18f, 8f, 6f, 6f, 8f, 6f, 0.5f, 0.05f, 2f, 0f);
        private static readonly BikeUpgradeGains Gains = new BikeUpgradeGains(2f, 0.1f, 1.5f);

        [Test]
        public void NoUpgrades_ReturnsBaseStats()
        {
            BikeStats stats = BikeStatsCalculator.Calculate(Base, Gains, 0f, 0f, 0f);
            Assert.AreEqual(Base.CruiseSpeed, stats.CruiseSpeed, Tolerance);
            Assert.AreEqual(Base.TireGrip, stats.TireGrip, Tolerance);
            Assert.AreEqual(Base.BumpStability, stats.BumpStability, Tolerance);
            Assert.AreEqual(Base.LandingTolerance, stats.LandingTolerance, Tolerance);
            Assert.AreEqual(Base.NitroDuration, stats.NitroDuration, Tolerance);
        }

        [Test]
        public void Tires_RaiseGripAndCruiseSpeedOnly()
        {
            BikeStats stats = BikeStatsCalculator.Calculate(Base, Gains, 0.5f, 0f, 0f);
            Assert.AreEqual(19f, stats.CruiseSpeed, Tolerance);
            Assert.AreEqual(0.5f, stats.TireGrip, Tolerance);
            Assert.AreEqual(Base.BumpStability, stats.BumpStability, Tolerance);
            Assert.AreEqual(Base.NitroDuration, stats.NitroDuration, Tolerance);
            Assert.AreEqual(Base.SteerResponse, stats.SteerResponse, Tolerance);
        }

        [Test]
        public void Body_RaisesStabilityAndLandingTolerance()
        {
            BikeStats stats = BikeStatsCalculator.Calculate(Base, Gains, 0f, 1f, 0f);
            Assert.AreEqual(1f, stats.BumpStability, Tolerance);
            Assert.AreEqual(0.15f, stats.LandingTolerance, Tolerance);
            Assert.AreEqual(Base.CruiseSpeed, stats.CruiseSpeed, Tolerance);
        }

        [Test]
        public void Nitro_RaisesBoostDuration()
        {
            BikeStats stats = BikeStatsCalculator.Calculate(Base, Gains, 0f, 0f, 1f);
            Assert.AreEqual(3.5f, stats.NitroDuration, Tolerance);
            Assert.AreEqual(Base.TireGrip, stats.TireGrip, Tolerance);
        }

        [Test]
        public void Fractions_AreClamped()
        {
            BikeStats over = BikeStatsCalculator.Calculate(Base, Gains, 3f, 3f, 3f);
            Assert.AreEqual(20f, over.CruiseSpeed, Tolerance);
            Assert.AreEqual(1f, over.TireGrip, Tolerance);
            Assert.AreEqual(3.5f, over.NitroDuration, Tolerance);

            BikeStats under = BikeStatsCalculator.Calculate(Base, Gains, -1f, -1f, -1f);
            Assert.AreEqual(Base.CruiseSpeed, under.CruiseSpeed, Tolerance);
            Assert.AreEqual(Base.BumpStability, under.BumpStability, Tolerance);
        }

        [Test]
        public void FromDefinition_UsesBoughtLevels_NullUpgradesIsBase()
        {
            var bike = ScriptableObject.CreateInstance<BikeDefinition>();
            var tires = ScriptableObject.CreateInstance<UpgradeBranchDefinition>();
            try
            {
                var serialized = new SerializedObject(tires);
                serialized.FindProperty("_branch").enumValueIndex = (int)UpgradeBranch.Tires;
                SerializedProperty steps = serialized.FindProperty("_steps");
                steps.arraySize = 2;
                steps.GetArrayElementAtIndex(0).FindPropertyRelative("_statDelta").floatValue = 0.5f;
                steps.GetArrayElementAtIndex(1).FindPropertyRelative("_statDelta").floatValue = 0.5f;
                serialized.ApplyModifiedPropertiesWithoutUndo();

                var data = new SaveData();
                var save = new InMemorySaveService();
                var upgrades = new UpgradeService(new[] { tires }, data, save, new Wallet(data, save));
                BikeStats baseStats = bike.ToStats();

                Assert.AreEqual(baseStats.CruiseSpeed, BikeStatsCalculator.Calculate(bike, null).CruiseSpeed, Tolerance);
                Assert.AreEqual(baseStats.CruiseSpeed, BikeStatsCalculator.Calculate(bike, upgrades).CruiseSpeed, Tolerance);

                Assert.IsTrue(upgrades.TryBuy(UpgradeBranch.Tires));
                BikeStats upgraded = BikeStatsCalculator.Calculate(bike, upgrades);
                Assert.AreEqual(baseStats.CruiseSpeed + bike.UpgradeGains.CruiseSpeed * 0.5f, upgraded.CruiseSpeed, Tolerance);
                Assert.AreEqual(baseStats.NitroDuration, upgraded.NitroDuration, Tolerance);
            }
            finally
            {
                Object.DestroyImmediate(tires);
                Object.DestroyImmediate(bike);
            }
        }
    }
}
