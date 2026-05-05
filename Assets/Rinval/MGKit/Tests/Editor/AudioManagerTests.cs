using NUnit.Framework;
using UnityEngine;
using Rinval.MSKit;

namespace Rinval.MSKit.Tests
{
    public class AudioManagerTests
    {
        [SetUp] public void Setup() { AudioSourcePool.ResetForTests(); }
        [TearDown] public void Teardown() { AudioSourcePool.ResetForTests(); }

        [Test]
        public void NullClipIsSafeNoop()
        {
            var go = new GameObject("am", typeof(AudioManager));
            try
            {
                Assert.DoesNotThrow(() => AudioManager.Instance.PlaySfx(null));
                Assert.DoesNotThrow(() => AudioManager.Instance.PlayMusicClip(null));
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void MutedSuppressesSfxAllocation()
        {
            var go = new GameObject("am", typeof(AudioManager));
            try
            {
                AudioManager.Instance.Mute(true);
                int before = AudioSourcePool.AllocatedCount;
                var clip = AudioClip.Create("t", 100, 1, 1000, false);
                AudioManager.Instance.PlaySfx(clip);
                Assert.AreEqual(before, AudioSourcePool.AllocatedCount,
                    "When muted, PlaySfx should not allocate an AudioSource");
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void SfxClipPlayAllocatesPooledSource()
        {
            var go = new GameObject("am", typeof(AudioManager));
            try
            {
                AudioManager.Instance.SfxVolume = 0.5f;
                var clip = AudioClip.Create("t", 100, 1, 1000, false);
                int before = AudioSourcePool.AllocatedCount;
                AudioManager.Instance.PlaySfx(clip, 0.5f);
                Assert.GreaterOrEqual(AudioSourcePool.AllocatedCount, before + 1);
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
