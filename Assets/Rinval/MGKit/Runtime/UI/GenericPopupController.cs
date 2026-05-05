using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Rinval.MSKit
{
    /// <summary>OK-only popup. PopupQueue can call Configure(title, body) before pushing; the OK button pops the panel and fires OnAcknowledged.</summary>
    [RequireComponent(typeof(UIPanel))]
    [AddComponentMenu("MGKit/Generic Popup Controller")]
    public class GenericPopupController : MonoBehaviour, IPopupReceiver
    {
        [Header("Bindings")]
        public TMP_Text titleText;
        public TMP_Text bodyText;
        public Button okButton;

        [Header("Default Event")]
        public UnityEvent OnAcknowledged;

        private void Awake()
        {
            if (okButton != null) okButton.onClick.AddListener(HandleOk);
        }

        public void Configure(string title, string body)
        {
            if (titleText != null && !string.IsNullOrEmpty(title)) titleText.text = title;
            if (bodyText != null && !string.IsNullOrEmpty(body)) bodyText.text = body;
        }

        public void OnPopupOpened(object payload)
        {
            // PopupQueue passes the payload in. Common shape: a (string title, string body) tuple, or a string body, or null.
            if (payload is System.ValueTuple<string, string> tuple) Configure(tuple.Item1, tuple.Item2);
            else if (payload is string s) Configure(null, s);
        }

        private void HandleOk()
        {
            try { OnAcknowledged?.Invoke(); }
            catch (System.Exception e) { MSLogger.Error($"GenericPopup.OnAcknowledged threw: {e}"); }
            if (UIManager.HasInstance) UIManager.Instance.Pop();
        }
    }
}
