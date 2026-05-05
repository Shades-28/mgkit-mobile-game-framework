using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Central UI service. Maintains a stack of panels (top is the active one), routes the Android back button to whichever top panel consumes it, and runs show/hide animations against the UIConfig defaults. Panels register themselves on Awake so the manager can resolve them by id without a scene scan.</summary>
    [AddComponentMenu("MGKit/UI Manager")]
    [DefaultExecutionOrder(-800)]
    public class UIManager : MonoBehaviour, IService
    {
        public static UIManager Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        [SerializeField] private UIConfig _config;
        [SerializeField] private bool _handleBackButton = true;

        public string ServiceName => "UIManager";
        public bool IsReady { get; private set; }
        public bool IsCritical => false;

        public UIConfig Config { get => _config; set => _config = value; }

        private readonly Dictionary<string, UIPanel> _registry = new Dictionary<string, UIPanel>();
        private readonly List<UIPanel> _stack = new List<UIPanel>();

        public IReadOnlyList<UIPanel> Stack => _stack;
        public UIPanel Top => _stack.Count > 0 ? _stack[_stack.Count - 1] : null;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public IEnumerator Initialize()
        {
            IsReady = true;
            yield break;
        }

        public void Shutdown()
        {
            _stack.Clear();
            _registry.Clear();
            IsReady = false;
        }

        public void Register(UIPanel panel)
        {
            if (panel == null || string.IsNullOrEmpty(panel.PanelId)) return;
            _registry[panel.PanelId] = panel;
            if (!panel.IsShown)
            {
                var cg = panel.GetComponent<CanvasGroup>();
                if (cg != null) cg.alpha = 0f;
                panel.gameObject.SetActive(false);
            }
        }

        public void Unregister(UIPanel panel)
        {
            if (panel == null) return;
            _registry.Remove(panel.PanelId);
            _stack.Remove(panel);
        }

        public bool TryGet(string id, out UIPanel panel)
        {
            return _registry.TryGetValue(id ?? string.Empty, out panel);
        }

        public Coroutine Push(string id, bool animate = true)
        {
            if (!_registry.TryGetValue(id ?? string.Empty, out var panel))
            {
                MSLogger.Warn($"UIManager: panel '{id}' not registered");
                return null;
            }
            return Push(panel, animate);
        }

        public Coroutine Push(UIPanel panel, bool animate = true)
        {
            if (panel == null) return null;
            if (_stack.Contains(panel)) _stack.Remove(panel);
            _stack.Add(panel);
            return StartCoroutine(panel.Show(_config, animate));
        }

        public Coroutine Pop(bool animate = true)
        {
            if (_stack.Count == 0) return null;
            var top = _stack[_stack.Count - 1];
            _stack.RemoveAt(_stack.Count - 1);
            return StartCoroutine(top.Hide(_config, animate));
        }

        public void PopAll(bool animate = true)
        {
            for (int i = _stack.Count - 1; i >= 0; i--)
                StartCoroutine(_stack[i].Hide(_config, animate));
            _stack.Clear();
        }

        private void Update()
        {
            if (!_handleBackButton) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                var top = Top;
                if (top != null && top.ConsumesBackButton) Pop();
            }
        }
    }
}
