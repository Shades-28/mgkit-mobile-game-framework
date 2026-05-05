using System.Collections;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>IService that drives the consent flow at boot. On first launch and if a popup is wired, shows the popup and (optionally) waits for the user to resolve. Otherwise calls UmpHelper.RequestConsent so the consent state is in a known state before downstream services run.</summary>
    [AddComponentMenu("MGKit/Consent Service")]
    public class ConsentService : MonoBehaviour, IService
    {
        public static ConsentService Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        [SerializeField] private ConsentConfig _config;
        [SerializeField] private ConsentPopupController _popup;

        public string ServiceName => "ConsentService";
        public bool IsReady { get; private set; }
        public bool IsCritical => false;

        public ConsentConfig Config { get => _config; set => _config = value; }
        public ConsentPopupController Popup { get => _popup; set => _popup = value; }

        private bool _resolvedFromPopup;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public IEnumerator Initialize()
        {
            string url = _config != null ? _config.PrivacyPolicyUrl : null;
            bool showPopup = _config != null && _config.showPopupOnFirstLaunch;
            bool wait = _config != null && _config.waitForUserResponse;

            bool first = FirstLaunch.IsFirstLaunch;
            MSLogger.Tag("CONSENT", $"Init firstLaunch={first} showPopup={showPopup} wait={wait} popup={(_popup != null ? "set" : "null")} config={(_config != null ? "set" : "null")}");

            if (first && showPopup && _popup != null)
            {
                MSLogger.Tag("CONSENT", "Path A: showing popup, waiting for user to Accept/Decline");
                _popup.SetConfig(_config);
                _popup.Show();
                _resolvedFromPopup = false;
                _popup.Resolved += OnPopupResolved;
                if (wait) { while (!_resolvedFromPopup) yield return null; }
                _popup.Resolved -= OnPopupResolved;
                FirstLaunch.MarkLaunched();
                MSLogger.Tag("CONSENT", "Popup resolved, continuing boot");
            }
            else
            {
                MSLogger.Tag("CONSENT", "Path B: skipping popup, calling UMP RequestAll");
                if (first) FirstLaunch.MarkLaunched();
                bool umpDone = false;
                ConsentManager.RequestAll(url, () => umpDone = true);
                if (wait) { while (!umpDone) yield return null; }
                MSLogger.Tag("CONSENT", "UMP RequestAll resolved, continuing boot");
            }

            IsReady = true;
        }

        public void Shutdown() { IsReady = false; }

        private void OnPopupResolved(ConsentStatus status) { _resolvedFromPopup = true; }
    }
}
