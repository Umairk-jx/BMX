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

        public void Enter()
        {
            _race.Session.Forfeit();
            _race.Events.RaiseRaceFailed(Reason);
        }

        public void Tick(float deltaTime) { }

        public void Exit() { }
    }
}
