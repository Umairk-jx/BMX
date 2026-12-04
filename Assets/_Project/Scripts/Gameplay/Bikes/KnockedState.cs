using BMX.Core.States;

namespace BMX.Gameplay.Bikes
{
    /// <summary>AI knocked down by the player: input ignored, slides to a stop. The race respawns it after a delay.</summary>
    public sealed class KnockedState : IState
    {
        private readonly BikeContext _context;
        private readonly float _deceleration;

        public KnockedState(BikeContext context, float deceleration)
        {
            _context = context;
            _deceleration = deceleration;
        }

        public void Enter()
        {
            _context.Nitro.Cancel();
            _context.Motor.SetNitro(0f, 0f);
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
