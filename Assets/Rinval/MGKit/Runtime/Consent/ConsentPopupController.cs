using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit
{
    /// <summary>Drop-in GDPR / ATT consent popup. Wire the buttons + texts in the prefab inspector and assign a ConsentConfig. ConsentManager + AttHelper are updated automatically when the user resolves.</summary>
    public class ConsentPopupController : MonoBehaviour
    {
        [Header("UI Bindings")]
        public GameObject panel;
        public GameObject bgPanel;
        public TMP_Text titleText;
        public TMP_Text bodyText;
        public TMP_Text acceptButtonLabel;
        public TMP_Text declineButtonLabel;
        public TMP_Text privacyPolicyButtonLabel;
        public Button acceptButton;
        public Button denyButton;
        public Button privacyPolicyButton;

        [Header("Config")]
        [Tooltip("Consent copy + URLs. Leave null to fall back to the inline copy below.")]
        [SerializeField] private ConsentConfig _config;

        [Header("Inline copy (fallback)")]
        [SerializeField, TextArea] private string _fallbackTitle = "Privacy & Personalization";
        [SerializeField, TextArea] private string _fallbackBody = "We use analytics to improve this game. Tap Accept to share anonymous usage data, or Decline to opt out.";
        [SerializeField] private string _fallbackPrivacyUrl = "https://example.com/privacy";

        public event Action<ConsentStatus> Resolved;

        private void Awake()
        {
            ApplyCopy();
            if (acceptButton != null) acceptButton.onClick.AddListener(OnAccept);
            if (denyButton != null) denyButton.onClick.AddListener(OnDeny);
            if (privacyPolicyButton != null) privacyPolicyButton.onClick.AddListener(OnPrivacy);
            // Don't HidePanel() here — the prefab already serializes panel + bgPanel as inactive,
            // and ConsentService.Initialize runs at execution order -1500 (ServiceManager) which fires
            // BEFORE this Awake (default order 0). If Initialize already called Show(), calling
            // HidePanel() here would undo it and the popup would never appear on screen.
        }

        private void ApplyCopy()
        {
            string title = _config != null ? _config.Title : _fallbackTitle;
            string body = _config != null ? _config.Body : _fallbackBody;
            string acceptLabel = _config != null ? _config.AcceptLabel : null;
            string declineLabel = _config != null ? _config.DeclineLabel : null;
            string policyLabel = _config != null ? _config.PrivacyPolicyLabel : null;

            if (titleText != null) titleText.text = title;
            if (bodyText != null) bodyText.text = body;
            if (acceptButtonLabel != null && !string.IsNullOrEmpty(acceptLabel)) acceptButtonLabel.text = acceptLabel;
            if (declineButtonLabel != null && !string.IsNullOrEmpty(declineLabel)) declineButtonLabel.text = declineLabel;
            if (privacyPolicyButtonLabel != null && !string.IsNullOrEmpty(policyLabel)) privacyPolicyButtonLabel.text = policyLabel;
        }

        public void SetConfig(ConsentConfig config)
        {
            _config = config;
            ApplyCopy();
        }

        public void Show()
        {
            MSLogger.Tag("CONSENT", $"Popup.Show() canvasRoot={gameObject.activeSelf} panel={(panel != null ? panel.activeSelf.ToString() : "NULL_REF")} bgPanel={(bgPanel != null ? bgPanel.activeSelf.ToString() : "NULL_REF")}");
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            if (bgPanel != null) bgPanel.SetActive(true);
            if (panel != null) panel.SetActive(true);
            if (acceptButton != null) MSLogger.Tag("CONSENT", $"AcceptButton interactable={acceptButton.interactable} active={acceptButton.gameObject.activeInHierarchy}");
        }

        public bool ShowIfNeeded()
        {
            if (ConsentManager.GdprStatus != ConsentStatus.Unknown) return false;
            Show();
            return true;
        }

        private void OnAccept()
        {
            ConsentManager.Grant();
            HidePanel();
            Resolved?.Invoke(ConsentStatus.Obtained);
        }

        private void OnDeny()
        {
            ConsentManager.Deny();
            HidePanel();
            Resolved?.Invoke(ConsentStatus.Denied);
        }

        private void OnPrivacy()
        {
            string url = _config != null ? _config.PrivacyPolicyUrl : _fallbackPrivacyUrl;
            if (!string.IsNullOrEmpty(url)) Application.OpenURL(url);
        }

        private void HidePanel()
        {
            if (panel != null) panel.SetActive(false);
            if (bgPanel != null) bgPanel.SetActive(false);
        }
    }
}
