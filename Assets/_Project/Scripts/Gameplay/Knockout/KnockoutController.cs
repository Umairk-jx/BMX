using System.Collections.Generic;
using BMX.Gameplay.Bikes;
using BMX.Gameplay.Race;
using BMX.Gameplay.Track;

namespace BMX.Gameplay.Knockout
{
    /// <summary>Finds player–AI contacts on the track (distance/lateral overlap) and applies <see cref="KnockoutResolver"/> outcomes.</summary>
    public sealed class KnockoutController
    {
        private readonly IReadOnlyList<Racer> _racers;
        private readonly Bike _player;
        private readonly RaceSession _session;
        private readonly RaceEvents _events;
        private readonly KnockoutSettings _settings;
        private readonly KnockoutResolver _resolver;

        public KnockoutController(IReadOnlyList<Racer> racers, Bike player, RaceSession session, RaceEvents events, KnockoutSettings settings)
        {
            _racers = racers;
            _player = player;
            _session = session;
            _events = events;
            _settings = settings;
            _resolver = new KnockoutResolver(settings.Threshold, settings.AngleCurve, settings.MinPlayerApproach, settings.Cooldown);
        }

        public void Reset() => _resolver.Reset();

        public void Tick(float time)
        {
            if (!_player.IsGrounded) return;

            for (int i = 0; i < _racers.Count; i++)
            {
                Racer racer = _racers[i];
                Bike ai = racer.Bike;
                if (racer.IsPlayer || !ai.IsGrounded) continue;
                if (!KnockoutResolver.Overlaps(ai.Distance - _player.Distance, ai.Lateral - _player.Lateral,
                        _settings.ContactLength, _settings.ContactWidth)) continue;

                KnockoutResult result = _resolver.Resolve(MotionOf(_player), MotionOf(ai), ai, time);
                if (result.Outcome == KnockoutOutcome.Knockout) ApplyKnockout(ai);
                else if (result.Outcome == KnockoutOutcome.Bump) ApplyBump(ai);
            }
        }

        private void ApplyKnockout(Bike ai)
        {
            ai.Knock();
            _session.AddKnockout(_settings.Coins);
            _events.RaiseKnockout(ai, _settings.Coins);
        }

        private void ApplyBump(Bike ai)
        {
            _player.HitObstacle(ImpactSeverity.Minor, _settings.PlayerBumpSpeedLoss, _settings.BumpWobble);
            ai.HitObstacle(ImpactSeverity.Minor, _settings.AIBumpSpeedLoss, _settings.BumpWobble);
        }

        private static RiderMotion MotionOf(Bike bike) => new RiderMotion(bike.Lateral, bike.LateralVelocity, bike.Speed);
    }
}
