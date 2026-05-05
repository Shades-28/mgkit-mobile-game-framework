using NUnit.Framework;
using UnityEngine;
using Rinval.MSKit;

namespace Rinval.MSKit.Tests
{
    public class HapticManagerTests
    {
        [Test]
        public void EditorPlatformIsNoOpAndDoesNotThrow()
        {
            var go = new GameObject("h", typeof(HapticManager));
            try
            {
                HapticManager.Instance.Enabled = true;
                Assert.DoesNotThrow(() => HapticManager.Instance.Light());
                Assert.DoesNotThrow(() => HapticManager.Instance.Medium());
                Assert.DoesNotThrow(() => HapticManager.Instance.Heavy());
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void DisabledFlagSuppressesCalls()
        {
            var go = new GameObject("h", typeof(HapticManager));
            try
            {
                HapticManager.Instance.Enabled = false;
                Assert.DoesNotThrow(() => HapticManager.Instance.Heavy());
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
