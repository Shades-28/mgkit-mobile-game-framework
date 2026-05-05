using System;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Cheap online/offline check used by analytics, rate-prompt timing, and any subsystem that wants to skip work when the device is offline.</summary>
    public static class ConnectivityGuard
    {
        private static Func<bool> _override;

        public static void OverrideForTests(Func<bool> isOnline)
        {
            _override = isOnline;
        }

        public static bool IsOnline()
        {
            if (_override != null) return _override();
            return Application.internetReachability != NetworkReachability.NotReachable;
        }
    }
}
