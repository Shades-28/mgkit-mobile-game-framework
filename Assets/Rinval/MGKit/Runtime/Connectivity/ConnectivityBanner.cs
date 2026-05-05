using System.Collections;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Slide-down "No connection" banner. Drop on a RectTransform anchored to the top of the screen and the banner shows whenever ConnectivityWatcher reports offline. Subscribes to the EventBus rather than the watcher's static event so the banner survives scene transitions.</summary>
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    [AddComponentMenu("MGKit/Connectivity Banner")]
    public class ConnectivityBanner : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _slideDuration = 0.25f;
        [SerializeField] private float _hiddenY = 200f;
        [SerializeField] private float _shownY = 0f;

        private RectTransform _rt;
        private CanvasGroup _cg;

        private void Awake()
        {
            _rt = (RectTransform)transform;
            _cg = GetComponent<CanvasGroup>();
            _rt.anchoredPosition = new Vector2(_rt.anchoredPosition.x, _hiddenY);
            _cg.alpha = 0f;
            _cg.blocksRaycasts = false;
            _cg.interactable = false;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<ConnectivityChangedEvent>(OnConnectivity);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<ConnectivityChangedEvent>(OnConnectivity);
        }

        private void OnConnectivity(ConnectivityChangedEvent e)
        {
            StopAllCoroutines();
            StartCoroutine(SlideRoutine(!e.IsOnline));
        }

        private IEnumerator SlideRoutine(bool show)
        {
            float fromY = _rt.anchoredPosition.y;
            float toY = show ? _shownY : _hiddenY;
            float fromAlpha = _cg.alpha;
            float toAlpha = show ? 1f : 0f;
            float t = 0f;
            while (t < _slideDuration)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / Mathf.Max(0.001f, _slideDuration));
                _rt.anchoredPosition = new Vector2(_rt.anchoredPosition.x, Mathf.Lerp(fromY, toY, k));
                _cg.alpha = Mathf.Lerp(fromAlpha, toAlpha, k);
                yield return null;
            }
            _rt.anchoredPosition = new Vector2(_rt.anchoredPosition.x, toY);
            _cg.alpha = toAlpha;
        }
    }
}
