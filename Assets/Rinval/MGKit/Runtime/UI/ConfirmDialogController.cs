using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Rinval.MSKit
{
    /// <summary>Reusable Yes/No dialog. Buyer calls Configure(title, body, onYes, onNo) before pushing it, OR wires the UnityEvents in the prefab inspector for static use. Both buttons pop the panel after firing their event.</summary>
    [RequireComponent(typeof(UIPanel))]
    [AddComponentMenu("MGKit/Confirm Dialog Controller")]
    public class ConfirmDialogController : MonoBehaviour
    {
        [Header("Bindings")]
        public TMP_Text titleText;
        public TMP_Text bodyText;
        public Button yesButton;
        public Button noButton;

        [Header("Default Events (used when Configure isn't called)")]
        public UnityEvent OnYes;
        public UnityEvent OnNo;

        private System.Action _runtimeYes;
        private System.Action _runtimeNo;

        private void Awake()
        {
            if (yesButton != null) yesButton.onClick.AddListener(HandleYes);
            if (noButton != null) noButton.onClick.AddListener(HandleNo);
        }

        public void Configure(string title, string body, System.Action onYes = null, System.Action onNo = null)
        {
            if (titleText != null) titleText.text = title;
            if (bodyText != null) bodyText.text = body;
            _runtimeYes = onYes;
            _runtimeNo = onNo;
        }

        private void HandleYes()
        {
            try { _runtimeYes?.Invoke(); OnYes?.Invoke(); }
            catch (System.Exception e) { MSLogger.Error($"ConfirmDialog.OnYes threw: {e}"); }
            ClearAndPop();
        }

        private void HandleNo()
        {
            try { _runtimeNo?.Invoke(); OnNo?.Invoke(); }
            catch (System.Exception e) { MSLogger.Error($"ConfirmDialog.OnNo threw: {e}"); }
            ClearAndPop();
        }

        private void ClearAndPop()
        {
            _runtimeYes = null;
            _runtimeNo = null;
            if (UIManager.HasInstance) UIManager.Instance.Pop();
        }
    }
}
