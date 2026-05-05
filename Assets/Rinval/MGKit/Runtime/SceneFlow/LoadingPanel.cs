using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit
{
    /// <summary>Full-screen overlay used by SceneFlowManager during scene transitions. Lives as a child of MGKitBootstrap (DontDestroyOnLoad) and stays hidden until the manager calls Show. Owns its own CanvasGroup fade and its own smoothing of the progress bar — the manager just feeds in a target value each frame and the panel handles the visual.</summary>
    [DefaultExecutionOrder(-700)]
    [AddComponentMenu("MGKit/Loading Panel")]
    public class LoadingPanel : MonoBehaviour
    {
        public static LoadingPanel Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        [Header("Bindings")]
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Slider _progressBar;
        [SerializeField] private TMP_Text _percentText;
        [SerializeField] private TMP_Text _tipText;
        [SerializeField] private TMP_Text _titleText;

        [Header("Behavior")]
        [SerializeField, Min(0.1f)] private float _fillCatchUpSpeed = 1.5f;

        private float _targetProgress;
        private float _displayedProgress;
        private string[] _tips;
        private float _tipRotationSeconds = 3f;
        private int _tipIndex;
        private float _nextTipSwap;

        public CanvasGroup CanvasGroup => _canvasGroup;
        public bool IsShown { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
                _canvasGroup.blocksRaycasts = false;
                _canvasGroup.interactable = false;
            }
            gameObject.SetActive(false);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public void Configure(SceneFlowConfig config)
        {
            if (config == null) return;
            _fillCatchUpSpeed = config.fillCatchUpSpeed;
            _tips = config.tips;
            _tipRotationSeconds = config.tipRotationSeconds;
        }

        public void SetProgress(float visibleTarget01)
        {
            _targetProgress = Mathf.Clamp01(visibleTarget01);
        }

        public void SetTitle(string title)
        {
            if (_titleText != null) _titleText.text = title;
        }

        public IEnumerator FadeIn(float seconds)
        {
            gameObject.SetActive(true);
            IsShown = true;
            _displayedProgress = 0f;
            _targetProgress = 0f;
            _tipIndex = 0;
            _nextTipSwap = Time.unscaledTime + _tipRotationSeconds;
            UpdateBarVisual();
            UpdateTip();
            if (_canvasGroup == null) yield break;
            _canvasGroup.blocksRaycasts = true;
            float t = 0f;
            float fromAlpha = _canvasGroup.alpha;
            while (t < seconds)
            {
                t += Time.unscaledDeltaTime;
                _canvasGroup.alpha = Mathf.Lerp(fromAlpha, 1f, seconds <= 0f ? 1f : t / seconds);
                yield return null;
            }
            _canvasGroup.alpha = 1f;
        }

        public IEnumerator FadeOut(float seconds)
        {
            if (_canvasGroup == null) { gameObject.SetActive(false); IsShown = false; yield break; }
            float t = 0f;
            float fromAlpha = _canvasGroup.alpha;
            while (t < seconds)
            {
                t += Time.unscaledDeltaTime;
                _canvasGroup.alpha = Mathf.Lerp(fromAlpha, 0f, seconds <= 0f ? 1f : t / seconds);
                yield return null;
            }
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
            IsShown = false;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!IsShown) return;
            if (_displayedProgress != _targetProgress)
            {
                _displayedProgress = Mathf.MoveTowards(_displayedProgress, _targetProgress, _fillCatchUpSpeed * Time.unscaledDeltaTime);
                UpdateBarVisual();
            }
            if (_tips != null && _tips.Length > 0 && Time.unscaledTime >= _nextTipSwap)
            {
                _tipIndex = (_tipIndex + 1) % _tips.Length;
                _nextTipSwap = Time.unscaledTime + _tipRotationSeconds;
                UpdateTip();
            }
        }

        private void UpdateBarVisual()
        {
            if (_progressBar != null) _progressBar.value = _displayedProgress;
            if (_percentText != null) _percentText.text = Mathf.RoundToInt(_displayedProgress * 100f) + "%";
        }

        private void UpdateTip()
        {
            if (_tipText == null) return;
            if (_tips == null || _tips.Length == 0) { _tipText.text = ""; return; }
            _tipText.text = _tips[Mathf.Clamp(_tipIndex, 0, _tips.Length - 1)];
        }

        /// <summary>Returns true once the displayed bar has reached the target. Used by SceneFlowManager to know when the smooth fill has caught up before fading out.</summary>
        public bool DisplayedReachedTarget() => Mathf.Approximately(_displayedProgress, _targetProgress);
    }
}
