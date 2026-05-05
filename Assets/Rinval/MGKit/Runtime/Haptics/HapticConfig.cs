using System.Collections.Generic;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Everything HapticManager needs in one asset: global enabled flag + tag→preset map.</summary>
    [CreateAssetMenu(fileName = "HapticConfig", menuName = "MGKit/Haptic Config", order = 132)]
    public class HapticConfig : ScriptableObject, IDataLibrary<HapticEntry>
    {
        [Tooltip("Master toggle. False makes Play / Light / Medium / Heavy a no-op.")]
        public bool enabled = true;

        [Header("Tag → preset map")]
        [SerializeField] private HapticEntry[] _entries;

        public HapticEntry[] Entries => _entries;

        private Dictionary<string, HapticEntry> _index;

        private void OnEnable() { _index = null; }
        private void OnValidate() { _index = null; }

        public bool TryGet(string tag, out HapticEntry entry)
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
            _index = new Dictionary<string, HapticEntry>(_entries != null ? _entries.Length : 0);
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
    public struct HapticEntry
    {
        public string tag;
        public HapticPreset preset;
    }
}
