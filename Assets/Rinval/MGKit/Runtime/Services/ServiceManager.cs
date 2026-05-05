using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Scene-scoped service runner. Drop into any scene that needs scene-scoped services, fill the inspector list, and on Awake the manager boots them in order. On scene unload (OnDestroy) it shuts each one down. Multiple ServiceManagers can coexist (one per loaded scene) — each owns only its own list.</summary>
    [DefaultExecutionOrder(-1500)]
    [AddComponentMenu("MGKit/Service Manager")]
    public class ServiceManager : MonoBehaviour
    {
        [Tooltip("Each entry must be a MonoBehaviour that implements IService. Order = boot order.")]
        [SerializeField] private MonoBehaviour[] _services;

        [Tooltip("If true, calls DontDestroyOnLoad on this manager. Leave false for scene-scoped managers (the default).")]
        [SerializeField] private bool _dontDestroyOnLoad = false;

        [Tooltip("If true, automatically calls BootAsync in Awake. Leave true for the typical drop-in workflow.")]
        [SerializeField] private bool _bootOnAwake = true;

        public event Action<string, int, int> ServiceBooted;
        public event Action<float> BootProgressChanged;
        public event Action ServicesReady;

        private readonly List<IService> _booted = new List<IService>();
        public IReadOnlyList<IService> BootedServices => _booted;
        public bool IsBooting { get; private set; }
        public bool IsReady { get; private set; }

        private static readonly List<ServiceManager> _live = new List<ServiceManager>();
        /// <summary>Every ServiceManager currently alive. Iterate to find a service across scenes (rare; prefer holding a direct reference).</summary>
        public static IReadOnlyList<ServiceManager> Live => _live;

        protected virtual void Awake()
        {
            _live.Add(this);
            if (_dontDestroyOnLoad && Application.isPlaying) DontDestroyOnLoad(gameObject);
            if (_bootOnAwake) StartCoroutine(BootRoutine());
        }

        protected virtual void OnDestroy()
        {
            _live.Remove(this);
            for (int i = _booted.Count - 1; i >= 0; i--)
            {
                try { _booted[i].Shutdown(); }
                catch (Exception e) { MSLogger.Error($"ServiceManager: {_booted[i].ServiceName}.Shutdown threw: {e}"); }
            }
            _booted.Clear();
        }

        public Coroutine BootAsync()
        {
            return StartCoroutine(BootRoutine());
        }

        private IEnumerator BootRoutine()
        {
            if (IsBooting || IsReady) yield break;
            IsBooting = true;
            int total = _services != null ? _services.Length : 0;
            int done = 0;
            BootProgressChanged?.Invoke(0f);
            MSLogger.Lifecycle("ServiceManager", $"Boot {gameObject.scene.name} ({total} service(s))");
            for (int i = 0; i < total; i++)
            {
                var mb = _services[i];
                if (mb == null) { done++; ReportProgress(done, total, "(null)"); continue; }
                if (!(mb is IService svc))
                {
                    MSLogger.Warn($"ServiceManager: '{mb.name}' is not an IService and will be skipped");
                    done++; ReportProgress(done, total, mb.name);
                    continue;
                }
                MSLogger.Tag("BOOT", $"→ {svc.ServiceName}");
                IEnumerator routine = null;
                try { routine = svc.Initialize(); }
                catch (Exception e) { LogBootError(svc, e); }
                if (routine != null)
                {
                    while (true)
                    {
                        bool moved;
                        try { moved = routine.MoveNext(); }
                        catch (Exception e) { LogBootError(svc, e); break; }
                        if (!moved) break;
                        yield return routine.Current;
                    }
                }
                if (!svc.IsReady && svc.IsCritical)
                {
                    MSLogger.Error($"ServiceManager: critical service '{svc.ServiceName}' failed to become ready; halting boot.");
                    break;
                }
                _booted.Add(svc);
                done++;
                ReportProgress(done, total, svc.ServiceName);
            }
            IsBooting = false;
            IsReady = true;
            try { ServicesReady?.Invoke(); }
            catch (Exception e) { MSLogger.Error($"ServiceManager.ServicesReady listener threw: {e}"); }
        }

        private void ReportProgress(int done, int total, string name)
        {
            float p = total <= 0 ? 1f : (float)done / total;
            try { ServiceBooted?.Invoke(name, done, total); } catch (Exception e) { MSLogger.Error($"ServiceBooted listener threw: {e}"); }
            try { BootProgressChanged?.Invoke(p); } catch (Exception e) { MSLogger.Error($"BootProgressChanged listener threw: {e}"); }
        }

        private static void LogBootError(IService svc, Exception e)
        {
            MSLogger.Error($"ServiceManager: {svc.ServiceName}.Initialize threw: {e}");
        }

        public T Get<T>() where T : class, IService
        {
            for (int i = 0; i < _booted.Count; i++)
                if (_booted[i] is T t) return t;
            return null;
        }
    }
}
