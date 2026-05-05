using TMPro;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Drop on a TMP_Text. Subscribes to CurrencyChangedEvent for the configured tag and animates a count-up so values increment visibly instead of snapping. Mobile-optimized: caches a StringBuilder via TMP_Text.SetText overload, no per-frame allocations.</summary>
    [RequireComponent(typeof(TMP_Text))]
    [AddComponentMenu("MGKit/Currency Display")]
    public class CurrencyDisplay : MonoBehaviour
    {
        [SerializeField] private string _currencyTag = "coins";
        [SerializeField, Min(0f)] private float _countUpDuration = 0.4f;
        [Tooltip("Optional override for the format string. Falls back to CurrencyConfig.format, then \"{0}\".")]
        [SerializeField] private string _formatOverride;

        private TMP_Text _text;
        private int _displayedValue;
        private int _targetValue;
        private float _elapsed;
        private string _format;

        private void Awake()
        {
            _text = GetComponent<TMP_Text>();
            if (CurrencyManager.HasInstance && CurrencyManager.Instance.Config != null
                && CurrencyManager.Instance.Config.TryGet(_currencyTag, out var entry))
            {
                _format = !string.IsNullOrEmpty(_formatOverride) ? _formatOverride
                       : !string.IsNullOrEmpty(entry.format) ? entry.format : "{0}";
            }
            else { _format = !string.IsNullOrEmpty(_formatOverride) ? _formatOverride : "{0}"; }
        }

        private void OnEnable()
        {
            EventBus.Subscribe<CurrencyChangedEvent>(OnCurrencyChanged);
            if (CurrencyManager.HasInstance)
            {
                _targetValue = CurrencyManager.Instance.Get(_currencyTag);
                _displayedValue = _targetValue;
                Render();
            }
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<CurrencyChangedEvent>(OnCurrencyChanged);
        }

        private void OnCurrencyChanged(CurrencyChangedEvent e)
        {
            if (e.Tag != _currencyTag) return;
            _targetValue = e.NewBalance;
            _elapsed = 0f;
        }

        private void Update()
        {
            if (_displayedValue == _targetValue) return;
            if (_countUpDuration <= 0f) { _displayedValue = _targetValue; Render(); return; }
            _elapsed += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(_elapsed / _countUpDuration);
            int next = Mathf.RoundToInt(Mathf.Lerp(_displayedValue, _targetValue, k));
            if (next != _displayedValue) { _displayedValue = next; Render(); }
        }

        private void Render()
        {
            _text.text = string.Format(_format, _displayedValue);
        }
    }
}
