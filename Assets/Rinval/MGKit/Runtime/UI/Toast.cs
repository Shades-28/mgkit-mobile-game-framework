using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit
{
    public enum ToastSeverity { Info, Success, Warning, Error }

    /// <summary>One ephemeral toast notification. Lives ~3 seconds, fades, returns to its owning ToastQueue's pool. ToastQueue is the owner — call ToastQueue.Show(...) instead of Toast directly.</summary>
    [AddComponentMenu("MGKit/Toast")]
    public class Toast : MonoBehaviour
    {
        public TMP_Text labelText;
        public Image background;
        public CanvasGroup canvasGroup;

        public void Configure(string message, ToastSeverity severity)
        {
            if (labelText != null) labelText.text = message;
            if (background != null) background.color = ColorFor(severity);
        }

        public IEnumerator Play(float displaySeconds, float fadeSeconds)
        {
            if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            float t = 0f;
            while (t < fadeSeconds) { t += Time.unscaledDeltaTime; canvasGroup.alpha = Mathf.Clamp01(t / fadeSeconds); yield return null; }
            canvasGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(displaySeconds);
            t = 0f;
            while (t < fadeSeconds) { t += Time.unscaledDeltaTime; canvasGroup.alpha = 1f - Mathf.Clamp01(t / fadeSeconds); yield return null; }
            canvasGroup.alpha = 0f;
        }

        private static Color ColorFor(ToastSeverity s)
        {
            switch (s)
            {
                case ToastSeverity.Success: return new Color(0.298f, 0.686f, 0.314f, 0.95f);
                case ToastSeverity.Warning: return new Color(0.949f, 0.812f, 0.310f, 0.95f);
                case ToastSeverity.Error:   return new Color(0.922f, 0.341f, 0.341f, 0.95f);
                default:                    return new Color(0.18f, 0.20f, 0.27f, 0.95f);
            }
        }
    }
}
