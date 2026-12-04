using UnityEngine;

namespace BMX.Gameplay.Race
{
    [CreateAssetMenu(menuName = "BMX/Race/Race Settings", fileName = "RaceSettings")]
    public sealed class RaceSettings : ScriptableObject
    {
        [SerializeField, Min(1), Tooltip("Race positions are re-sorted every N frames.")]
        private int _positionSortInterval = 10;

        [Header("AI recovery")]
        [SerializeField, Min(0f), Tooltip("AI below this speed (m/s) while grounded counts as stuck.")]
        private float _aiStuckSpeed = 1.5f;
        [SerializeField, Min(0.1f), Tooltip("Seconds stuck before an AI needs recovery.")]
        private float _aiStuckTime = 3f;
        [SerializeField, Min(0f), Tooltip("Metres round a bike / respawn point that must also be off screen.")]
        private float _aiRecoveryScreenMargin = 2f;

        public int PositionSortInterval => _positionSortInterval;
        public float AIStuckSpeed => _aiStuckSpeed;
        public float AIStuckTime => _aiStuckTime;
        public float AIRecoveryScreenMargin => _aiRecoveryScreenMargin;
    }
}
