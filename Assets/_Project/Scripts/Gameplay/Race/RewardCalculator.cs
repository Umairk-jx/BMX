using System.Collections.Generic;
using UnityEngine;

namespace BMX.Gameplay.Race
{
    /// <summary>Pure reward rules (unit-tested): finish reward by position, clean-stunt bonus, knockout and collected coins.</summary>
    public static class RewardCalculator
    {
        /// <summary>Reward for a 1-based position; 0 when the table has no entry for it.</summary>
        public static int FinishReward(IReadOnlyList<int> byPosition, int position)
        {
            if (byPosition == null || position < 1 || position > byPosition.Count) return 0;
            return Mathf.Max(0, byPosition[position - 1]);
        }

        public static RaceRewards Calculate(int position, IReadOnlyList<int> finishRewards, int cleanStuntBonus,
            int cleanStunts, int knockouts, int knockoutCoins, int runCoins)
        {
            int stunts = Mathf.Max(0, cleanStunts);
            int knockoutPart = Mathf.Clamp(knockoutCoins, 0, Mathf.Max(0, runCoins));
            return new RaceRewards(
                FinishReward(finishRewards, position),
                stunts,
                stunts * Mathf.Max(0, cleanStuntBonus),
                Mathf.Max(0, knockouts),
                knockoutPart,
                Mathf.Max(0, runCoins) - knockoutPart);
        }
    }
}
