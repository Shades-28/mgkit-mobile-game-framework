using System.Collections.Generic;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Everything AudioManager needs in one asset: per-category master volumes, mute default, and the tag→clip map. Drag onto AudioManager.config and you're done — no second "library" asset to manage.</summary>
    [CreateAssetMenu(fileName = "AudioConfig", menuName = "MGKit/Audio Config", order = 130)]
    public class AudioConfig : ScriptableObject, IDataLibrary<AudioClipEntry>
    {
        [Header("Master volumes (0..1)")]
        [Range(0f, 1f)] public float sfxVolume = 1f;
        [Range(0f, 1f)] public float musicVolume = 1f;
        [Range(0f, 1f)] public float uiVolume = 1f;
        [Range(0f, 1f)] public float ambientVolume = 1f;
        public bool startMuted = false;

        [Header("Clip library (tag → clip)")]
        [SerializeField] private AudioClipEntry[] _entries;

        public AudioClipEntry[] Entries => _entries;

        private Dictionary<string, AudioClipEntry> _index;

        private void OnEnable() { _index = null; }
        private void OnValidate() { _index = null; }

        public bool TryGet(string tag, out AudioClipEntry entry)
        {
            EnsureIndex();
            return _index.TryGetValue(tag ?? string.Empty, out entry);
        }

        public bool Has(string tag)
        {
            EnsureIndex();
            return _index.ContainsKey(tag ?? string.Empty);
        }

        private void EnsureIndex()
        {
            if (_index != null) return;
            _index = new Dictionary<string, AudioClipEntry>(_entries != null ? _entries.Length : 0);
            if (_entries == null) return;
            for (int i = 0; i < _entries.Length; i++)
            {
                var e = _entries[i];
                if (string.IsNullOrEmpty(e.tag)) continue;
                _index[e.tag] = e;
            }
        }
    }

    [System.Serializable]
    public struct AudioClipEntry
    {
        public string tag;
        public AudioClip clip;
        public AudioCategory category;
        [Range(0f, 1f)] public float volumeScale;
        [Range(0.1f, 3f)] public float pitchMin;
        [Range(0.1f, 3f)] public float pitchMax;
        public bool loop;
    }
}
