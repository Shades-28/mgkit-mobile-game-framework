using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Drop alongside a UIPanel to auto-register it with UIManager.Instance on Awake. Saves boilerplate in scene-authored panels. For runtime-spawned panels, register manually via UIManager.Instance.Register.</summary>
    [RequireComponent(typeof(UIPanel))]
    [AddComponentMenu("MGKit/UI Panel Auto Register")]
    public class UIPanelAutoRegister : MonoBehaviour
    {
        private UIPanel _panel;

        private void Awake()
        {
            _panel = GetComponent<UIPanel>();
        }

        private void Start()
        {
            // Start runs after MGKitBootstrap has had a chance to spawn UIManager.
            if (UIManager.HasInstance) UIManager.Instance.Register(_panel);
        }

        private void OnDestroy()
        {
            if (UIManager.HasInstance) UIManager.Instance.Unregister(_panel);
        }
    }
}
