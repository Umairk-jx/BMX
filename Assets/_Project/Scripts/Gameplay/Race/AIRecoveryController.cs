using System.Collections.Generic;
using BMX.Gameplay.AI;
using BMX.Gameplay.Bikes;
using BMX.Gameplay.Cameras;
using BMX.Gameplay.Track;
using UnityEngine;

namespace BMX.Gameplay.Race
{
    /// <summary>
    /// §4.8: stuck / off-track AI go back to their last safe route point (their lane at the last safe distance), but only while
    /// both the bike and that point are off screen. Ticked while racing; nothing depends on the player's position (no rubber-banding).
    /// </summary>
    public sealed class AIRecoveryController
    {
        private readonly List<Racer> _ai = new List<Racer>();
        private readonly List<AIRecoveryTracker> _trackers = new List<AIRecoveryTracker>();
        private readonly IBoundary _boundary;
        private readonly AIRoute _route;
        private readonly TrackPath _track;
        private readonly IVisibilityTest _visibility;
        private readonly RaceSettings _settings;

        public AIRecoveryController(IReadOnlyList<Racer> racers, IBoundary boundary, AIRoute route, TrackPath track,
            IVisibilityTest visibility, RaceSettings settings)
        {
            _boundary = boundary;
            _route = route;
            _track = track;
            _visibility = visibility;
            _settings = settings;
            for (int i = 0; i < racers.Count; i++)
            {
                if (racers[i].IsPlayer) continue;

                _ai.Add(racers[i]);
                _trackers.Add(new AIRecoveryTracker());
            }

            Reset();
        }

        /// <summary>Respawns so far; read by the Editor / tests.</summary>
        public int Recoveries { get; private set; }

        public void Reset()
        {
            for (int i = 0; i < _ai.Count; i++) _trackers[i].Reset(_ai[i].Slot.Distance);
            Recoveries = 0;
        }

        public void Tick(float deltaTime)
        {
            bool refreshed = false;
            for (int i = 0; i < _ai.Count; i++)
            {
                Bike bike = _ai[i].Bike;
                if (bike.IsFinished) continue;

                AIRecoveryTracker tracker = _trackers[i];
                bool offCourse = bike.IsGrounded && _boundary.IsOffCourse(bike.Distance, bike.Lateral);
                tracker.Observe(bike.IsGrounded, offCourse, bike.Distance, bike.Speed, deltaTime, _settings.AIStuckSpeed, _settings.AIStuckTime);
                if (!tracker.NeedsRecovery) continue;

                if (!refreshed)
                {
                    _visibility.Refresh();
                    refreshed = true;
                }

                float distance = tracker.SafeDistance;
                float lateral = _route.LateralAt(distance, Mathf.Max(0, _ai[i].RouteLane));
                if (_visibility.IsVisible(bike.transform.position) || _visibility.IsVisible(_track.Evaluate(distance, lateral).position))
                    continue;

                bike.Respawn(distance, lateral);
                tracker.Reset(distance);
                Recoveries++;
            }
        }
    }
}
