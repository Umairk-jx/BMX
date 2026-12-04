using BMX.Gameplay.Bikes;
using BMX.Gameplay.Input;
using BMX.Gameplay.Track;
using UnityEngine;

namespace BMX.Gameplay.AI
{
    /// <summary>
    /// AI input strategy: follows its lane with lookahead, coasts into corners (turn rate &gt; threshold), no stunts (nitro fires on
    /// boost pads, D15). §4.8: lines up for ramps its lane reaches (RampConsistency chance) and steers onto nearby boost pads;
    /// looks <see cref="AIProfile.AvoidanceReaction"/> seconds ahead for obstacles and shifts lane round the first in its way;
    /// coasts when a minor obstacle cannot be passed. Nothing depends on other racers (no rubber-banding).
    /// Call <see cref="Attach"/> after the bike is created.
    /// </summary>
    public sealed class AIRiderInput : IRiderInput
    {
        private const float MinLookahead = 2f;

        private readonly AIProfile _profile;
        private readonly AIRoute _route;
        private readonly TrackMarkers _markers;
        private readonly int _seed;
        private readonly int _lane;
        private readonly float _noiseSeed;
        private Bike _bike;

        private float _avoidFrom = float.MaxValue;
        private float _avoidUntil = float.MinValue;
        private float _avoidLateral;
        private bool _avoidBlocked;

        /// <param name="markers">The race's obstacles, ramps and boost pads; null = lane following only.</param>
        /// <param name="seed">Per-racer seed for ramp decisions.</param>
        public AIRiderInput(AIProfile profile, AIRoute route, TrackMarkers markers, int lane, int seed)
        {
            _profile = profile;
            _route = route;
            _markers = markers;
            _seed = seed;
            _lane = lane;
            _noiseSeed = 17.3f * (lane + 1);
        }

        public bool Throttle
        {
            get
            {
                if (_bike == null) return false;

                float turnRate = _route.Track.TurnRate(_bike.Distance, _profile.CornerLookahead);
                float target = AIDriving.TargetSpeed(_profile.BaseSpeed, turnRate, _profile.CornerThreshold, _profile.CornerSpeedFactor);
                Target(out bool blocked);
                if (blocked) target = Mathf.Min(target, _profile.BaseSpeed * _profile.BlockedSpeedFactor);
                return AIDriving.Throttle(_bike.Speed, target);
            }
        }

        public float Steer
        {
            get
            {
                if (_bike == null) return 0f;

                float target = Target(out bool _);
                return AIDriving.Steer(_bike.Lateral, _bike.LateralVelocity, target, _profile.SteerGain, _profile.SteerDamping);
            }
        }

        public void Attach(Bike bike) => _bike = bike;

        public StuntRequest ConsumeStunt() => StuntRequest.None;

        /// <summary>Lane target (with line error), pulled onto a ramp or boost pad ahead, then shifted round obstacles (highest priority).</summary>
        private float Target(out bool blocked)
        {
            float ahead = _bike.Distance + Mathf.Max(MinLookahead, _bike.Speed * _profile.LookaheadTime);
            float noise = Mathf.PerlinNoise(ahead * _profile.DriftFrequency, _noiseSeed);
            float lane = _route.LateralAt(ahead, _lane) + AIDriving.LineError(_profile.Accuracy, _profile.DriftAmplitude, noise);
            return Avoid(LineUp(lane), out blocked);
        }

        /// <summary>
        /// §4.8: a ramp counts only when this lane already reaches it (valid approach); the AI then lines up on its centre with
        /// RampConsistency chance (one roll per ramp). Otherwise steers onto a boost pad near its lane.
        /// </summary>
        private float LineUp(float lane)
        {
            float distance = _bike.Distance;
            float range = AIDriving.AvoidanceRange(_bike.Speed, _profile.LineUpTime);
            if (_markers == null || range <= 0f) return lane;

            if (_markers.Ramps.TryFindInReach(distance, distance + range, lane, _profile.RampReach, out int rampIndex, out TrackMarker ramp) &&
                AIDriving.TakesRamp(_profile.RampConsistency, AIDriving.Roll01(_seed, rampIndex)))
                return ramp.Lateral;

            if (_markers.BoostPads.TryFindInReach(distance, distance + range, lane, _profile.BoostReach, out int _, out TrackMarker pad))
                return pad.Lateral;

            return lane;
        }

        /// <summary>Holds a committed dodge until the obstacle is passed; a restart (distance behind the dodge) clears it.</summary>
        private float Avoid(float lane, out bool blocked)
        {
            float distance = _bike.Distance;
            if (distance >= _avoidFrom && distance < _avoidUntil)
            {
                blocked = _avoidBlocked;
                return _avoidLateral;
            }

            blocked = false;
            float range = AIDriving.AvoidanceRange(_bike.Speed, _profile.AvoidanceReaction);
            float clearance = _profile.AvoidanceClearance;
            if (_markers == null || range <= 0f ||
                !_markers.Obstacles.TryFindBlocking(distance, distance + range, lane, clearance, out TrackObstacle obstacle))
                return lane;

            bool clear = AIDriving.TryAvoid(lane, obstacle.Lateral, obstacle.HalfWidth, clearance,
                _route.LateralLimit(obstacle.Distance), out _avoidLateral);
            _avoidBlocked = !clear && obstacle.Severity == ImpactSeverity.Minor;
            _avoidFrom = distance;
            _avoidUntil = obstacle.Distance + obstacle.HalfWidth + clearance;
            blocked = _avoidBlocked;
            return _avoidLateral;
        }
    }
}
