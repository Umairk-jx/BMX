using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BMX.Gameplay.Input
{
    /// <summary>
    /// Single-pointer gestures from <see cref="Pointer.current"/>: touchscreen primary touch on device,
    /// mouse in the Editor Game view, simulated touch in the Device Simulator.
    /// </summary>
    public sealed class GestureDetector
    {
        private const int SampleCount = 16;

        private readonly TouchInputSettings _settings;
        private readonly Vector2[] _samplePositions = new Vector2[SampleCount];
        private readonly float[] _sampleTimes = new float[SampleCount];

        private float _anchorX;
        private int _sampleHead;
        private int _sampleCount;

        public GestureDetector(TouchInputSettings settings)
        {
            _settings = settings;
        }

        public bool IsHolding { get; private set; }
        public float Steer { get; private set; }

        public event Action<SwipeDirection> Swiped;

        public void Tick(float time)
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.isPressed)
            {
                if (IsHolding) Release();
                return;
            }

            Vector2 position = pointer.position.ReadValue();
            if (!IsHolding)
            {
                Begin(position, time);
                return;
            }

            DetectSwipe(position, time);
            UpdateSteer(position.x);
        }

        private void Begin(Vector2 position, float time)
        {
            IsHolding = true;
            _anchorX = position.x;
            Steer = 0f;
            _sampleCount = 0;
            AddSample(position, time);
        }

        private void Release()
        {
            IsHolding = false;
            Steer = 0f;
            _sampleCount = 0;
        }

        private void UpdateSteer(float x)
        {
            float range = Mathf.Max(1f, Screen.width * _settings.SteerRange);
            float offset = x - _anchorX;

            if (offset > range)
            {
                _anchorX = x - range;
                offset = range;
            }
            else if (offset < -range)
            {
                _anchorX = x + range;
                offset = -range;
            }

            float raw = offset / range;
            float magnitude = Mathf.Abs(raw);
            float deadZone = _settings.SteerDeadZone;
            Steer = magnitude <= deadZone ? 0f : Mathf.Sign(raw) * (magnitude - deadZone) / (1f - deadZone);
        }

        private void DetectSwipe(Vector2 position, float time)
        {
            AddSample(position, time);
            float minDistance = Screen.height * _settings.SwipeMinDistance;

            for (int i = 1; i < _sampleCount; i++)
            {
                int index = (_sampleHead - i + SampleCount) % SampleCount;
                if (time - _sampleTimes[index] > _settings.SwipeMaxTime) return;

                Vector2 delta = position - _samplePositions[index];
                float vertical = Mathf.Abs(delta.y);
                if (vertical < minDistance || vertical <= Mathf.Abs(delta.x)) continue;

                _sampleCount = 0;
                Swiped?.Invoke(delta.y > 0f ? SwipeDirection.Up : SwipeDirection.Down);
                return;
            }
        }

        private void AddSample(Vector2 position, float time)
        {
            _sampleHead = (_sampleHead + 1) % SampleCount;
            _samplePositions[_sampleHead] = position;
            _sampleTimes[_sampleHead] = time;
            if (_sampleCount < SampleCount) _sampleCount++;
        }
    }
}
