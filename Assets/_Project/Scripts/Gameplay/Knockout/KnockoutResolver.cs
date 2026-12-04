using System.Collections.Generic;
using BMX.Gameplay.Race;
using UnityEngine;

namespace BMX.Gameplay.Knockout
{
    /// <summary>
    /// Player–AI contact rules (D6: knockouts are player-initiated only).
    /// impact = relativeSpeed × angleFactor(approach angle); knockout when the player swerved into the AI and impact ≥ threshold.
    /// Each AI has a cooldown so one contact resolves once.
    /// </summary>
    public sealed class KnockoutResolver
    {
        private readonly Dictionary<IRacer, float> _lastContact = new Dictionary<IRacer, float>();
        private readonly float _threshold;
        private readonly AnimationCurve _angleCurve;
        private readonly float _minPlayerApproach;
        private readonly float _cooldown;

        public KnockoutResolver(float threshold, AnimationCurve angleCurve, float minPlayerApproach, float cooldown)
        {
            _threshold = threshold;
            _angleCurve = angleCurve;
            _minPlayerApproach = minPlayerApproach;
            _cooldown = cooldown;
        }

        /// <summary>True when two bikes' contact boxes overlap (offsets are AI minus player).</summary>
        public static bool Overlaps(float distanceOffset, float lateralOffset, float contactLength, float contactWidth) =>
            Mathf.Abs(distanceOffset) < contactLength && Mathf.Abs(lateralOffset) < contactWidth;

        /// <summary>relativeSpeed × angleFactor. Approaches are sideways speeds (m/s) toward the other rider.</summary>
        public static float Impact(
            in RiderMotion player, in RiderMotion ai, AnimationCurve angleCurve, out float playerApproach, out float aiApproach)
        {
            float offset = ai.Lateral - player.Lateral;
            float direction = offset > 0f ? 1f : offset < 0f ? -1f : Mathf.Sign(player.LateralVelocity);
            playerApproach = player.LateralVelocity * direction;
            aiApproach = -ai.LateralVelocity * direction;

            float closing = Mathf.Max(0f, playerApproach + aiApproach);
            float forward = Mathf.Abs(player.Speed - ai.Speed);
            float relativeSpeed = Mathf.Sqrt(closing * closing + forward * forward);
            if (relativeSpeed <= 0f) return 0f;

            float angle01 = Mathf.Atan2(closing, forward) * Mathf.Rad2Deg / 90f;
            return relativeSpeed * Mathf.Clamp01(angleCurve.Evaluate(angle01));
        }

        public KnockoutResult Resolve(in RiderMotion player, in RiderMotion ai, IRacer aiKey, float time)
        {
            if (_lastContact.TryGetValue(aiKey, out float last) && time - last < _cooldown) return KnockoutResult.None;

            _lastContact[aiKey] = time;
            float impact = Impact(player, ai, _angleCurve, out float playerApproach, out float aiApproach);
            bool playerInitiated = playerApproach >= _minPlayerApproach && playerApproach > aiApproach;
            KnockoutOutcome outcome = playerInitiated && impact >= _threshold ? KnockoutOutcome.Knockout : KnockoutOutcome.Bump;
            return new KnockoutResult(outcome, impact);
        }

        /// <summary>Clears all cooldowns (race restart).</summary>
        public void Reset() => _lastContact.Clear();
    }
}
