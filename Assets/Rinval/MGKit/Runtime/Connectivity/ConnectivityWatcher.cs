using System;
using System.Collections;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Polls Application.internetReachability and raises Online/Offline transition events. Also publishes ConnectivityChangedEvent on the EventBus so panels can react without holding a hard reference. Lighter than a full reachability library; sufficient for "show offline banner" UX.</summary>
    [AddComponentMenu("MGKit/Connectivity Watcher")]
    public class ConnectivityWatcher : MonoBehaviour, IService
    {
        private static ConnectivityWatcher _instance;
        public static event Action<bool> OnlineChanged; // true = online
        public static bool HasInstance => _instance != null;

        public static bool IsOnline { get; private set; } = true;

        [SerializeField, Min(0.5f)] private float _pollInterval = 2f;
        private float _nextPoll;

        public string ServiceName => "ConnectivityWatcher";
        public bool IsReady { get; private set; }
        public bool IsCritical => false;

        public static ConnectivityWatcher Instance => _instance;

        public static void EnsureRunning()
        {
            if (_instance != null) return;
            var go = new GameObject("Rinval.MGKit.ConnectivityWatcher");
            if (Application.isPlaying) DontDestroyOnLoad(go);
            _instance = go.AddComponent<ConnectivityWatcher>();
        }

        public static void SetPollInterval(float seconds)
        {
            if (_instance != null) _instance._pollInterval = Mathf.Max(0.5f, seconds);
        }

        private void Awake()
        {
            if (_instance != null && _instance != this) { Destroy(gameObject); return; }
            _instance = this;
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        public IEnumerator Initialize()
        {
            IsOnline = ConnectivityGuard.IsOnline();
            _nextPoll = Time.unscaledTime + _pollInterval;
            IsReady = true;
            yield break;
        }

        public void Shutdown() { IsReady = false; }

        private void Update()
        {
            if (Time.unscaledTime < _nextPoll) return;
            _nextPoll = Time.unscaledTime + _pollInterval;
            var nowOnline = ConnectivityGuard.IsOnline();
            if (nowOnline == IsOnline) return;
            IsOnline = nowOnline;
            try { OnlineChanged?.Invoke(nowOnline); }
            catch (Exception e) { MSLogger.Error($"ConnectivityWatcher.OnlineChanged listener threw: {e}"); }
            EventBus.Publish(new ConnectivityChangedEvent { IsOnline = nowOnline });
        }
    }

}
