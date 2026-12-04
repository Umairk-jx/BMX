using System;
using UnityEngine.InputSystem;

namespace BMX.Gameplay.Input
{
    /// <summary>Editor/desktop test input: W/Space ride, A/D or ←/→ steer, ↑/↓ act as swipe up/down.</summary>
    public sealed class KeyboardRiderInput : IRiderInput
    {
        private readonly SwipeBuffer _swipes;
        private readonly Func<bool> _isAirborne;
        private float _time;

        public KeyboardRiderInput(TouchInputSettings settings, Func<bool> isAirborne)
        {
            _swipes = new SwipeBuffer(settings.SwipeBufferTime);
            _isAirborne = isAirborne;
        }

        public bool Throttle { get; private set; }
        public float Steer { get; private set; }

        public void Tick(float time)
        {
            _time = time;
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                Throttle = false;
                Steer = 0f;
                return;
            }

            Throttle = keyboard.wKey.isPressed || keyboard.spaceKey.isPressed;

            float steer = 0f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) steer -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) steer += 1f;
            Steer = steer;

            if (keyboard.upArrowKey.wasPressedThisFrame) _swipes.Push(SwipeDirection.Up, time);
            if (keyboard.downArrowKey.wasPressedThisFrame) _swipes.Push(SwipeDirection.Down, time);
        }

        public StuntRequest ConsumeStunt() => _swipes.ConsumeStunt(_isAirborne(), _time);
    }
}
