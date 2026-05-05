using System.Collections.Generic;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Lazy AudioSource pool living on a single DontDestroyOnLoad GameObject. Reuses any source whose isPlaying flag is false; only allocates when every existing source is busy.</summary>
    public static class AudioSourcePool
    {
        private static readonly List<AudioSource> _all = new List<AudioSource>();
        private static GameObject _root;

        public static int AllocatedCount => _all.Count;

        public static AudioSource Acquire()
        {
            EnsureRoot();
            for (int i = 0; i < _all.Count; i++)
            {
                if (_all[i] != null && !_all[i].isPlaying) return _all[i];
            }
            var src = _root.AddComponent<AudioSource>();
            src.playOnAwake = false;
            _all.Add(src);
            return src;
        }

        private static void EnsureRoot()
        {
            if (_root != null) return;
            _root = new GameObject("Rinval.MGKit.AudioPool");
            if (Application.isPlaying) Object.DontDestroyOnLoad(_root);
        }

        public static void StopAll()
        {
            for (int i = 0; i < _all.Count; i++)
            {
                if (_all[i] != null) _all[i].Stop();
            }
        }

        public static void ResetForTests()
        {
            if (_root != null) Object.DestroyImmediate(_root);
            _root = null;
            _all.Clear();
        }
    }
}
