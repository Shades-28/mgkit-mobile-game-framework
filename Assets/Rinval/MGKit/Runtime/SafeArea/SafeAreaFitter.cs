using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Auto-fits the attached RectTransform to Screen.safeArea, tracking changes per-frame so it survives orientation flips. Set respectSafeArea=false on backgrounds that should fill the entire screen including notch areas.</summary>
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("MGKit/Safe Area Fitter")]
    public class SafeAreaFitter : MonoBehaviour
    {
        [Tooltip("If true, this RectTransform respects the safe area. Set false on backgrounds that should fill the entire screen including notch areas.")]
        public bool respectSafeArea = true;

        private static Rect? _override;
        private static Vector2 _overrideScreen;
        private Rect _last;

        public static void OverrideForTests(Rect r, Vector2 screen)
        {
            _override = r;
            _overrideScreen = screen;
        }

        public static void ClearOverride() { _override = null; }

        private void OnEnable() { _last = new Rect(-1, -1, -1, -1); ApplyOnce(); }
        private void Update()
        {
            var sa = GetSafeArea();
            if (sa != _last) ApplyOnce();
        }

        public void ApplyOnce()
        {
            if (!respectSafeArea) return;
            var rt = (RectTransform)transform;
            var sa = GetSafeArea();
            _last = sa;
            Vector2 screen = _override.HasValue ? _overrideScreen : new Vector2(Screen.width, Screen.height);
            if (sa.width <= 0 || sa.height <= 0 || screen.x <= 0 || screen.y <= 0)
            {
                // Some Android devices report a zero-sized safe area; fall back to small insets so UI isn't flush against edges.
                rt.anchorMin = new Vector2(0.02f, 0.04f);
                rt.anchorMax = new Vector2(0.98f, 0.96f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                return;
            }
            Vector2 min = sa.position;
            Vector2 max = sa.position + sa.size;
            min.x /= screen.x; min.y /= screen.y;
            max.x /= screen.x; max.y /= screen.y;
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private Rect GetSafeArea() => _override ?? Screen.safeArea;
    }
}
