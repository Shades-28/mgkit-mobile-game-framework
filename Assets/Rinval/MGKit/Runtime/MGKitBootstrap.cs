using System.Collections;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>App-startup entry point. Lives in the bootstrap scene only. Extends ServiceManager so the inspector list IS the global service list — boots once, survives scene loads via DontDestroyOnLoad, applies app-wide knobs (target FPS, log verbosity). Other scenes get their own (plain) ServiceManager for scene-scoped services.</summary>
    [DefaultExecutionOrder(-2500)]
    [AddComponentMenu("MGKit/MGKit Bootstrap")]
    public class MGKitBootstrap : ServiceManager
    {
        [Header("App-wide")]
        [Tooltip("Application.targetFrameRate at boot. -1 to leave unset.")]
        [SerializeField] private int _targetFrameRate = 60;
        [Tooltip("Verbose MSLogger output. Disable in shipping builds for a small log-allocation win.")]
        [SerializeField] private bool _verboseLogging = true;

        [Header("Loading Overlay")]
        [Tooltip("Optional LoadingPanel shown while globals boot. Same panel SceneFlowManager uses for scene transitions.")]
        [SerializeField] private LoadingPanel _loadingPanel;
        [Tooltip("Fade duration for the bootstrap-time loading overlay.")]
        [SerializeField, Min(0f)] private float _bootFadeSeconds = 0.2f;

        public static MGKitBootstrap Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        protected override void Awake()
        {
            if (Instance != null && Instance != this)
            {
                MSLogger.Error("MGKitBootstrap: a second instance was loaded (likely the bootstrap scene was reloaded). This duplicate has been disabled. Investigate scene flow — bootstrap should run exactly once.");
                gameObject.SetActive(false);
                return;
            }
            Instance = this;

            MSLogger.SetVerbose(_verboseLogging);
            if (_targetFrameRate > 0) Application.targetFrameRate = _targetFrameRate;
            if (Application.isPlaying) DontDestroyOnLoad(gameObject);

            // Don't fade the loading overlay in here — consent popup needs to be the only thing on screen
            // and receive clicks. Subscribe to ServiceBooted so the overlay starts AFTER the first service
            // (typically ConsentService) finishes initializing.
            BootProgressChanged += OnProgress;
            ServiceBooted += OnServiceBooted;
            ServicesReady += OnReady;

            base.Awake();
        }

        protected override void OnDestroy()
        {
            BootProgressChanged -= OnProgress;
            ServiceBooted -= OnServiceBooted;
            ServicesReady -= OnReady;
            if (Instance == this) Instance = null;
            base.OnDestroy();
        }

        private bool _overlayFadedIn;

        private void OnServiceBooted(string serviceName, int doneCount, int totalCount)
        {
            // First service has just finished. If it was ConsentService (or whichever ran first), now is
            // safe to start the loading overlay — no popup blocked by it. Only do this once.
            if (_overlayFadedIn) return;
            if (_loadingPanel != null && doneCount >= 1 && doneCount < totalCount)
            {
                _overlayFadedIn = true;
                StartCoroutine(_loadingPanel.FadeIn(_bootFadeSeconds));
            }
        }

        private void OnProgress(float p)
        {
            if (_loadingPanel != null) _loadingPanel.SetProgress(p);
        }

        private void OnReady()
        {
            if (_loadingPanel != null) StartCoroutine(_loadingPanel.FadeOut(_bootFadeSeconds));
        }
    }
}
