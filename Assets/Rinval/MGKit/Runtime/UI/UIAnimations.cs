using System.Collections;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Hand-rolled coroutine tweens for the panel-show/panel-hide use case. Mobile-optimized: each routine runs unscaledDeltaTime so panels still animate when Time.timeScale = 0 (paused). No allocations inside the loop. Caller pre-creates the offsets so we don't recompute each frame.</summary>
    public static class UIAnimations
    {
        public static IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration, AnimationCurve curve)
        {
            if (cg == null) yield break;
            if (duration <= 0f) { cg.alpha = to; yield break; }
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = curve != null ? curve.Evaluate(Mathf.Clamp01(t / duration)) : Mathf.Clamp01(t / duration);
                cg.alpha = Mathf.LerpUnclamped(from, to, k);
                yield return null;
            }
            cg.alpha = to;
        }

        public static IEnumerator SlideAnchored(RectTransform rt, Vector2 from, Vector2 to, float duration, AnimationCurve curve)
        {
            if (rt == null) yield break;
            if (duration <= 0f) { rt.anchoredPosition = to; yield break; }
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = curve != null ? curve.Evaluate(Mathf.Clamp01(t / duration)) : Mathf.Clamp01(t / duration);
                rt.anchoredPosition = Vector2.LerpUnclamped(from, to, k);
                yield return null;
            }
            rt.anchoredPosition = to;
        }

        public static IEnumerator ScaleTo(Transform tr, Vector3 from, Vector3 to, float duration, AnimationCurve curve)
        {
            if (tr == null) yield break;
            if (duration <= 0f) { tr.localScale = to; yield break; }
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = curve != null ? curve.Evaluate(Mathf.Clamp01(t / duration)) : Mathf.Clamp01(t / duration);
                tr.localScale = Vector3.LerpUnclamped(from, to, k);
                yield return null;
            }
            tr.localScale = to;
        }

        /// <summary>Returns the screen-space offset for a "slide from edge" animation. Caller adds this to the panel's resting anchored position.</summary>
        public static Vector2 OffscreenOffset(PanelAnimation animation, RectTransform canvasRoot)
        {
            if (canvasRoot == null) return Vector2.zero;
            float w = canvasRoot.rect.width;
            float h = canvasRoot.rect.height;
            switch (animation)
            {
                case PanelAnimation.SlideFromBottom: return new Vector2(0, -h);
                case PanelAnimation.SlideFromTop: return new Vector2(0, h);
                case PanelAnimation.SlideFromLeft: return new Vector2(-w, 0);
                case PanelAnimation.SlideFromRight: return new Vector2(w, 0);
                default: return Vector2.zero;
            }
        }
    }
}
