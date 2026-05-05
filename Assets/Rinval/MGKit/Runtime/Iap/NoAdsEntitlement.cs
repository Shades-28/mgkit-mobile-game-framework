using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>PlayerPrefs-backed flag that tracks whether the user purchased the "Remove Ads" entitlement. The kit does NOT include IAP wiring (Asset Store rule: no third-party SDK bundling). Buyers wire their preferred IAP plugin to call NoAdsEntitlement.Grant on successful purchase. Listeners subscribe to NoAdsChangedEvent to hide ad-related UI.</summary>
    public static class NoAdsEntitlement
    {
        private const string Key = "Rinval.MGKit.NoAds";

        public static bool IsRemoved => PlayerPrefs.GetInt(Key, 0) == 1;

        public static void Grant()
        {
            if (IsRemoved) return;
            PlayerPrefs.SetInt(Key, 1);
            PlayerPrefs.Save();
            EventBus.Publish(new NoAdsChangedEvent { IsRemoved = true });
        }

        public static void Revoke()
        {
            if (!IsRemoved) return;
            PlayerPrefs.SetInt(Key, 0);
            PlayerPrefs.Save();
            EventBus.Publish(new NoAdsChangedEvent { IsRemoved = false });
        }

        public static void ResetForTests()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
