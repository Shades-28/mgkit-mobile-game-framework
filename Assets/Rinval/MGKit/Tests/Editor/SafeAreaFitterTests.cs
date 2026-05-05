using NUnit.Framework;
using UnityEngine;
using Rinval.MSKit;

namespace Rinval.MSKit.Tests
{
    public class SafeAreaFitterTests
    {
        [TearDown] public void Teardown() { SafeAreaFitter.ClearOverride(); }

        [Test]
        public void ZeroSafeAreaFallsBackToDefaultMargins()
        {
            var go = new GameObject("rt", typeof(RectTransform));
            try
            {
                var fitter = go.AddComponent<SafeAreaFitter>();
                SafeAreaFitter.OverrideForTests(new Rect(0, 0, 0, 0), new Vector2(1080, 1920));
                fitter.ApplyOnce();
                var rt = (RectTransform)go.transform;
                Assert.AreNotEqual(Vector2.zero, rt.anchorMax - rt.anchorMin,
                    "Zero safe area should fall back to non-zero anchor span");
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void NonZeroSafeAreaNormalizesToScreenFraction()
        {
            var go = new GameObject("rt2", typeof(RectTransform));
            try
            {
                var fitter = go.AddComponent<SafeAreaFitter>();
                SafeAreaFitter.OverrideForTests(new Rect(0, 100, 1080, 1820), new Vector2(1080, 1920));
                fitter.ApplyOnce();
                var rt = (RectTransform)go.transform;
                Assert.That(rt.anchorMin.y, Is.EqualTo(100f / 1920f).Within(0.0001f));
                Assert.That(rt.anchorMax.y, Is.EqualTo(1f).Within(0.0001f));
                Assert.That(rt.anchorMin.x, Is.EqualTo(0f).Within(0.0001f));
                Assert.That(rt.anchorMax.x, Is.EqualTo(1f).Within(0.0001f));
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
