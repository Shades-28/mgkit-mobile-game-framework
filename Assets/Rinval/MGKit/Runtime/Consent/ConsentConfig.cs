using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Designer-authored copy + URLs + behavior for the Consent flow. Drag onto ConsentService.config and ConsentPopupController.config and you're done.</summary>
    [CreateAssetMenu(fileName = "ConsentConfig", menuName = "MGKit/Consent Config", order = 150)]
    public class ConsentConfig : ScriptableObject
    {
        [Header("Copy")]
        [SerializeField] private string _title = "Privacy & Personalization";
        [TextArea, SerializeField] private string _body =
            "We use analytics to improve this game.\n\n" +
            "Tap Accept to share anonymous usage data, or Decline to opt out. " +
            "You can change this anytime in Settings.";

        [Header("Buttons")]
        [SerializeField] private string _acceptLabel = "Accept";
        [SerializeField] private string _declineLabel = "Decline";
        [SerializeField] private string _privacyPolicyLabel = "Privacy Policy";

        [Header("URLs")]
        [SerializeField] private string _privacyPolicyUrl = "https://example.com/privacy";

        [Header("Behavior")]
        [Tooltip("Show the popup automatically on first launch.")]
        public bool showPopupOnFirstLaunch = true;

        [Tooltip("Block other services from initializing until the user resolves the popup.")]
        public bool waitForUserResponse = true;

        public string Title => _title;
        public string Body => _body;
        public string AcceptLabel => _acceptLabel;
        public string DeclineLabel => _declineLabel;
        public string PrivacyPolicyLabel => _privacyPolicyLabel;
        public string PrivacyPolicyUrl => _privacyPolicyUrl;
    }
}
