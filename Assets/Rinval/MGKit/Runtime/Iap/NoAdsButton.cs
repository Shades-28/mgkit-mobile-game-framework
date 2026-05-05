using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Rinval.MSKit
{
    /// <summary>Drop-on-button "Remove Ads" trigger. Hides itself if the entitlement is already granted. Buyers wire OnPurchaseRequested to their IAP plugin; on success, that plugin calls NoAdsEntitlement.Grant.</summary>
    [RequireComponent(typeof(Button))]
    [AddComponentMenu("MGKit/No Ads Button")]
    public class NoAdsButton : MonoBehaviour
    {
        public UnityEvent OnPurchaseRequested;

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(Trigger);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<NoAdsChangedEvent>(OnChanged);
            ApplyVisibility();
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<NoAdsChangedEvent>(OnChanged);
        }

        public void Trigger()
        {
            if (NoAdsEntitlement.IsRemoved) return;
            try { OnPurchaseRequested?.Invoke(); }
            catch (System.Exception e) { MSLogger.Error($"NoAdsButton.OnPurchaseRequested listener threw: {e}"); }
        }

        private void OnChanged(NoAdsChangedEvent e) { ApplyVisibility(); }

        private void ApplyVisibility()
        {
            gameObject.SetActive(!NoAdsEntitlement.IsRemoved);
        }
    }
}
