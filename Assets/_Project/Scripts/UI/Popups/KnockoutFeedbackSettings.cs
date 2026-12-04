using UnityEngine;

namespace BMX.UI.Popups
{
    /// <summary>Tuning for the "KNOCKOUT! +coins" popup and its one-shot SFX.</summary>
    [CreateAssetMenu(menuName = "BMX/UI/Knockout Feedback Settings", fileName = "KnockoutFeedbackSettings")]
    public sealed class KnockoutFeedbackSettings : ScriptableObject
    {
        [Header("Popup")]
        [SerializeField, Min(1), Tooltip("Pooled popups (max on screen; the oldest is recycled when full).")]
        private int _poolSize = 4;
        [SerializeField, Tooltip("TMP SetText format; {0} = coins.")]
        private string _format = "KNOCKOUT!\n<size=65%>+{0}</size>";
        [SerializeField, Min(0.05f)] private float _duration = 1.1f;
        [SerializeField, Tooltip("Spawn height above the knocked bike (m).")]
        private float _worldHeight = 2.2f;
        [SerializeField, Min(0f), Tooltip("Keeps the popup this far inside the screen edges (canvas units).")]
        private float _screenMargin = 220f;
        [SerializeField, Tooltip("Upward drift over the popup's life (canvas units).")]
        private float _rise = 160f;
        [SerializeField, Min(0f), Tooltip("Scale at spawn; settles to 1.")]
        private float _punchScale = 1.6f;
        [SerializeField] private AnimationCurve _scaleCurve = AnimationCurve.EaseInOut(0f, 0f, 0.25f, 1f);
        [SerializeField] private AnimationCurve _riseCurve = new AnimationCurve(new Keyframe(0f, 0f, 2f, 2f), new Keyframe(1f, 1f, 0f, 0f));
        [SerializeField] private AnimationCurve _alphaCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.7f, 1f), new Keyframe(1f, 0f));

        [Header("SFX")]
        [SerializeField] private AudioClip _sfx;
        [SerializeField, Range(0f, 1f)] private float _volume = 0.9f;
        [SerializeField, Min(0.05f)] private float _pitchMin = 0.95f;
        [SerializeField, Min(0.05f)] private float _pitchMax = 1.05f;

        public int PoolSize => _poolSize;
        public string Format => _format;
        public float Duration => _duration;
        public float WorldHeight => _worldHeight;
        public float ScreenMargin => _screenMargin;
        public float Rise => _rise;
        public float PunchScale => _punchScale;
        public AnimationCurve ScaleCurve => _scaleCurve;
        public AnimationCurve RiseCurve => _riseCurve;
        public AnimationCurve AlphaCurve => _alphaCurve;
        public AudioClip Sfx => _sfx;
        public float Volume => _volume;
        public float PitchMin => _pitchMin;
        public float PitchMax => _pitchMax;
    }
}
