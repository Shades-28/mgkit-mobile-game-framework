using NUnit.Framework;
using Rinval.MSKit;

namespace Rinval.MSKit.Tests
{
    public class SceneHistoryTests
    {
        [SetUp]
        public void Setup() { SceneHistory.Clear(); }

        [Test]
        public void TryPopReturnsFalseWhenStackHasOneOrZero()
        {
            Assert.IsFalse(SceneHistory.TryPop(out var s0));
            SceneHistory.Push("Main");
            Assert.IsFalse(SceneHistory.TryPop(out var s1));
            Assert.AreEqual(1, SceneHistory.Count);
        }

        [Test]
        public void TryPopReturnsPreviousSceneAndShrinks()
        {
            SceneHistory.Push("Main");
            SceneHistory.Push("Game");
            Assert.IsTrue(SceneHistory.TryPop(out var prev));
            Assert.AreEqual("Main", prev);
            Assert.AreEqual(1, SceneHistory.Count);
        }
    }
}
