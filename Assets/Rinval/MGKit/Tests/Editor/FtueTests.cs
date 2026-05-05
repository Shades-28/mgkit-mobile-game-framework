using NUnit.Framework;
using Rinval.MSKit;

namespace Rinval.MSKit.Tests
{
    public class FtueTests
    {
        [Test]
        public void IsFirstLaunchTrueOnceThenFalse()
        {
            FirstLaunch.ResetForTests();
            Assert.IsTrue(FirstLaunch.IsFirstLaunch);
            FirstLaunch.MarkLaunched();
            Assert.IsFalse(FirstLaunch.IsFirstLaunch);
            FirstLaunch.ResetForTests();
        }

        [Test]
        public void TutorialFlagRoundtrip()
        {
            TutorialFlags.Clear("intro_test");
            Assert.IsFalse(TutorialFlags.HasShown("intro_test"));
            TutorialFlags.MarkShown("intro_test");
            Assert.IsTrue(TutorialFlags.HasShown("intro_test"));
            TutorialFlags.Clear("intro_test");
        }

        [Test]
        public void LocaleTwoLetterCodeIsAlwaysTwoLetters()
        {
            string code = LocaleDetector.TwoLetterCode;
            Assert.IsNotNull(code);
            Assert.AreEqual(2, code.Length);
        }
    }
}
