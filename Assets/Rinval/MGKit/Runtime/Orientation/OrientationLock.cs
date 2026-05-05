using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Drop-in component to lock orientation for the scene that owns it. Designers don't need to touch C#: add the component, pick Portrait or Landscape, done.</summary>
    [AddComponentMenu("MGKit/Orientation Lock")]
    public class OrientationLock : MonoBehaviour
    {
        public enum Mode { Portrait, Landscape }
        public Mode mode = Mode.Portrait;

        private void OnEnable()
        {
            if (mode == Mode.Portrait) OrientationManager.LockPortrait();
            else OrientationManager.LockLandscape();
        }
    }
}
