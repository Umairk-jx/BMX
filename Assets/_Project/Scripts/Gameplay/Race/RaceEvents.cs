using System;
using BMX.Gameplay.Bikes;
using BMX.Gameplay.Stunts;
using BMX.Gameplay.Track;
using UnityEngine;

namespace BMX.Gameplay.Race
{
    /// <summary>Race-wide signals for presenters. Only Gameplay raises them.</summary>
    public sealed class RaceEvents
    {
        /// <summary>The race is (re)starting: racers and session were reset. Presenters drop transient feedback.</summary>
        public event Action RaceReset;
        /// <summary>Intro began: racers held on the grid until RaceController.RequestStart().</summary>
        public event Action IntroStarted;
        public event Action RaceStarted;
        /// <summary>The player collected coins at this world position (already added to the run total).</summary>
        public event Action<Vector3, int> CoinCollected;
        public event Action<RaceResult> RaceFinished;
        public event Action<RaceFailReason> RaceFailed;
        /// <summary>The player knocked down this AI bike and earned these run coins.</summary>
        public event Action<Bike, int> Knockout;
        /// <summary>The player went off course and was put back on the track (return-to-track levels).</summary>
        public event Action ReturnedToTrack;
        /// <summary>The player started a stunt on this jump (camera reaction per stunt, D14).</summary>
        public event Action<IStunt, RampJump> StuntStarted;
        /// <summary>The player touched down after a stunt: result, score and coins awarded (0 unless Clean).</summary>
        public event Action<StuntLanding> StuntLanded;
        /// <summary>Every frame the player is airborne: remaining airtime (s), trick progress 0..1, and whether the trick
        /// can no longer finish before touchdown. Raised once with remaining = 0 on touchdown.</summary>
        public event Action<float, float, bool> AirtimeUpdated;
        /// <summary>D24 race timer: whole seconds left. Raised on Begin and once per whole second of Racing (limit on only).</summary>
        public event Action<int> TimeChanged;
        /// <summary>D27: the player was revived (Failed → Racing); the fail screen closes, cameras snap.</summary>
        public event Action Revived;

        internal void RaiseRaceReset() => RaceReset?.Invoke();
        internal void RaiseIntroStarted() => IntroStarted?.Invoke();
        internal void RaiseRaceStarted() => RaceStarted?.Invoke();
        internal void RaiseCoinCollected(Vector3 worldPosition, int coins) => CoinCollected?.Invoke(worldPosition, coins);
        internal void RaiseRaceFinished(RaceResult result) => RaceFinished?.Invoke(result);
        internal void RaiseRaceFailed(RaceFailReason reason) => RaceFailed?.Invoke(reason);
        internal void RaiseKnockout(Bike victim, int coins) => Knockout?.Invoke(victim, coins);
        internal void RaiseReturnedToTrack() => ReturnedToTrack?.Invoke();
        internal void RaiseStuntStarted(IStunt stunt, RampJump jump) => StuntStarted?.Invoke(stunt, jump);
        internal void RaiseStuntLanded(StuntLanding landing) => StuntLanded?.Invoke(landing);
        internal void RaiseAirtimeUpdated(float remaining, float stuntProgress, bool atRisk) =>
            AirtimeUpdated?.Invoke(remaining, stuntProgress, atRisk);
        internal void RaiseTimeChanged(int secondsLeft) => TimeChanged?.Invoke(secondsLeft);
        internal void RaiseRevived() => Revived?.Invoke();
    }
}
