using BMX.Gameplay.Stunts;
using UnityEngine;

namespace BMX.UI.Popups
{
    /// <summary>Text and SFX for the stunt-score popup (motion comes from the shared popup view's settings).</summary>
    [CreateAssetMenu(menuName = "BMX/UI/Stunt Feedback Settings", fileName = "StuntFeedbackSettings")]
    public sealed class StuntFeedbackSettings : ScriptableObject
    {
        [Header("Popup")]
        [SerializeField, Tooltip("TMP SetText format; {0} = score.")]
        private string _barspinFormat = "<color=#FFD23F>BARSPIN!</color>\n<size=65%>+{0}</size>";
        [SerializeField, Tooltip("TMP SetText format; {0} = score.")]
        private string _flipFormat = "<color=#4FD1FF>FLIP!</color>\n<size=65%>+{0}</size>";
        [SerializeField, Tooltip("Height above the player's bike (m) the popup is anchored to.")]
        private float _worldOffset = 0.5f;

        [Header("SFX")]
        [SerializeField] private AudioClip _sfx;
        [SerializeField, Range(0f, 1f)] private float _volume = 0.8f;
        [SerializeField, Min(0.05f)] private float _pitchMin = 1f;
        [SerializeField, Min(0.05f)] private float _pitchMax = 1.1f;

        public float WorldOffset => _worldOffset;
        public AudioClip Sfx => _sfx;
        public float Volume => _volume;
        public float PitchMin => _pitchMin;
        public float PitchMax => _pitchMax;

        public string FormatFor(StuntId id) => id == StuntId.Flip ? _flipFormat : _barspinFormat;
    }
}
