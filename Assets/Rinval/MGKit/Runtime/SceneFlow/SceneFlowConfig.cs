using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Tunables for the scene-transition overlay. The defaults are tuned for a hyper-casual feel; premium games may want longer fades and longer min-load. All times are in seconds, all progress in 0..1.</summary>
    [CreateAssetMenu(fileName = "SceneFlowConfig", menuName = "MGKit/Scene Flow Config", order = 175)]
    public class SceneFlowConfig : ScriptableObject
    {
        [Header("Overlay fade")]
        [Tooltip("Seconds to fade the overlay IN before scene loading starts.")]
        [Min(0f)] public float fadeInSeconds = 0.20f;

        [Tooltip("Seconds to fade the overlay OUT after the new scene is fully ready.")]
        [Min(0f)] public float fadeOutSeconds = 0.25f;

        [Header("Progress-bar timing")]
        [Tooltip("Floor on visible duration. Even if the real load finishes in 50ms, the bar will take this long to fill — prevents the 'flash and freeze at 100%' look.")]
        [Min(0f)] public float minLoadSeconds = 1.0f;

        [Tooltip("How fast the *displayed* progress bar lerps toward its target. 1.0 = full bar in 1 second worst-case. Higher = snappier.")]
        [Min(0.1f)] public float fillCatchUpSpeed = 1.5f;

        [Tooltip("Seconds the bar holds at 100% before the overlay fades out. Gives the player a beat to register 'done'.")]
        [Min(0f)] public float postCompleteHoldSeconds = 0.15f;

        [Header("Tip text (optional)")]
        [Tooltip("Tips rotated on the loading panel while the overlay is shown. Leave empty to hide the tip area.")]
        public string[] tips;

        [Tooltip("Seconds between tip rotations.")]
        [Min(0.5f)] public float tipRotationSeconds = 3f;
    }
}
