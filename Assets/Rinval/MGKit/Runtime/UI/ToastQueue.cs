using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Spawns and animates pooled toasts. Drop the prefab + ToastQueue on a Canvas (or use the prefab) and call ToastQueue.Instance.Show(text, severity). Mobile-optimized: pooled, single Canvas, raycasts disabled on the toast itself.</summary>
    [AddComponentMenu("MGKit/Toast Queue")]
    public class ToastQueue : MonoBehaviour
    {
        public static ToastQueue Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        [SerializeField] private Toast _toastPrefab;
        [SerializeField] private RectTransform _spawnRoot;
        [SerializeField, Min(0.5f)] private float _displaySeconds = 2.5f;
        [SerializeField, Min(0.05f)] private float _fadeSeconds = 0.25f;
        [SerializeField, Min(1)] private int _prewarm = 3;

        private ObjectPool<Toast> _pool;
        private readonly Queue<(string text, ToastSeverity sev)> _queue = new Queue<(string, ToastSeverity)>();
        private bool _showing;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (_toastPrefab != null)
                _pool = new ObjectPool<Toast>(_toastPrefab, _spawnRoot != null ? _spawnRoot : (RectTransform)transform, _prewarm);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public void Show(string text, ToastSeverity severity = ToastSeverity.Info)
        {
            if (string.IsNullOrEmpty(text) || _pool == null) return;
            _queue.Enqueue((text, severity));
            if (!_showing) StartCoroutine(DrainRoutine());
        }

        private IEnumerator DrainRoutine()
        {
            _showing = true;
            while (_queue.Count > 0)
            {
                var (text, sev) = _queue.Dequeue();
                var toast = _pool.Get();
                toast.transform.SetAsLastSibling();
                toast.Configure(text, sev);
                yield return toast.Play(_displaySeconds, _fadeSeconds);
                _pool.Return(toast);
            }
            _showing = false;
        }
    }
}
