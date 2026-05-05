using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rinval.MSKit
{
    /// <summary>Single-API scene transitions with a full-screen overlay. Drop on a child of MGKitBootstrap so it survives scene loads. Buyer calls SceneFlowManager.Instance.GoTo("Gameplay") and the manager handles fade-in, real load, dual-timing progress (visible bar fills no faster than realProgress, no slower than minTimeProgress), waits for the new scene's ServiceManager to finish booting, then fades out. Single-flight: a second call while one is in flight is ignored with a warning.</summary>
    [DefaultExecutionOrder(-800)]
    [AddComponentMenu("MGKit/Scene Flow Manager")]
    public class SceneFlowManager : MonoBehaviour, IService
    {
        public static SceneFlowManager Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        [SerializeField] private SceneFlowConfig _config;
        [SerializeField] private LoadingPanel _loadingPanel;

        public string ServiceName => "SceneFlowManager";
        public bool IsReady { get; private set; }
        public bool IsCritical => false;
        public bool IsTransitioning { get; private set; }

        public SceneFlowConfig Config { get => _config; set => _config = value; }
        public LoadingPanel LoadingPanel { get => _loadingPanel; set => _loadingPanel = value; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public IEnumerator Initialize()
        {
            if (_loadingPanel == null) _loadingPanel = LoadingPanel.Instance;
            if (_loadingPanel != null && _config != null) _loadingPanel.Configure(_config);
            IsReady = true;
            yield break;
        }

        public void Shutdown() { IsReady = false; }

        /// <summary>Load the named scene with the loading-overlay choreography. Returns immediately; the actual transition runs as a coroutine. A second GoTo while one is in flight is rejected.</summary>
        public Coroutine GoTo(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                MSLogger.Warn("SceneFlowManager.GoTo: empty scene name");
                return null;
            }
            if (IsTransitioning)
            {
                MSLogger.Warn($"SceneFlowManager.GoTo({sceneName}): already transitioning, request ignored");
                return null;
            }
            return StartCoroutine(TransitionRoutine(sceneName));
        }

        public Coroutine Reload()
        {
            return GoTo(SceneManager.GetActiveScene().name);
        }

        private IEnumerator TransitionRoutine(string sceneName)
        {
            IsTransitioning = true;
            string fromScene = SceneManager.GetActiveScene().name;

            float fadeIn = _config != null ? _config.fadeInSeconds : 0.2f;
            float fadeOut = _config != null ? _config.fadeOutSeconds : 0.25f;
            float minLoad = _config != null ? _config.minLoadSeconds : 1.0f;
            float postHold = _config != null ? _config.postCompleteHoldSeconds : 0.15f;

            EventBus.Publish(new SceneTransitionStartedEvent { FromScene = fromScene, ToScene = sceneName });

            // 1) Fade overlay in.
            if (_loadingPanel != null) yield return _loadingPanel.FadeIn(fadeIn);

            // 2) Start real async load, but hold activation until min-time has elapsed AND real progress is at 0.9.
            var op = SceneManager.LoadSceneAsync(sceneName);
#if UNITY_EDITOR
            // Convenience for buyers who just imported the package: if the scene exists as an asset
            // but isn't in Build Settings yet, add it and retry. .unitypackage doesn't carry
            // ProjectSettings/EditorBuildSettings.asset, so a fresh import has an empty Build
            // Settings list even though our scene assets are present.
            if (op == null && TryAddSceneToBuildSettingsByName(sceneName))
            {
                op = SceneManager.LoadSceneAsync(sceneName);
            }
#endif
            if (op == null)
            {
                MSLogger.Error($"SceneFlowManager: SceneManager.LoadSceneAsync returned null for '{sceneName}'. Add the scene to File → Build Settings (or in Unity 6, File → Build Profiles).");
                if (_loadingPanel != null) yield return _loadingPanel.FadeOut(fadeOut);
                IsTransitioning = false;
                yield break;
            }
            op.allowSceneActivation = false;

            float started = Time.unscaledTime;
            while (true)
            {
                float realT = Mathf.Clamp01(op.progress / 0.9f);
                float minT = minLoad <= 0f ? 1f : Mathf.Clamp01((Time.unscaledTime - started) / minLoad);
                float visibleTarget = Mathf.Min(realT, minT);
                if (_loadingPanel != null) _loadingPanel.SetProgress(visibleTarget);
                EventBus.Publish(new SceneLoadProgressEvent { Progress = visibleTarget });
                if (realT >= 1f && minT >= 1f) break;
                yield return null;
            }

            // 3) Activate the new scene under the overlay.
            op.allowSceneActivation = true;
            while (!op.isDone) yield return null;

            // 4) Wait for the displayed bar to catch up to 1.0.
            if (_loadingPanel != null)
            {
                _loadingPanel.SetProgress(1f);
                while (!_loadingPanel.DisplayedReachedTarget()) yield return null;
            }

            // 5) If the new scene has its own ServiceManager, wait for it to finish booting before tearing the overlay.
            yield return WaitForNewSceneServices(sceneName);

            // 6) Hold at 100% so the player registers "done".
            if (postHold > 0f) yield return new WaitForSecondsRealtime(postHold);

            // 7) Fade overlay out.
            if (_loadingPanel != null) yield return _loadingPanel.FadeOut(fadeOut);

            EventBus.Publish(new SceneTransitionCompletedEvent { FromScene = fromScene, ToScene = sceneName });
            IsTransitioning = false;
        }

#if UNITY_EDITOR
        private static bool TryAddSceneToBuildSettingsByName(string sceneName)
        {
            string[] guids = UnityEditor.AssetDatabase.FindAssets($"t:Scene {sceneName}");
            string targetPath = null;
            for (int i = 0; i < guids.Length; i++)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[i]);
                if (System.IO.Path.GetFileNameWithoutExtension(path) == sceneName)
                {
                    targetPath = path;
                    break;
                }
            }
            if (string.IsNullOrEmpty(targetPath)) return false;

            var existing = UnityEditor.EditorBuildSettings.scenes;
            for (int i = 0; i < existing.Length; i++)
                if (existing[i].path == targetPath) return false; // already present, no retry needed

            var list = new System.Collections.Generic.List<UnityEditor.EditorBuildSettingsScene>(existing);
            list.Add(new UnityEditor.EditorBuildSettingsScene(targetPath, true));
            UnityEditor.EditorBuildSettings.scenes = list.ToArray();
            MSLogger.Warn($"SceneFlowManager: auto-added '{targetPath}' to Build Settings (it was missing). This is normal on first run after a fresh package import; subsequent runs won't need this.");
            return true;
        }
#endif

        private IEnumerator WaitForNewSceneServices(string sceneName)
        {
            // Find a ServiceManager that lives in the just-loaded scene and isn't the global MGKitBootstrap (which boots once).
            ServiceManager target = null;
            var live = ServiceManager.Live;
            for (int i = 0; i < live.Count; i++)
            {
                var sm = live[i];
                if (sm == null) continue;
                if (sm is MGKitBootstrap) continue;
                if (sm.gameObject.scene.name != sceneName) continue;
                target = sm;
                break;
            }
            if (target == null) yield break;

            // ServiceManager Awake → starts BootRoutine → IsBooting becomes true; wait until done.
            // Awake hasn't necessarily run yet on the same frame we activated the scene; give it one frame.
            yield return null;
            while (target != null && !target.IsReady) yield return null;
        }
    }
}
