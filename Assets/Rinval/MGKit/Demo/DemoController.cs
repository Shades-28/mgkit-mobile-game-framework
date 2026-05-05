using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit.Demo
{
    /// <summary>Wires demo-scene buttons to every MGKit subsystem so reviewers can exercise the kit in one click. Also subscribes to EventBus events and renders them in the status area so buyers see the cross-system communication working.</summary>
    [AddComponentMenu("MGKit/Demo/Demo Controller")]
    public class DemoController : MonoBehaviour
    {
        [Header("Status display")]
        public TMP_Text statusLine;
        public TMP_Text eventLogLine;

        [Header("Buttons — Audio / Haptics / Rate / Consent")]
        public Button playSfxBtn;
        public Button playMusicBtn;
        public Button hapticLightBtn;
        public Button hapticHeavyBtn;
        public Button rateBtn;
        public Button manageConsentBtn;

        [Header("Buttons — Currency")]
        public Button addCoinsBtn;
        public Button spendCoinsBtn;
        public Button addGemsBtn;
        public Button coinFlyBtn;

        [Header("Buttons — UI / Popups")]
        public Button openPausePanelBtn;
        public Button openSettingsPanelBtn;
        public Button openResultPanelBtn;
        public Button enqueuePopupsBtn;
        public Button toastInfoBtn;
        public Button toastSuccessBtn;
        public Button toastErrorBtn;

        [Header("Buttons — Game / Daily / Scene / Connectivity / NoAds")]
        public Button cycleGameStateBtn;
        public Button reloadSceneBtn;
        public Button toggleOfflineBtn;
        public Button grantNoAdsBtn;
        public Button revokeNoAdsBtn;

        [Header("Audio Clips (drag your own)")]
        public AudioClip sfxClip;
        public AudioClip musicClip;

        [Header("References")]
        public ConsentPopupController consentPopup;
        [Tooltip("Optional anchor used as the world position for CoinFly. Falls back to this transform.")]
        public RectTransform coinFlyOriginRect;

        // -- internal --
        private static readonly string[] _gameStateCycle = { "Boot", "MainMenu", "Gameplay", "Pause", "Win", "MainMenu" };
        private int _gameStateIdx = 0;
        private bool _fakeOffline;
        private string _lastEventText = "";

        private void Start()
        {
            WireButtons();
            SubscribeEvents();
            RegisterDefaultGameStates();
            RefreshStatus();
        }

        private void OnDestroy()
        {
            UnsubscribeEvents();
            ConnectivityGuard.OverrideForTests(null);
        }

        private void Update() { RefreshStatus(); }

        // -- wiring --

        private void WireButtons()
        {
            Wire(playSfxBtn, () => { if (AudioManager.HasInstance) AudioManager.Instance.PlaySfx(sfxClip); LogAction("Played SFX clip"); });
            Wire(playMusicBtn, () => { if (AudioManager.HasInstance) AudioManager.Instance.PlayMusicClip(musicClip); LogAction("Started music with crossfade"); });
            Wire(hapticLightBtn, () => { if (HapticManager.HasInstance) HapticManager.Instance.Light(); LogAction("Haptic Light"); });
            Wire(hapticHeavyBtn, () => { if (HapticManager.HasInstance) HapticManager.Instance.Heavy(); LogAction("Haptic Heavy"); });
            Wire(rateBtn, () => { RateGameManager.TryShow(); LogAction($"Rate prompt: shownCount={RateGameManager.ShownCount}"); });
            Wire(manageConsentBtn, () =>
            {
                if (consentPopup == null) consentPopup = FindObjectOfType<ConsentPopupController>(true);
                if (consentPopup != null) { consentPopup.Show(); LogAction("Reopened consent popup"); }
                else LogAction("Consent popup not found");
            });

            Wire(addCoinsBtn, () => { if (CurrencyManager.HasInstance) { CurrencyManager.Instance.Add("coins", 25); LogAction("Added 25 coins"); } });
            Wire(spendCoinsBtn, () =>
            {
                if (!CurrencyManager.HasInstance) return;
                bool ok = CurrencyManager.Instance.TrySpend("coins", 10);
                LogAction(ok ? "Spent 10 coins" : "Spend failed (insufficient)");
            });
            Wire(addGemsBtn, () => { if (CurrencyManager.HasInstance) { CurrencyManager.Instance.Add("gems", 5); LogAction("Added 5 gems"); } });
            Wire(coinFlyBtn, () =>
            {
                if (!CurrencyManager.HasInstance) return;
                Vector3 origin = coinFlyOriginRect != null ? coinFlyOriginRect.position : transform.position;
                CurrencyManager.Instance.Add("coins", 50, fromWorldPos: origin);
                LogAction("Spawned 50 coins with fly-to-HUD");
            });

            Wire(openPausePanelBtn, () => PushPanel("PausePanel"));
            Wire(openSettingsPanelBtn, () => PushPanel("SettingsPanel"));
            Wire(openResultPanelBtn, () =>
            {
                if (!UIManager.HasInstance || !UIManager.Instance.TryGet("ResultPanel", out var p))
                {
                    LogAction("ResultPanel not registered");
                    return;
                }
                if (p is ResultPanel rp) { rp.Show(ResultMode.Win, starsEarned: 3, rewardAmount: 100, currencyTag: "coins"); LogAction("Showed Result panel (Win, 3 stars, +100 coins)"); }
                else LogAction("Registered panel is not a ResultPanel");
            });
            Wire(enqueuePopupsBtn, () =>
            {
                if (!PopupQueue.HasInstance) { LogAction("PopupQueue not in scene"); return; }
                PopupQueue.Instance.Enqueue("info_popup", priority: 0);
                PopupQueue.Instance.Enqueue("urgent_popup", priority: 10);
                PopupQueue.Instance.Enqueue("info_popup", priority: 5); // dedup test — same tag
                LogAction("Queued 3 popups (priority 0/10/dup) - urgent shows first, dup ignored");
            });
            Wire(toastInfoBtn, () => ShowToast("Saved your progress.", ToastSeverity.Info));
            Wire(toastSuccessBtn, () => ShowToast("Level complete!", ToastSeverity.Success));
            Wire(toastErrorBtn, () => ShowToast("Network error - retrying", ToastSeverity.Error));

            Wire(cycleGameStateBtn, CycleGameState);
            Wire(reloadSceneBtn, () =>
            {
                if (!SceneFlowManager.HasInstance) { LogAction("SceneFlowManager not in scene"); return; }
                SceneFlowManager.Instance.Reload();
                LogAction("Reloaded scene with overlay choreography");
            });
            Wire(toggleOfflineBtn, () =>
            {
                _fakeOffline = !_fakeOffline;
                ConnectivityGuard.OverrideForTests(_fakeOffline ? (System.Func<bool>)(() => false) : null);
                LogAction(_fakeOffline ? "Simulated OFFLINE - banner will slide down" : "Simulated ONLINE - banner will slide up");
            });
            Wire(grantNoAdsBtn, () => { NoAdsEntitlement.Grant(); LogAction("No-ads granted"); });
            Wire(revokeNoAdsBtn, () => { NoAdsEntitlement.Revoke(); LogAction("No-ads revoked"); });
        }

        private static void Wire(Button btn, System.Action handler)
        {
            if (btn == null) return;
            btn.onClick.AddListener(() => handler());
        }

        private void PushPanel(string panelId)
        {
            if (!UIManager.HasInstance) { LogAction("UIManager not in scene"); return; }
            if (!UIManager.Instance.TryGet(panelId, out _)) { LogAction($"Panel '{panelId}' not registered"); return; }
            UIManager.Instance.Push(panelId);
            LogAction($"Pushed {panelId}");
        }

        private void ShowToast(string text, ToastSeverity sev)
        {
            if (ToastQueue.HasInstance) { ToastQueue.Instance.Show(text, sev); LogAction($"Toast ({sev}): {text}"); }
            else LogAction("ToastQueue not in scene");
        }

        // -- game state --

        private void RegisterDefaultGameStates()
        {
            if (!GameManager.HasInstance) return;
            GameManager.Instance.RegisterState(new BootState());
            GameManager.Instance.RegisterState(new MainMenuState());
            GameManager.Instance.RegisterState(new GameplayState());
            GameManager.Instance.RegisterState(new PauseState());
            GameManager.Instance.RegisterState(new WinState());
        }

        private void CycleGameState()
        {
            if (!GameManager.HasInstance) { LogAction("GameManager not in scene"); return; }
            _gameStateIdx = (_gameStateIdx + 1) % _gameStateCycle.Length;
            string id = _gameStateCycle[_gameStateIdx];
            GameManager.Instance.TransitionTo(id);
            LogAction($"Game state -> {id}");
        }

        // -- event subscriptions for the status display --

        private void SubscribeEvents()
        {
            EventBus.Subscribe<CurrencyChangedEvent>(OnCurrencyChanged);
            EventBus.Subscribe<GameStateChangedEvent>(OnGameStateChanged);
            EventBus.Subscribe<PanelShownEvent>(OnPanelShown);
            EventBus.Subscribe<PanelHiddenEvent>(OnPanelHidden);
            EventBus.Subscribe<NoAdsChangedEvent>(OnNoAdsChanged);
            EventBus.Subscribe<ConnectivityChangedEvent>(OnConnectivityChanged);
            EventBus.Subscribe<SceneTransitionStartedEvent>(OnSceneTransitionStarted);
            EventBus.Subscribe<SceneTransitionCompletedEvent>(OnSceneTransitionCompleted);
        }

        private void UnsubscribeEvents()
        {
            EventBus.Unsubscribe<CurrencyChangedEvent>(OnCurrencyChanged);
            EventBus.Unsubscribe<GameStateChangedEvent>(OnGameStateChanged);
            EventBus.Unsubscribe<PanelShownEvent>(OnPanelShown);
            EventBus.Unsubscribe<PanelHiddenEvent>(OnPanelHidden);
            EventBus.Unsubscribe<NoAdsChangedEvent>(OnNoAdsChanged);
            EventBus.Unsubscribe<ConnectivityChangedEvent>(OnConnectivityChanged);
            EventBus.Unsubscribe<SceneTransitionStartedEvent>(OnSceneTransitionStarted);
            EventBus.Unsubscribe<SceneTransitionCompletedEvent>(OnSceneTransitionCompleted);
        }

        private void OnCurrencyChanged(CurrencyChangedEvent e) { _lastEventText = $"CurrencyChanged: {e.Tag} {e.Delta:+0;-#} -> {e.NewBalance}"; }
        private void OnGameStateChanged(GameStateChangedEvent e) { _lastEventText = $"GameStateChanged: {e.PreviousStateId ?? "(none)"} -> {e.NewStateId}"; }
        private void OnPanelShown(PanelShownEvent e) { _lastEventText = $"PanelShown: {e.PanelId}"; }
        private void OnPanelHidden(PanelHiddenEvent e) { _lastEventText = $"PanelHidden: {e.PanelId}"; }
        private void OnNoAdsChanged(NoAdsChangedEvent e) { _lastEventText = $"NoAdsChanged: removed={e.IsRemoved}"; }
        private void OnConnectivityChanged(ConnectivityChangedEvent e) { _lastEventText = $"ConnectivityChanged: online={e.IsOnline}"; }
        private void OnSceneTransitionStarted(SceneTransitionStartedEvent e) { _lastEventText = $"SceneTransitionStarted: {e.FromScene} -> {e.ToScene}"; }
        private void OnSceneTransitionCompleted(SceneTransitionCompletedEvent e) { _lastEventText = $"SceneTransitionCompleted: -> {e.ToScene}"; }

        // -- status rendering --

        private void LogAction(string s)
        {
            _lastEventText = s;
            MSLogger.Log($"Demo: {s}");
        }

        private void RefreshStatus()
        {
            if (statusLine != null)
            {
                int coins = CurrencyManager.HasInstance ? CurrencyManager.Instance.Get("coins") : 0;
                int gems = CurrencyManager.HasInstance ? CurrencyManager.Instance.Get("gems") : 0;
                string state = GameManager.HasInstance ? (GameManager.Instance.CurrentStateId ?? "(none)") : "-";
                bool online = ConnectivityWatcher.IsOnline;
                bool noAds = NoAdsEntitlement.IsRemoved;
                string topPanel = (UIManager.HasInstance && UIManager.Instance.Top != null) ? UIManager.Instance.Top.PanelId : "(none)";
                statusLine.text =
                    $"locale={LocaleDetector.TwoLetterCode}  firstLaunch={FirstLaunch.IsFirstLaunch}  online={online}  noAds={noAds}\n" +
                    $"state={state}  topPanel={topPanel}  coins={coins}  gems={gems}";
            }
            if (eventLogLine != null) eventLogLine.text = _lastEventText;
        }
    }
}
