using System;

namespace BMX.Gameplay.Race
{
    /// <summary>D27: one revive per race, only from Failed. Every fail reason is revivable; Out of time also buys extra seconds.</summary>
    public sealed class ReviveRule
    {
        private bool _used;

        public bool CanRevive(RacePhase phase) => phase == RacePhase.Failed && !_used;

        /// <summary>Consumes the race's revive. False (nothing consumed) when <see cref="CanRevive"/> is false.</summary>
        public bool TryUse(RacePhase phase)
        {
            if (!CanRevive(phase)) return false;

            _used = true;
            return true;
        }

        /// <summary>New race (Begin / restart): the revive is available again.</summary>
        public void Reset() => _used = false;

        /// <summary>Last safe track point: <paramref name="backoff"/> metres behind where the race failed, never before the start.</summary>
        public static float RespawnDistance(float failDistance, float backoff) =>
            Math.Max(0f, failDistance - Math.Max(0f, backoff));

        /// <summary>Seconds added to the time limit on revive: <paramref name="outOfTimeBonus"/> for Out of time, else 0.</summary>
        public static float TimeBonus(RaceFailReason reason, float outOfTimeBonus) =>
            reason == RaceFailReason.OutOfTime && outOfTimeBonus > 0f ? outOfTimeBonus : 0f;
    }
}
