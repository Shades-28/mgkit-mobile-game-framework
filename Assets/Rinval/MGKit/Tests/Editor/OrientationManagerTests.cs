using NUnit.Framework;
using UnityEngine;
using Rinval.MSKit;

namespace Rinval.MSKit.Tests
{
    public class OrientationManagerTests
    {
        [Test]
        public void LockPortraitSetsAutorotationFlags()
        {
            OrientationManager.LockPortrait();
            Assert.IsTrue(Screen.autorotateToPortrait);
            Assert.IsTrue(Screen.autorotateToPortraitUpsideDown);
            Assert.IsFalse(Screen.autorotateToLandscapeLeft);
            Assert.IsFalse(Screen.autorotateToLandscapeRight);
        }

        [Test]
        public void LockLandscapeSetsAutorotationFlags()
        {
            OrientationManager.LockLandscape();
            Assert.IsFalse(Screen.autorotateToPortrait);
            Assert.IsFalse(Screen.autorotateToPortraitUpsideDown);
            Assert.IsTrue(Screen.autorotateToLandscapeLeft);
            Assert.IsTrue(Screen.autorotateToLandscapeRight);
        }
    }
}
