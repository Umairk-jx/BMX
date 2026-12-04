using BMX.Core.States;

namespace BMX.Gameplay.Race
{
    /// <summary>D12 intro: every racer is held on the grid until <see cref="RaceController.RequestStart"/>. No timer.</summary>
    public sealed class RaceIntroState : IState
    {
        private readonly RaceController _race;

        public RaceIntroState(RaceController race)
        {
            _race = race;
        }

        public void Enter()
        {
            _race.HoldAll();
            _race.Events.RaiseIntroStarted();
        }

        public void Tick(float deltaTime) { }

        public void Exit() { }
    }
}
