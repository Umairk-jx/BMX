using BMX.Core.States;

namespace BMX.Gameplay.Bikes
{
    /// <summary>Bike waits on the start line (intro): no input, no movement.</summary>
    public sealed class HeldState : IState
    {
        private readonly BikeContext _context;

        public HeldState(BikeContext context)
        {
            _context = context;
        }

        public void Enter()
        {
            _context.Steering.StopLateral();
            _context.SetAirPose(0f, 0f);
        }

        public void Tick(float deltaTime) { }

        /// <summary>Drops swipes buffered during the intro so nothing fires on start.</summary>
        public void Exit() => _context.Input.ConsumeStunt();
    }
}
