using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit
{
    /// <summary>Wires the SettingsPanel UI to the live state of AudioManager + HapticManager. Sliders push their values into the kit on every change so the player hears the volume change immediately. On panel show, the controls are seeded from the current values so they always reflect reality.</summary>
    [RequireComponent(typeof(UIPanel))]
    [AddComponentMenu("MGKit/Settings Panel Controller")]
    public class SettingsPanelController : MonoBehaviour
    {
        [Header("Sliders")]
        public Slider sfxSlider;
        public Slider musicSlider;

        [Header("Toggle")]
        public Toggle hapticsToggle;

        [Header("Buttons")]
        public Button closeButton;

        private UIPanel _panel;

        private void Awake()
        {
            _panel = GetComponent<UIPanel>();
            if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(OnSfxChanged);
            if (musicSlider != null) musicSlider.onValueChanged.AddListener(OnMusicChanged);
            if (hapticsToggle != null) hapticsToggle.onValueChanged.AddListener(OnHapticsChanged);
            if (closeButton != null) closeButton.onClick.AddListener(OnClose);
        }

        private void OnEnable()
        {
            // Seed UI from current state every time the panel opens.
            if (sfxSlider != null && AudioManager.HasInstance) sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SfxVolume);
            if (musicSlider != null && AudioManager.HasInstance) musicSlider.SetValueWithoutNotify(AudioManager.Instance.MusicVolume);
            if (hapticsToggle != null && HapticManager.HasInstance) hapticsToggle.SetIsOnWithoutNotify(HapticManager.Instance.Enabled);
        }

        private void OnSfxChanged(float v)
        {
            if (AudioManager.HasInstance) AudioManager.Instance.SfxVolume = v;
        }

        private void OnMusicChanged(float v)
        {
            if (AudioManager.HasInstance) AudioManager.Instance.MusicVolume = v;
        }

        private void OnHapticsChanged(bool on)
        {
            if (HapticManager.HasInstance) HapticManager.Instance.Enabled = on;
        }

        private void OnClose()
        {
            if (UIManager.HasInstance) UIManager.Instance.Pop();
        }
    }
}
