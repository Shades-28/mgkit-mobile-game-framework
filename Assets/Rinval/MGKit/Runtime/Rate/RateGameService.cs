using System.Collections;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>IService wrapper around the static RateGameManager. Configures cooldown rules from RateGameConfig and records an app open at boot.</summary>
    [AddComponentMenu("MGKit/Rate Game Service")]
    public class RateGameService : MonoBehaviour, IService
    {
        public static RateGameService Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        [SerializeField] private RateGameConfig _config;

        public string ServiceName => "RateGameService";
        public bool IsReady { get; private set; }
        public bool IsCritical => false;

        public RateGameConfig Config { get => _config; set => _config = value; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public IEnumerator Initialize()
        {
            RateGameManager.Configure(_config);
            RateGameManager.RecordAppOpen();
            SessionTicker.EnsureRunning();
            IsReady = true;
            yield break;
        }

        public void Shutdown() { IsReady = false; }

        public void TryShow() => RateGameManager.TryShow();
    }
}
