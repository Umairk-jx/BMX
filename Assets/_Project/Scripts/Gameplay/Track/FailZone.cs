using System;
using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>Track stretch [start, end] (m) whose edge is open: touching that edge there is off course.</summary>
    [Serializable]
    public struct FailZone
    {
        [SerializeField, Min(0f)] private float _start;
        [SerializeField, Min(0f)] private float _end;
        [SerializeField] private BoundarySide _side;

        public FailZone(float start, float end, BoundarySide side)
        {
            _start = start;
            _end = end;
            _side = side;
        }

        public float Start => _start;
        public float End => _end;
        public BoundarySide Side => _side;
    }
}
