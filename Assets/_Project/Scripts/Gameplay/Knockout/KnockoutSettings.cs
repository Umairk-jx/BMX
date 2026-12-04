using UnityEngine;

namespace BMX.Gameplay.Knockout
{
    [CreateAssetMenu(menuName = "BMX/Race/Knockout Settings", fileName = "KnockoutSettings")]
    public sealed class KnockoutSettings : ScriptableObject
    {
        [Header("Impact")]
        [SerializeField, Min(0f), Tooltip("Impact (relative speed × angle factor, m/s) needed for a knockout.")]
        private float _threshold = 3f;
        [SerializeField, Tooltip("Angle factor over approach angle (0 = from behind/ahead, 1 = fully sideways).")]
        private AnimationCurve _angleCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [SerializeField, Min(0f), Tooltip("Min sideways speed (m/s) the player must swerve into the AI for a knockout (player-initiated only).")]
        private float _minPlayerApproach = 1.5f;

        [Header("Contact box")]
        [SerializeField, Min(0.1f), Tooltip("Bikes touch when closer than this along the track (m).")]
        private float _contactLength = 1.4f;
        [SerializeField, Min(0.1f), Tooltip("Bikes touch when closer than this sideways (m).")]
        private float _contactWidth = 0.7f;

        [Header("Outcome")]
        [SerializeField, Min(0), Tooltip("Run coins the player earns per knockout.")]
        private int _coins = 10;
        [SerializeField, Min(0f), Tooltip("Seconds before the same AI can be hit again.")]
        private float _cooldown = 1f;
        [SerializeField, Min(0f), Tooltip("Seconds a knocked (or crashed) AI stays down before respawning.")]
        private float _respawnDelay = 2f;
        [SerializeField, Range(0f, 1f), Tooltip("Player speed lost on a non-knockout bump.")]
        private float _playerBumpSpeedLoss = 0.15f;
        [SerializeField, Range(0f, 1f), Tooltip("AI speed lost on a non-knockout bump.")]
        private float _aiBumpSpeedLoss = 0.25f;
        [SerializeField, Min(0f), Tooltip("Wobble duration (s) after a bump.")]
        private float _bumpWobble = 0.5f;

        public float Threshold => _threshold;
        public AnimationCurve AngleCurve => _angleCurve;
        public float MinPlayerApproach => _minPlayerApproach;
        public float ContactLength => _contactLength;
        public float ContactWidth => _contactWidth;
        public int Coins => _coins;
        public float Cooldown => _cooldown;
        public float RespawnDelay => _respawnDelay;
        public float PlayerBumpSpeedLoss => _playerBumpSpeedLoss;
        public float AIBumpSpeedLoss => _aiBumpSpeedLoss;
        public float BumpWobble => _bumpWobble;
    }
}
