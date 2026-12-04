using BMX.Core.States;

namespace BMX.Gameplay.Race
{
    /// <summary>Releases all racers, times the run, finishes AI as they arrive and the race when the player arrives.</summary>
    public sealed class RaceRunningState : IState
    {
        private readonly RaceController _race;

        public RaceRunningState(RaceController race)
        {
            _race = race;
        }

        public float Elapsed { get; private set; }

        public void Enter()
        {
            Elapsed = 0f;
            _race.ReleaseAll();
            _race.Events.RaiseRaceStarted();
        }

        public void Tick(float deltaTime)
        {
            Elapsed += deltaTime;
            _race.ResolveContacts();
            _race.CheckBoundary();
            _race.FinishArrivedOpponents();
            if (_race.Player.Distance >= _race.FinishDistance) _race.Finish();
        }

        public void Exit() { }
    }
}
