using BMX.Meta.Upgrades;
using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    /// <summary>
    /// D26 / M7: base stats + upgrade levels → <see cref="BikeStats"/> (player only). A branch's upgrade fraction is the sum of its bought
    /// step deltas (<see cref="UpgradePreview.Current"/>, 1 = fully upgraded, clamped 0..1):
    /// Tires = grip toward 1 + cruise speed gain; Body = bump stability toward 1 (suspension damping / stiffness and impulses via
    /// BikeHandlingSettings, D16) + landing tolerance gain; Nitro = boost duration gain. Fraction 0 returns the base stats unchanged.
    /// </summary>
    public static class BikeStatsCalculator
    {
        /// <summary>Upgraded stats of <paramref name="definition"/>; null <paramref name="upgrades"/> = base stats.</summary>
        public static BikeStats Calculate(BikeDefinition definition, IUpgradeService upgrades)
        {
            BikeStats stats = definition.ToStats();
            if (upgrades == null) return stats;

            return Calculate(stats, definition.UpgradeGains,
                upgrades.PreviewStats(UpgradeBranch.Tires).Current,
                upgrades.PreviewStats(UpgradeBranch.Body).Current,
                upgrades.PreviewStats(UpgradeBranch.Nitro).Current);
        }

        public static BikeStats Calculate(in BikeStats stats, in BikeUpgradeGains gains, float tires, float body, float nitro)
        {
            tires = Mathf.Clamp01(tires);
            body = Mathf.Clamp01(body);
            nitro = Mathf.Clamp01(nitro);

            return new BikeStats(
                stats.CruiseSpeed + gains.CruiseSpeed * tires,
                stats.Acceleration,
                stats.CoastDeceleration,
                stats.MaxLateralSpeed,
                stats.SteerResponse,
                stats.FullSteerSpeed,
                Mathf.Lerp(stats.BumpStability, 1f, body),
                stats.LandingTolerance + gains.LandingTolerance * body,
                stats.NitroDuration + gains.NitroDuration * nitro,
                Mathf.Lerp(stats.TireGrip, 1f, tires));
        }
    }
}
