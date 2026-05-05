using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit
{
    /// <summary>Listens to CurrencyManager.CoinFlyRequested and spawns N pooled coin sprites that animate from a screen-projected world point to a HUD anchor along a Bezier curve. Visual feedback the research called out as a competitor differentiator. Mobile-optimized: pooled, single canvas, raycasts disabled.</summary>
    [AddComponentMenu("MGKit/Coin Fly Spawner")]
    public class CoinFlySpawner : MonoBehaviour
    {
        [Tooltip("Prefab containing an Image (or RawImage) for one flying coin.")]
        [SerializeField] private RectTransform _coinPrefab;
        [Tooltip("HUD anchor the coins fly toward.")]
        [SerializeField] private RectTransform _hudAnchor;
        [Tooltip("Canvas the prefab parents under.")]
        [SerializeField] private RectTransform _canvasRoot;
        [SerializeField] private int _coinsPerRequest = 6;
        [SerializeField, Min(0.05f)] private float _flyDuration = 0.7f;
        [SerializeField, Min(0f)] private float _spawnSpread = 80f;
        [SerializeField, Min(0f)] private float _arcHeight = 200f;
        [SerializeField] private AnimationCurve _ease = AnimationCurve.EaseInOut(0, 0, 1, 1);

        private ObjectPool<RectTransform> _pool;

        private void Awake()
        {
            if (_coinPrefab != null)
                _pool = new ObjectPool<RectTransform>(_coinPrefab, _canvasRoot, prewarm: 12);
        }

        private void OnEnable()
        {
            if (CurrencyManager.HasInstance) CurrencyManager.Instance.CoinFlyRequested += OnRequest;
        }

        private void OnDisable()
        {
            if (CurrencyManager.HasInstance) CurrencyManager.Instance.CoinFlyRequested -= OnRequest;
        }

        private void OnRequest(CurrencyManager.CoinFlyRequest req)
        {
            if (_coinPrefab == null || _hudAnchor == null || _canvasRoot == null || _pool == null) return;
            int n = Mathf.Max(1, _coinsPerRequest);
            var cam = req.FromCamera != null ? req.FromCamera : Camera.main;
            if (cam == null) return;
            Vector2 fromScreen = cam.WorldToScreenPoint(req.FromWorldPos);
            Vector2 fromCanvas = ScreenToCanvas(fromScreen);
            Vector2 toCanvas = _hudAnchor.anchoredPosition;
            for (int i = 0; i < n; i++)
            {
                StartCoroutine(FlyOne(fromCanvas, toCanvas, i));
            }
        }

        private IEnumerator FlyOne(Vector2 fromCanvas, Vector2 toCanvas, int index)
        {
            yield return new WaitForSeconds(0.04f * index);
            var coin = _pool.Get();
            coin.SetParent(_canvasRoot, false);
            coin.localScale = Vector3.one;
            Vector2 spread = Random.insideUnitCircle * _spawnSpread;
            Vector2 from = fromCanvas + spread;
            Vector2 ctrl = (from + toCanvas) * 0.5f + new Vector2(0, _arcHeight);
            float t = 0f;
            while (t < _flyDuration)
            {
                t += Time.unscaledDeltaTime;
                float k = _ease.Evaluate(Mathf.Clamp01(t / _flyDuration));
                Vector2 a = Vector2.Lerp(from, ctrl, k);
                Vector2 b = Vector2.Lerp(ctrl, toCanvas, k);
                coin.anchoredPosition = Vector2.Lerp(a, b, k);
                yield return null;
            }
            _pool.Return(coin);
        }

        private Vector2 ScreenToCanvas(Vector2 screen)
        {
            var canvas = _canvasRoot.GetComponentInParent<Canvas>();
            if (canvas == null) return screen;
            Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRoot, screen, cam, out var local);
            return local;
        }
    }
}
