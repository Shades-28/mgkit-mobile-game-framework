using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Rinval.MSKit
{
    /// <summary>Drop-on-button "Manage Privacy / Consent" trigger. Re-opens the consent popup so users can change their GDPR / personalization choice. Required for analytics policy compliance — every game with analytics must surface a way to revisit consent.</summary>
    [RequireComponent(typeof(Button))]
    [AddComponentMenu("MGKit/Consent Manage Button")]
    public class ConsentManageButton : MonoBehaviour
    {
        [Tooltip("Optional reference to a ConsentPopupController in the scene. If null, a search is performed.")]
        [SerializeField] private ConsentPopupController _popup;

        [Header("Events")]
        public UnityEvent OnPopupOpened;

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(Trigger);
        }

        public void Trigger()
        {
            if (_popup == null) _popup = FindObjectOfType<ConsentPopupController>(true);
            if (_popup == null)
            {
                MSLogger.Warn("ConsentManageButton: no ConsentPopupController found in scene");
                return;
            }
            _popup.Show();
            OnPopupOpened?.Invoke();
        }
    }
}
