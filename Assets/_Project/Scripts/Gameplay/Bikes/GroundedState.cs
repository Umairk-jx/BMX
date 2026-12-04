using BMX.Core.States;
using BMX.Gameplay.Nitro;

namespace BMX.Gameplay.Bikes
{
    public sealed class GroundedState : IState
    {
        private readonly BikeContext _context;

        public GroundedState(BikeContext context)
        {
            _context = context;
        }

        public void Enter() { }

        public void Tick(float deltaTime)
        {
            UpdateNitro();

            BikeMotor motor = _context.Motor;
            motor.Tick(_context.Input.Throttle, deltaTime);

            float halfWidth = _context.Track.HalfWidthAt(_context.Distance);
            _context.Steering.Tick(_context.Input.Steer, motor.Speed, halfWidth, deltaTime);

            _context.Advance(motor.Speed * deltaTime);
        }

        public void Exit() { }

        private void UpdateNitro()
        {
            NitroTank tank = _context.Nitro;
            NitroSettings settings = _context.NitroSettings;
            _context.Motor.SetNitro(tank.IsBoosting ? settings.BoostSpeed : 0f, settings.Acceleration);
        }
    }
}
