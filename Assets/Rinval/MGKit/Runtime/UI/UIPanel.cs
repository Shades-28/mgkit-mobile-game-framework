using System.Collections;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Base class for any panel managed by UIManager. Subclasses override OnShow/OnHide to populate UI and react to lifecycle. The Show/Hide methods drive the animation; subclasses can override them for custom motion. Each panel is assumed to live on its own Canvas (one Canvas per panel = one re-batch boundary per panel = mobile perf win).</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public class UIPanel : MonoBehaviour
    {
        [Tooltip("Stable id used by UIManager.Push(id) lookups. Defaults to GameObject.name if blank.")]
        [SerializeField] private string _panelId;

        [Tooltip("Lower priority panels are hidden when a higher-priority one pushes; default 0.")]
        [SerializeField] private int _priority;

        [Tooltip("If true, the back/Escape key pops this panel. False for HUD/persistent panels.")]
        [SerializeField] private bool _consumesBackButton = true;

        [Tooltip("Override animations from UIConfig. Leave None to inherit.")]
        [SerializeField] private PanelAnimation _showAnimationOverride = PanelAnimation.None;
        [SerializeField] private PanelAnimation _hideAnimationOverride = PanelAnimation.None;
        [SerializeField] private float _showDurationOverride = -1f;
        [SerializeField] private float _hideDurationOverride = -1f;

        protected CanvasGroup CanvasGroup;
        protected RectTransform RectTransform;

        public string PanelId => string.IsNullOrEmpty(_panelId) ? name : _panelId;
        public int Priority => _priority;
        public bool ConsumesBackButton => _consumesBackButton;
        public bool IsShown { get; private set; }

        protected virtual void Awake()
        {
            CanvasGroup = GetComponent<CanvasGroup>();
            RectTransform = (RectTransform)transform;
        }

        public virtual IEnumerator Show(UIConfig skin, bool animate = true)
        {
            if (IsShown) yield break;
            gameObject.SetActive(true);
            IsShown = true;
            OnShow();
            EventBus.Publish(new PanelShownEvent { PanelId = PanelId });
            if (!animate || skin == null)
            {
                CanvasGroup.alpha = 1f;
                CanvasGroup.interactable = true;
                CanvasGroup.blocksRaycasts = true;
                yield break;
            }
            CanvasGroup.interactable = false;
            CanvasGroup.blocksRaycasts = true;
            var anim = _showAnimationOverride != PanelAnimation.None ? _showAnimationOverride : skin.defaultShowAnimation;
            float dur = _showDurationOverride >= 0f ? _showDurationOverride : skin.showDuration;
            yield return RunAnimation(anim, true, dur, skin.showCurve);
            CanvasGroup.interactable = true;
        }

        public virtual IEnumerator Hide(UIConfig skin, bool animate = true)
        {
            if (!IsShown) yield break;
            CanvasGroup.interactable = false;
            CanvasGroup.blocksRaycasts = false;
            if (animate && skin != null)
            {
                var anim = _hideAnimationOverride != PanelAnimation.None ? _hideAnimationOverride : skin.defaultHideAnimation;
                float dur = _hideDurationOverride >= 0f ? _hideDurationOverride : skin.hideDuration;
                yield return RunAnimation(anim, false, dur, skin.hideCurve);
            }
            else
            {
                CanvasGroup.alpha = 0f;
            }
            IsShown = false;
            OnHide();
            EventBus.Publish(new PanelHiddenEvent { PanelId = PanelId });
            gameObject.SetActive(false);
        }

        private IEnumerator RunAnimation(PanelAnimation anim, bool show, float duration, AnimationCurve curve)
        {
            switch (anim)
            {
                case PanelAnimation.None:
                    CanvasGroup.alpha = show ? 1f : 0f;
                    yield break;
                case PanelAnimation.Fade:
                    yield return UIAnimations.FadeCanvasGroup(CanvasGroup, show ? 0f : 1f, show ? 1f : 0f, duration, curve);
                    yield break;
                case PanelAnimation.SlideFromBottom:
                case PanelAnimation.SlideFromTop:
                case PanelAnimation.SlideFromLeft:
                case PanelAnimation.SlideFromRight:
                    var canvasRoot = (RectTransform)RectTransform.parent;
                    Vector2 rest = RectTransform.anchoredPosition;
                    Vector2 off = UIAnimations.OffscreenOffset(anim, canvasRoot);
                    Vector2 from = show ? (rest + off) : rest;
                    Vector2 to = show ? rest : (rest + off);
                    CanvasGroup.alpha = 1f;
                    if (show) RectTransform.anchoredPosition = from;
                    yield return UIAnimations.SlideAnchored(RectTransform, from, to, duration, curve);
                    if (!show) RectTransform.anchoredPosition = rest;
                    yield break;
                case PanelAnimation.ScalePop:
                    CanvasGroup.alpha = 1f;
                    var fromS = show ? Vector3.zero : Vector3.one;
                    var toS = show ? Vector3.one : Vector3.zero;
                    yield return UIAnimations.ScaleTo(transform, fromS, toS, duration, curve);
                    yield break;
            }
        }

        protected virtual void OnShow() { }
        protected virtual void OnHide() { }
    }
}
