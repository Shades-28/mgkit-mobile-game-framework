using System.Collections.Generic;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Defines every currency the game uses. Buyers add as many as they want: "coins", "gems", "energy". Each gets its own PlayerPrefs-backed balance. CurrencyDisplay components reference an entry by tag and auto-update when CurrencyChangedEvent fires.</summary>
    [CreateAssetMenu(fileName = "CurrencyConfig", menuName = "MGKit/Currency Config", order = 120)]
    public class CurrencyConfig : ScriptableObject, IDataLibrary<CurrencyEntry>
    {
        [SerializeField] private CurrencyEntry[] _entries;

        private Dictionary<string, CurrencyEntry> _index;

        public CurrencyEntry[] Entries => _entries;

        private void OnEnable() { _index = null; }
        private void OnValidate() { _index = null; }

        public bool TryGet(string tag, out CurrencyEntry entry)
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
            _index = new Dictionary<string, CurrencyEntry>(_entries != null ? _entries.Length : 0);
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
    public struct CurrencyEntry
    {
        public string tag;
        public string displayName;
        public int startingBalance;
        public Sprite icon;
        [Tooltip("Optional format string for display. Use {0} for the value. e.g. \"{0} coins\".")]
        public string format;
    }
}
