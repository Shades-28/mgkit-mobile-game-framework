using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Priority queue of popups. Real games chain "you got mail" → "daily reward" → "rate us"; this manager makes sure they show one at a time, in priority order, without races. Dedupes by tag so the same popup queued twice only shows once.</summary>
    [AddComponentMenu("MGKit/Popup Queue")]
    public class PopupQueue : MonoBehaviour, IService
    {
        public static PopupQueue Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        [Tooltip("Same UIConfig used by UIManager — its popup library lives there.")]
        [SerializeField] private UIConfig _config;
        [SerializeField] private Transform _spawnRoot;

        public string ServiceName => "PopupQueue";
        public bool IsReady { get; private set; }
        public bool IsCritical => false;

        public UIConfig Config { get => _config; set => _config = value; }

        private struct PendingPopup
        {
            public string Tag;
            public int Priority;
            public object Payload;
        }

        private readonly List<PendingPopup> _queue = new List<PendingPopup>();
        private readonly HashSet<string> _enqueued = new HashSet<string>();
        private bool _showing;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public IEnumerator Initialize() { IsReady = true; yield break; }
        public void Shutdown() { _queue.Clear(); _enqueued.Clear(); IsReady = false; }

        public void Enqueue(string tag, int priority = 0, object payload = null)
        {
            if (string.IsNullOrEmpty(tag)) return;
            if (_enqueued.Contains(tag)) return;
            _enqueued.Add(tag);
            // Insertion sort by priority desc — list is short in practice, this beats heapifying.
            var pp = new PendingPopup { Tag = tag, Priority = priority, Payload = payload };
            int i = 0;
            while (i < _queue.Count && _queue[i].Priority >= priority) i++;
            _queue.Insert(i, pp);
            TryShowNext();
        }

        public bool IsShowing => _showing;
        public int PendingCount => _queue.Count;

        private void TryShowNext()
        {
            if (_showing || _queue.Count == 0 || !UIManager.HasInstance) return;
            var next = _queue[0];
            _queue.RemoveAt(0);
            _enqueued.Remove(next.Tag);
            _showing = true;
            StartCoroutine(ShowRoutine(next));
        }

        private IEnumerator ShowRoutine(PendingPopup pending)
        {
            if (_config == null || !_config.TryGet(pending.Tag, out var entry) || entry.prefab == null)
            {
                MSLogger.Warn($"PopupQueue: prefab for tag '{pending.Tag}' not found in UIConfig");
                _showing = false;
                TryShowNext();
                yield break;
            }
            var go = Instantiate(entry.prefab, _spawnRoot != null ? _spawnRoot : transform);
            var panel = go.GetComponent<UIPanel>();
            if (panel == null)
            {
                MSLogger.Warn($"PopupQueue: prefab '{pending.Tag}' has no UIPanel");
                Destroy(go);
                _showing = false;
                TryShowNext();
                yield break;
            }
            UIManager.Instance.Register(panel);
            // Forward payload to a listener if it implements IPopupReceiver.
            var receiver = go.GetComponent<IPopupReceiver>();
            if (receiver != null) receiver.OnPopupOpened(pending.Payload);
            yield return UIManager.Instance.Push(panel);
            // Wait until panel is dismissed.
            while (panel != null && panel.IsShown) yield return null;
            UIManager.Instance.Unregister(panel);
            if (go != null) Destroy(go);
            _showing = false;
            TryShowNext();
        }
    }

    public interface IPopupReceiver
    {
        void OnPopupOpened(object payload);
    }
}
