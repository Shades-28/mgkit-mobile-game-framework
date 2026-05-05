using System.Collections.Generic;
using UnityEngine;

namespace Rinval.MSKit
{
    public enum PanelAnimation { None, Fade, SlideFromBottom, SlideFromTop, SlideFromLeft, SlideFromRight, ScalePop }

    /// <summary>One config covers UIManager + PopupQueue: default panel animation/timing, backdrop color, and the tag→popup-prefab map. Drop on UIManager.config and PopupQueue.config — same asset can serve both.</summary>
    [CreateAssetMenu(fileName = "UIConfig", menuName = "MGKit/UI Config", order = 170)]
    public class UIConfig : ScriptableObject, IDataLibrary<PopupEntry>
    {
        [Header("Panel animation defaults")]
        public PanelAnimation defaultShowAnimation = PanelAnimation.SlideFromBottom;
        public PanelAnimation defaultHideAnimation = PanelAnimation.SlideFromBottom;

        [Header("Timing")]
        [Range(0f, 2f)] public float showDuration = 0.25f;
        [Range(0f, 2f)] public float hideDuration = 0.2f;

        [Header("Curves")]
        public AnimationCurve showCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        public AnimationCurve hideCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        [Header("Backdrop")]
        public Color backdropColor = new Color(0, 0, 0, 0.7f);

        [Header("Popup library (tag → prefab)")]
        [SerializeField] private PopupEntry[] _popups;

        public PopupEntry[] Popups => _popups;

        private Dictionary<string, PopupEntry> _index;

        private void OnEnable() { _index = null; }
        private void OnValidate() { _index = null; }

        public bool TryGet(string tag, out PopupEntry entry)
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
            _index = new Dictionary<string, PopupEntry>(_popups != null ? _popups.Length : 0);
            if (_popups == null) return;
            for (int i = 0; i < _popups.Length; i++)
            {
                var e = _popups[i];
                if (string.IsNullOrEmpty(e.tag)) continue;
                _index[e.tag] = e;
            }
        }
    }

    [System.Serializable]
    public struct PopupEntry
    {
        public string tag;
        public GameObject prefab;
        [Tooltip("Higher priority shows first when multiple popups are queued.")]
        public int defaultPriority;
    }
}
