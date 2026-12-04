using UnityEngine;

namespace BMX.UI.Settings
{
    /// <summary>G9: external links opened from the Settings popup. Empty = the button is hidden.</summary>
    [CreateAssetMenu(fileName = "AppLinks", menuName = "BMX/UI/App Links")]
    public sealed class AppLinks : ScriptableObject
    {
        [SerializeField, Tooltip("https://… privacy policy page.")]
        private string _privacyPolicyUrl;
        [SerializeField, Tooltip("Contact Us target, e.g. mailto:support@example.com or a web form.")]
        private string _contactUrl;

        public string PrivacyPolicyUrl => _privacyPolicyUrl;
        public string ContactUrl => _contactUrl;
    }
}
