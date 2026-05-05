using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rinval.MSKit
{
    /// <summary>Async scene loading with a configurable minimum visible duration so the loading screen never flashes. Single-flight: overlapping load requests are rejected with a warning rather than queued, since simultaneous SceneManager.LoadSceneAsync calls produce undefined behavior.</summary>
    public static class SceneLoader
    {
        public static float MinLoadingSeconds = 1.5f;
        public static event Action<float> ProgressChanged;
        public static event Action<string> Loaded;
        private static bool _loading;

        public class Handle
        {
            public bool IsDone;
            public float Progress;
        }

        public static Handle LoadAsync(string sceneName, SceneTransition transition, LoadSceneMode mode = LoadSceneMode.Single)
        {
            var h = new Handle();
            if (_loading)
            {
                MSLogger.Warn($"SceneLoader: rejected overlapping load of {sceneName}");
                h.IsDone = true;
                return h;
            }
            _loading = true;
            CoroutineRunner.Run(LoadRoutine(sceneName, transition, mode, h));
            return h;
        }

        private static IEnumerator LoadRoutine(string sceneName, SceneTransition transition, LoadSceneMode mode, Handle h)
        {
            float started = Time.realtimeSinceStartup;
            var op = SceneManager.LoadSceneAsync(sceneName, mode);
            if (op == null)
            {
                MSLogger.Error($"SceneLoader: SceneManager.LoadSceneAsync returned null for '{sceneName}'. Is the scene in Build Settings?");
                h.IsDone = true;
                _loading = false;
                yield break;
            }
            op.allowSceneActivation = false;
            // AsyncOperation.progress maxes at 0.9 while waiting for activation; normalize to 0..1.
            while (op.progress < 0.9f)
            {
                h.Progress = Mathf.Clamp01(op.progress / 0.9f);
                ProgressChanged?.Invoke(h.Progress);
                yield return null;
            }
            float elapsed = Time.realtimeSinceStartup - started;
            float remaining = MinLoadingSeconds - elapsed;
            if (remaining > 0f) yield return new WaitForSecondsRealtime(remaining);
            op.allowSceneActivation = true;
            while (!op.isDone) yield return null;
            SceneHistory.Push(sceneName);
            h.Progress = 1f;
            h.IsDone = true;
            ProgressChanged?.Invoke(1f);
            try { Loaded?.Invoke(sceneName); }
            catch (Exception e) { MSLogger.Error($"SceneLoader.Loaded listener threw: {e}"); }
            _loading = false;
        }
    }
}
