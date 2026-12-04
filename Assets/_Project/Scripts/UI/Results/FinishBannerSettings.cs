using UnityEngine;

namespace BMX.UI.Results
{
    /// <summary>Tuning for the "FINISH / position" banner and the delay before Results open.</summary>
    [CreateAssetMenu(menuName = "BMX/UI/Finish Banner Settings", fileName = "FinishBannerSettings")]
    public sealed class FinishBannerSettings : ScriptableObject
    {
        [SerializeField, Min(0.1f), Tooltip("Seconds from the finish until Results open (the banner plays for this long).")]
        private float _resultsDelay = 2.5f;
        [SerializeField, Min(0.01f), Tooltip("Punch-in time (s).")]
        private float _inDuration = 0.35f;
        [SerializeField, Min(0.01f), Tooltip("Fade-out time at the end (s).")]
        private float _outDuration = 0.3f;
        [SerializeField, Min(0f), Tooltip("Scale at the start of the punch; settles to 1.")]
        private float _punchScale = 2.2f;
        [SerializeField, Tooltip("Punch progress over normalized in-time (0..1 → 0..1).")]
        private AnimationCurve _punchCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 3f), new Keyframe(0.7f, 1.08f), new Keyframe(1f, 1f));
        [SerializeField, Tooltip("Seconds after the title before the position line appears.")]
        private float _positionDelay = 0.25f;

        public float ResultsDelay => _resultsDelay;
        public float InDuration => _inDuration;
        public float OutDuration => _outDuration;
        public float PunchScale => _punchScale;
        public AnimationCurve PunchCurve => _punchCurve;
        public float PositionDelay => _positionDelay;
    }
}
