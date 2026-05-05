using System.Collections;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Multi-currency wallet. Reads CurrencyConfig for known tags and starting balances; persists balances to PlayerPrefs. Add/Spend publish CurrencyChangedEvent so HUD displays update without holding a hard reference. Optional fromWorldPos parameter triggers a CoinFly visual from that point to the HUD anchor.</summary>
    [AddComponentMenu("MGKit/Currency Manager")]
    public class CurrencyManager : MonoBehaviour, IService
    {
        public static CurrencyManager Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        private const string PrefPrefix = "Rinval.MGKit.Currency.";

        [SerializeField] private CurrencyConfig _config;

        public string ServiceName => "CurrencyManager";
        public bool IsReady { get; private set; }
        public bool IsCritical => false;

        public CurrencyConfig Config { get => _config; set => _config = value; }

        public event System.Action<CoinFlyRequest> CoinFlyRequested;

        public struct CoinFlyRequest
        {
            public string Tag;
            public int Amount;
            public Vector3 FromWorldPos;
            public Camera FromCamera;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public IEnumerator Initialize()
        {
            // Seed any unset balances from CurrencyConfig.
            if (_config != null && _config.Entries != null)
            {
                for (int i = 0; i < _config.Entries.Length; i++)
                {
                    var e = _config.Entries[i];
                    if (string.IsNullOrEmpty(e.tag)) continue;
                    if (!PlayerPrefs.HasKey(PrefPrefix + e.tag))
                        PlayerPrefs.SetInt(PrefPrefix + e.tag, e.startingBalance);
                }
                PlayerPrefs.Save();
            }
            IsReady = true;
            yield break;
        }

        public void Shutdown() { IsReady = false; }

        public int Get(string tag)
        {
            if (string.IsNullOrEmpty(tag)) return 0;
            return PlayerPrefs.GetInt(PrefPrefix + tag, 0);
        }

        public void Add(string tag, int amount, Vector3? fromWorldPos = null, Camera fromCamera = null)
        {
            if (string.IsNullOrEmpty(tag) || amount == 0) return;
            int next = Mathf.Max(0, Get(tag) + amount);
            PlayerPrefs.SetInt(PrefPrefix + tag, next);
            PlayerPrefs.Save();
            EventBus.Publish(new CurrencyChangedEvent { Tag = tag, NewBalance = next, Delta = amount });
            if (fromWorldPos.HasValue)
            {
                var req = new CoinFlyRequest { Tag = tag, Amount = amount, FromWorldPos = fromWorldPos.Value, FromCamera = fromCamera != null ? fromCamera : Camera.main };
                try { CoinFlyRequested?.Invoke(req); }
                catch (System.Exception e) { MSLogger.Error($"CurrencyManager.CoinFlyRequested listener threw: {e}"); }
            }
        }

        public bool TrySpend(string tag, int amount)
        {
            if (string.IsNullOrEmpty(tag) || amount <= 0) return false;
            int cur = Get(tag);
            if (cur < amount) return false;
            int next = cur - amount;
            PlayerPrefs.SetInt(PrefPrefix + tag, next);
            PlayerPrefs.Save();
            EventBus.Publish(new CurrencyChangedEvent { Tag = tag, NewBalance = next, Delta = -amount });
            return true;
        }

        public void Set(string tag, int absoluteValue)
        {
            if (string.IsNullOrEmpty(tag)) return;
            int next = Mathf.Max(0, absoluteValue);
            int prev = Get(tag);
            PlayerPrefs.SetInt(PrefPrefix + tag, next);
            PlayerPrefs.Save();
            EventBus.Publish(new CurrencyChangedEvent { Tag = tag, NewBalance = next, Delta = next - prev });
        }
    }
}
