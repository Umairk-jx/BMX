using System.Collections.Generic;
using BMX.Gameplay.Knockout;
using BMX.Gameplay.Race;
using BMX.Meta.Lives;
using BMX.Meta.Upgrades;
using NUnit.Framework;
using UnityEditor;

namespace BMX.Tests
{
    /// <summary>
    /// Step 46: checks the placeholder economy in the project's data assets (run BMX/Setup/Economy Data first): every level pays all
    /// 4 positions (descending), the first level of every upgrade branch is affordable after one win, a full branch takes at most
    /// <see cref="MaxWinsPerBranch"/> wins, and lives refill within 30 minutes.
    /// </summary>
    public sealed class EconomyBalanceTests
    {
        private const int Racers = 4;
        private const int MaxWinsPerBranch = 12;
        private const float MaxRefillSeconds = 1800f;

        private static List<T> LoadAll<T>() where T : UnityEngine.Object
        {
            var assets = new List<T>();
            foreach (string guid in AssetDatabase.FindAssets("t:" + typeof(T).Name))
            {
                var asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
                if (asset != null) assets.Add(asset);
            }

            return assets;
        }

        private static int MinWinReward()
        {
            int min = int.MaxValue;
            foreach (LevelDefinition level in LoadAll<LevelDefinition>())
                min = System.Math.Min(min, RewardCalculator.FinishReward(level.FinishRewards, 1));
            return min == int.MaxValue ? 0 : min;
        }

        [Test]
        public void EveryLevel_PaysAllPositions_Descending()
        {
            List<LevelDefinition> levels = LoadAll<LevelDefinition>();
            Assert.IsNotEmpty(levels, "No LevelDefinition assets.");

            foreach (LevelDefinition level in levels)
            {
                Assert.GreaterOrEqual(level.FinishRewards.Count, Racers, $"{level.name}: needs a reward for each of the {Racers} positions.");
                for (int p = 1; p < Racers; p++)
                {
                    int better = RewardCalculator.FinishReward(level.FinishRewards, p);
                    int worse = RewardCalculator.FinishReward(level.FinishRewards, p + 1);
                    Assert.Greater(worse, 0, $"{level.name}: position {p + 1} pays nothing.");
                    Assert.GreaterOrEqual(better, worse, $"{level.name}: position {p} pays less than {p + 1}.");
                }

                Assert.Greater(level.CleanStuntBonus, 0, $"{level.name}: no clean-stunt bonus.");
            }
        }

        [Test]
        public void Knockouts_PayCoins()
        {
            List<KnockoutSettings> settings = LoadAll<KnockoutSettings>();
            Assert.IsNotEmpty(settings, "No KnockoutSettings asset.");
            foreach (KnockoutSettings knockout in settings) Assert.Greater(knockout.Coins, 0, $"{knockout.name}: knockouts pay nothing.");
        }

        [Test]
        public void Upgrades_FirstLevelAfterOneWin_FullBranchWithinLimit()
        {
            List<UpgradeBranchDefinition> branches = LoadAll<UpgradeBranchDefinition>();
            Assert.AreEqual(UpgradeBranchIds.Count, branches.Count, "Expected one Upgrade Branch asset per branch (BMX/Setup/Economy Data).");

            int win = MinWinReward();
            Assert.Greater(win, 0, "A 1st place must pay coins.");
            foreach (UpgradeBranchDefinition branch in branches)
            {
                Assert.Greater(branch.MaxLevel, 0, $"{branch.name}: no steps.");
                Assert.LessOrEqual(branch.GetStep(1).Cost, win, $"{branch.name}: first level costs more than one win.");

                int total = 0;
                for (int level = 1; level <= branch.MaxLevel; level++) total += branch.GetStep(level).Cost;
                Assert.LessOrEqual(total, win * MaxWinsPerBranch, $"{branch.name}: full branch costs more than {MaxWinsPerBranch} wins.");
                Assert.AreEqual(1f, branch.StatTotal(branch.MaxLevel), 0.01f, $"{branch.name}: step deltas should add up to 1.");
            }
        }

        [Test]
        public void Lives_RefillWithin30Minutes()
        {
            List<LivesSettings> settings = LoadAll<LivesSettings>();
            Assert.IsNotEmpty(settings, "No LivesSettings asset (BMX/Setup/Economy Data).");
            foreach (LivesSettings lives in settings)
            {
                Assert.GreaterOrEqual(lives.Max, 3, $"{lives.name}: fewer than 3 lives.");
                Assert.LessOrEqual(lives.RefillSeconds, MaxRefillSeconds, $"{lives.name}: refill slower than 30 minutes.");
            }
        }
    }
}
