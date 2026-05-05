using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Rinval.MSKit
{
    /// <summary>Wires the PausePanel buttons. Resume pops the panel (universal). Settings pushes SettingsPanel onto the UIManager stack. Restart and MainMenu fire UnityEvents — buyer wires their scene loaders since "Main Menu" / "Restart" are game-specific.</summary>
    [RequireComponent(typeof(UIPanel))]
    [AddComponentMenu("MGKit/Pause Panel Controller")]
    public class PausePanelController : MonoBehaviour
    {
        [Header("Buttons")]
        public Button resumeButton;
        public Button restartButton;
        public Button settingsButton;
        public Button mainMenuButton;

        [Tooltip("Optional id of a SettingsPanel registered with UIManager. If empty, the Settings button does nothing.")]
        public string settingsPanelId = "SettingsPanel";

        [Header("Game state integration")]
        [Tooltip("If true, Resume transitions GameManager from PauseState back to the previous state (and unfreezes Time.timeScale). Set false if you manage pause yourself.")]
        public bool autoResumeFromPauseState = true;
        [Tooltip("State id to transition to on Resume when leaving PauseState. Defaults to Gameplay.")]
        public string resumeStateId = "Gameplay";

        [Header("Game-specific events")]
        public UnityEvent OnRestartRequested;
        public UnityEvent OnMainMenuRequested;

        private UIPanel _panel;

        private void Awake()
        {
            _panel = GetComponent<UIPanel>();
            if (resumeButton != null) resumeButton.onClick.AddListener(OnResume);
            if (restartButton != null) restartButton.onClick.AddListener(OnRestart);
            if (settingsButton != null) settingsButton.onClick.AddListener(OnSettings);
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenu);
        }

        private void OnResume()
        {
            if (autoResumeFromPauseState && GameManager.HasInstance && GameManager.Instance.CurrentStateId == "Pause" && GameManager.Instance.HasState(resumeStateId))
                GameManager.Instance.TransitionTo(resumeStateId);
            if (UIManager.HasInstance) UIManager.Instance.Pop();
        }

        private void OnRestart()
        {
            try { OnRestartRequested?.Invoke(); }
            catch (System.Exception e) { MSLogger.Error($"PausePanelController.OnRestartRequested listener threw: {e}"); }
            if (UIManager.HasInstance) UIManager.Instance.Pop();
        }

        private void OnSettings()
        {
            if (string.IsNullOrEmpty(settingsPanelId)) return;
            if (!UIManager.HasInstance) return;
            UIManager.Instance.Push(settingsPanelId);
        }

        private void OnMainMenu()
        {
            try { OnMainMenuRequested?.Invoke(); }
            catch (System.Exception e) { MSLogger.Error($"PausePanelController.OnMainMenuRequested listener threw: {e}"); }
            if (UIManager.HasInstance) UIManager.Instance.PopAll();
        }
    }
}
