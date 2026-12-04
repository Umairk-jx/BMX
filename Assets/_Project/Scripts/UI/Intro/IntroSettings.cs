using UnityEngine;

namespace BMX.UI.Intro
{
    /// <summary>Tuning for the intro controls panel (D12).</summary>
    [CreateAssetMenu(menuName = "BMX/UI/Intro Settings", fileName = "IntroSettings")]
    public sealed class IntroSettings : ScriptableObject
    {
        [SerializeField, Min(0.01f), Tooltip("Panel fade-out time after Start (s).")]
        private float _fadeOutDuration = 0.35f;
        [SerializeField, Tooltip("Fade progress over normalized time (0..1 → 0..1).")]
        private AnimationCurve _fadeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        public float FadeOutDuration => _fadeOutDuration;
        public AnimationCurve FadeCurve => _fadeCurve;
    }
}
