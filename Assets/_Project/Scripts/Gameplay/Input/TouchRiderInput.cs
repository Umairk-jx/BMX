using System;
using UnityEngine;

namespace BMX.Gameplay.Input
{
    public sealed class TouchRiderInput : IRiderInput, IDisposable
    {
        private readonly GestureDetector _detector;
        private readonly SwipeBuffer _swipes;
        private readonly Func<bool> _isAirborne;

        public TouchRiderInput(GestureDetector detector, TouchInputSettings settings, Func<bool> isAirborne)
        {
            _detector = detector;
            _swipes = new SwipeBuffer(settings.SwipeBufferTime);
            _isAirborne = isAirborne;
            _detector.Swiped += OnSwiped;
        }

        public bool Throttle => _detector.IsHolding;
        public float Steer => _detector.Steer;

        public StuntRequest ConsumeStunt() => _swipes.ConsumeStunt(_isAirborne(), Time.unscaledTime);

        public void Dispose() => _detector.Swiped -= OnSwiped;

        private void OnSwiped(SwipeDirection direction) => _swipes.Push(direction, Time.unscaledTime);
    }
}
