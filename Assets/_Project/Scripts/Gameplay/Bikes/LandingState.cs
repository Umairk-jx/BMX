using BMX.Core.States;

namespace BMX.Gameplay.Bikes
{
    /// <summary>Instant touchdown state: puts the bike back on the track surface.
    /// The bike moves on to the next state in the same step.</summary>
    public sealed class LandingState : IState
    {
        private readonly BikeContext _context;

        public LandingState(BikeContext context)
        {
            _context = context;
        }

        public void Enter() => _context.SetAirPose(0f, 0f);

        public void Tick(float deltaTime) { }

        public void Exit() { }
    }
}
