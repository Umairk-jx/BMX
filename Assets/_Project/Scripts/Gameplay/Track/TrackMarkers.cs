using UnityEngine;

namespace BMX.Gameplay.Track
{
    /// <summary>§4.8: what the AI knows about a level's track features, built once per race from the LevelRoot.</summary>
    public sealed class TrackMarkers
    {
        public TrackObstacleIndex Obstacles { get; }
        public TrackMarkerIndex Ramps { get; }
        public TrackMarkerIndex BoostPads { get; }

        public TrackMarkers(TrackObstacleIndex obstacles, TrackMarkerIndex ramps, TrackMarkerIndex boostPads)
        {
            Obstacles = obstacles;
            Ramps = ramps;
            BoostPads = boostPads;
        }

        public static TrackMarkers Build(Transform scope) =>
            new TrackMarkers(TrackObstacleIndex.Build(scope), TrackMarkerIndex.Build<Ramp>(scope), TrackMarkerIndex.Build<BoostPad>(scope));
    }
}
