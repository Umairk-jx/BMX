using System;
using BMX.Core.States;
using BMX.Gameplay.Input;
using BMX.Gameplay.Stunts;
using BMX.Gameplay.Track;
using UnityEngine;

namespace BMX.Gameplay.Bikes
{
    /// <summary>Follows a planned <see cref="RampJump"/>. Steering is off; forward speed is held at the jump speed.</summary>
    public sealed class AirborneState : IState
    {
        private readonly BikeContext _context;
        private readonly Action _onTouchdown;

        private RampJump _jump;
        private float _startDistance;

        public AirborneState(BikeContext context, Action onTouchdown)
        {
            _context = context;
            _onTouchdown = onTouchdown;
        }

        public RampJump Jump => _jump;
        public float DistanceIntoJump => _context.Distance - _startDistance;
        /// <summary>Seconds until touchdown at the held jump speed.</summary>
        public float RemainingTime =>
            _jump.Speed > 0f ? Mathf.Max(0f, (_jump.TotalLength - DistanceIntoJump) / _jump.Speed) : 0f;

        public void Prepare(RampJump jump)
        {
            _jump = jump;
            _startDistance = _context.Distance;
        }

        public void Enter()
        {
            _context.Steering.StopLateral();
            _context.Input.ConsumeStunt();
            _context.Stunts.BeginJump();
        }

        public void Tick(float deltaTime)
        {
            StuntController stunts = _context.Stunts;
            stunts.Tick(deltaTime);
            StuntRequest request = _context.Input.ConsumeStunt();
            if (request != StuntRequest.None) stunts.TryStart((StuntId)request);

            _context.Advance(_jump.Speed * deltaTime);
            float distance = DistanceIntoJump;

            if (distance >= _jump.TotalLength || _context.Distance >= _context.Track.Length)
            {
                _onTouchdown();
                return;
            }

            float pitch = -Mathf.Atan(_jump.SlopeAt(distance)) * Mathf.Rad2Deg;
            _context.SetAirPose(_jump.HeightAt(distance), pitch);
        }

        public void Exit() { }
    }
}
