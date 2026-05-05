using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Rinval.MSKit
{
    public class MainThreadDispatcher : MonoBehaviour
    {
        private static MainThreadDispatcher _instance;
        private static readonly object _lock = new object();
        private static int _mainThreadId = -1;
        private readonly Queue<Action> _queue = new Queue<Action>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void CaptureMainThread()
        {
            _mainThreadId = Thread.CurrentThread.ManagedThreadId;
        }

        public static MainThreadDispatcher Instance
        {
            get
            {
                if (_instance != null) return _instance;
                if (_mainThreadId != -1 && Thread.CurrentThread.ManagedThreadId != _mainThreadId)
                {
                    throw new InvalidOperationException(
                        "MainThreadDispatcher.Instance was accessed from a background thread before " +
                        "it was initialized on the main thread. Touch MainThreadDispatcher.Instance " +
                        "once on the main thread at startup.");
                }
                lock (_lock)
                {
                    if (_instance != null) return _instance;
                    var go = new GameObject("Rinval.MGKit.MainThreadDispatcher");
                    _instance = go.AddComponent<MainThreadDispatcher>();
                    _mainThreadId = Thread.CurrentThread.ManagedThreadId;
                    if (Application.isPlaying) DontDestroyOnLoad(go);
                    return _instance;
                }
            }
        }

        public static void Enqueue(Action action)
        {
            if (action == null) return;
            var inst = Instance;
            lock (inst._queue)
            {
                inst._queue.Enqueue(action);
            }
        }

        public int PendingCount
        {
            get { lock (_queue) return _queue.Count; }
        }

        private void Update()
        {
            while (true)
            {
                Action next;
                lock (_queue)
                {
                    if (_queue.Count == 0) break;
                    next = _queue.Dequeue();
                }
                try { next?.Invoke(); }
                catch (Exception e) { MSLogger.Error($"MainThreadDispatcher action threw: {e}"); }
            }
        }

        public static void ResetForTests()
        {
            if (_instance == null) return;
            lock (_instance._queue) { _instance._queue.Clear(); }
        }
    }
}
