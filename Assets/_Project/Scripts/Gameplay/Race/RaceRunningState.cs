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

        private bool _resuming;

        public float Elapsed { get; private set; }

        /// <summary>D27: the next <see cref="Enter"/> continues the run (revive): no timer reset, no release, no RaceStarted.</summary>
        public void PrepareResume() => _resuming = true;

        public void Enter()
        {
            if (_resuming)
            {
                _resuming = false;
                return;
            }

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
