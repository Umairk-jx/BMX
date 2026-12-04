using BMX.Core.States;

namespace BMX.Gameplay.Bikes
{
    /// <summary>Bike is down: input ignored, slides to a stop along the track. Leaving this state is up to the owner (race fail / respawn).</summary>
    public sealed class CrashedState : IState
    {
        private readonly BikeContext _context;
        private readonly float _deceleration;

        public CrashedState(BikeContext context, float deceleration)
        {
            _context = context;
            _deceleration = deceleration;
        }

        public void Enter()
        {
            _context.Steering.StopLateral();
            _context.SetAirPose(0f, 0f);
        }

        public void Tick(float deltaTime)
        {
            _context.Motor.Brake(_deceleration, deltaTime);
            _context.Advance(_context.Motor.Speed * deltaTime);
        }

        public void Exit() { }
    }
}
