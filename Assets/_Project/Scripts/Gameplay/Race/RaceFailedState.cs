using BMX.Core.States;

namespace BMX.Gameplay.Race
{
    /// <summary>Race lost: run coins are forfeited.</summary>
    public sealed class RaceFailedState : IState
    {
        private readonly RaceController _race;

        public RaceFailedState(RaceController race)
        {
            _race = race;
        }

        public RaceFailReason Reason { get; set; }
        /// <summary>D27: player track distance when the race failed (revive respawns behind it).</summary>
        public float Distance { get; private set; }

        public void Enter()
        {
            Distance = _race.Player.Distance;
            if (Reason == RaceFailReason.OutOfTime) _race.Player.Finish(); // coast to a stop; crash / off-track already fell
            _race.Session.Forfeit();
            _race.Events.RaiseRaceFailed(Reason);
        }

        public void Tick(float deltaTime) { }

        public void Exit() { }
    }
}
