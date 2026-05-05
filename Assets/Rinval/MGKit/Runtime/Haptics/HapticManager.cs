using System.Collections;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Tag-driven haptic service. One HapticConfig holds the global enabled flag and the tag→preset map.</summary>
    [AddComponentMenu("MGKit/Haptic Manager")]
    public class HapticManager : MonoBehaviour, IService
    {
        public static HapticManager Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        [SerializeField] private HapticConfig _config;

        public string ServiceName => "HapticManager";
        public bool IsReady { get; private set; }
        public bool IsCritical => false;

        public HapticConfig Config { get => _config; set => _config = value; }
        public bool Enabled
        {
            get => _config != null && _config.enabled;
            set { if (_config != null) _config.enabled = value; }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public IEnumerator Initialize() { IsReady = true; yield break; }
        public void Shutdown() { IsReady = false; }

        public void Play(string tag)
        {
            if (!Enabled) return;
            if (_config == null || !_config.TryGet(tag, out var entry))
            {
                MSLogger.Warn($"HapticManager: tag '{tag}' not in config");
                return;
            }
            Trigger(entry.preset);
        }

        public void Light() { if (Enabled) Trigger(HapticPreset.Light); }
        public void Medium() { if (Enabled) Trigger(HapticPreset.Medium); }
        public void Heavy() { if (Enabled) Trigger(HapticPreset.Heavy); }

        private static void Trigger(HapticPreset preset)
        {
            _ = preset;
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            try { Handheld.Vibrate(); }
            catch (System.Exception e) { MSLogger.Warn($"HapticManager: Handheld.Vibrate threw: {e.Message}"); }
#endif
        }
    }
}
