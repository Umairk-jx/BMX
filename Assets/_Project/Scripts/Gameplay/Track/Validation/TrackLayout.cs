using System.Collections.Generic;

namespace BMX.Gameplay.Track
{
    /// <summary>Track content positions (m) checked by <see cref="TrackValidator"/>. NaN finish / start = missing.</summary>
    public sealed class TrackLayout
    {
        private readonly List<float> _rampFeet = new List<float>();
        private readonly List<float> _rampLandings = new List<float>();
        private readonly List<float> _obstacles = new List<float>();

        public float FinishDistance { get; set; } = float.NaN;
        public float StartDistance { get; set; } = float.NaN;
        public int RampCount => _rampFeet.Count;
        public int ObstacleCount => _obstacles.Count;

        /// <param name="foot">Distance (m) of the ramp foot.</param>
        /// <param name="jumpLength">Face + longest flight (m), foot to touchdown.</param>
        public void AddRamp(float foot, float jumpLength)
        {
            _rampFeet.Add(foot);
            _rampLandings.Add(jumpLength);
        }

        public void AddObstacle(float distance) => _obstacles.Add(distance);

        public float RampFoot(int index) => _rampFeet[index];
        public float RampJumpLength(int index) => _rampLandings[index];
        public float Obstacle(int index) => _obstacles[index];

        public void Clear()
        {
            _rampFeet.Clear();
            _rampLandings.Clear();
            _obstacles.Clear();
            FinishDistance = float.NaN;
            StartDistance = float.NaN;
        }
    }
}
