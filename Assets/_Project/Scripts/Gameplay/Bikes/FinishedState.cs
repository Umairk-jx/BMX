using BMX.Core.States;

namespace BMX.Gameplay.Bikes
{
    /// <summary>Past the finish line: input ignored, coasts straight to a stop.</summary>
    public sealed class FinishedState : IState
    {
        private readonly BikeContext _context;

        public FinishedState(BikeContext context)
        {
            _context = context;
        }

        public void Enter()
        {
            _context.Nitro.Cancel();
            _context.Motor.SetNitro(0f, 0f);
        }

        public void Tick(float deltaTime)
        {
            BikeMotor motor = _context.Motor;
            motor.Tick(false, deltaTime);

            float halfWidth = _context.Track.HalfWidthAt(_context.Distance);
            _context.Steering.Tick(0f, motor.Speed, halfWidth, deltaTime);

            _context.Advance(motor.Speed * deltaTime);
            if (_context.Distance >= _context.Track.Length) motor.Reset();
        }

        public void Exit() { }
    }
}
