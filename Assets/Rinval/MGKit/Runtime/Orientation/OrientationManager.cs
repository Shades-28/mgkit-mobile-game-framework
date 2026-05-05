using System;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Per-scene orientation locking with a single transition event. LockPortrait/LockLandscape allow auto-rotation within their pair so a player flipping their phone upside-down still gets the right side up.</summary>
    public static class OrientationManager
    {
        public static event Action<ScreenOrientation> OrientationChanged;
        private static ScreenOrientation _last;

        public static void LockPortrait()
        {
            Screen.autorotateToPortrait = true;
            Screen.autorotateToPortraitUpsideDown = true;
            Screen.autorotateToLandscapeLeft = false;
            Screen.autorotateToLandscapeRight = false;
            Screen.orientation = ScreenOrientation.AutoRotation;
        }

        public static void LockLandscape()
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
        }

        public static void Force(ScreenOrientation o)
        {
            Screen.orientation = o;
            Raise(o);
        }

        internal static void Tick()
        {
            if (Screen.orientation == _last) return;
            _last = Screen.orientation;
            Raise(_last);
        }

        private static void Raise(ScreenOrientation o)
        {
            try { OrientationChanged?.Invoke(o); }
            catch (Exception e) { MSLogger.Error($"OrientationManager.OrientationChanged listener threw: {e}"); }
        }
    }
}
