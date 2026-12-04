using UnityEngine;

namespace BMX.Gameplay.Input
{
    [CreateAssetMenu(menuName = "BMX/Input/Touch Input Settings", fileName = "TouchInputSettings")]
    public sealed class TouchInputSettings : ScriptableObject
    {
        [Header("Steer")]
        [SerializeField, Range(0.02f, 0.5f), Tooltip("Horizontal drag (fraction of screen width) for full steer.")]
        private float _steerRange = 0.15f;
        [SerializeField, Range(0f, 0.9f), Tooltip("Steer values below this are treated as 0.")]
        private float _steerDeadZone = 0.08f;

        [Header("Swipe")]
        [SerializeField, Range(0.01f, 0.5f), Tooltip("Vertical travel (fraction of screen height) that counts as a swipe.")]
        private float _swipeMinDistance = 0.08f;
        [SerializeField, Range(0.05f, 0.25f), Tooltip("Max time (s) for that travel. Keep ≤ 0.25 s (sample buffer covers ~16 frames).")]
        private float _swipeMaxTime = 0.2f;
        [SerializeField, Range(0f, 0.5f), Tooltip("How long (s) an unconsumed swipe stays valid.")]
        private float _swipeBufferTime = 0.2f;

        public float SteerRange => _steerRange;
        public float SteerDeadZone => _steerDeadZone;
        public float SwipeMinDistance => _swipeMinDistance;
        public float SwipeMaxTime => _swipeMaxTime;
        public float SwipeBufferTime => _swipeBufferTime;
    }
}
