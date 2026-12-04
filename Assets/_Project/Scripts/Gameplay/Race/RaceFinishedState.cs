using BMX.Core.States;

namespace BMX.Gameplay.Race
{
    /// <summary>Player crossed the finish: locks position, banks run coins + finish reward + clean-stunt bonus (D8), coasts the bike out.</summary>
    public sealed class RaceFinishedState : IState
    {
        private readonly RaceController _race;

        public RaceFinishedState(RaceController race)
        {
            _race = race;
        }

        public void Enter()
        {
            _race.Player.Finish();
            PositionTracker positions = _race.Positions;
            positions.MarkFinished(_race.Player);
            int position = positions.PositionOf(_race.Player);
            RaceRewards rewards = _race.CalculateRewards(position);
            int banked = _race.Session.Bank(rewards.FinishReward + rewards.StuntBonus);
            _race.Events.RaiseRaceFinished(new RaceResult(position, positions.Count, _race.RaceTime, banked, rewards));
        }

        public void Tick(float deltaTime) { }

        public void Exit() { }
    }
}
