using NUnit.Framework;
using Rinval.MSKit;
using UnityEngine.SceneManagement;

namespace Rinval.MSKit.Tests
{
    public class SceneLoaderTests
    {
        [Test]
        public void LoadingMissingSceneCompletesHandleAndDoesNotBlockNextLoad()
        {
            // SceneManager returns null AsyncOperation when the scene isn't in Build Settings.
            // SceneLoader should mark the handle done, log an error, and free the single-flight latch.
            var h = SceneLoader.LoadAsync("__Definitely_Not_A_Real_Scene__", SceneTransition.None);
            Assert.IsTrue(h.IsDone, "Handle should be marked done after a null-op response");
            // Second call should not be rejected (latch was released).
            var h2 = SceneLoader.LoadAsync("__Also_Not_Real__", SceneTransition.None);
            Assert.IsTrue(h2.IsDone);
        }
    }
}
