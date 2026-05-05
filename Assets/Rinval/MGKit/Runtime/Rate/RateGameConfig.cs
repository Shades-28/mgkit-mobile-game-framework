using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Designer-tunable rate-prompt rules. Replaces the hardcoded 90-day / 3-per-year defaults.</summary>
    [CreateAssetMenu(fileName = "RateGameConfig", menuName = "MGKit/Rate Game Config", order = 140)]
    public class RateGameConfig : ScriptableObject
    {
        [Tooltip("Minimum days between successive prompts (Apple StoreKit hint = 90).")]
        [Min(0)][SerializeField] private int _minDaysBetween = 90;

        [Tooltip("Maximum number of prompts to show in a single year (Apple cap = 3).")]
        [Min(1)][SerializeField] private int _maxShownPerYear = 3;

        [Tooltip("Number of app-opens before the first prompt is allowed.")]
        [Min(0)][SerializeField] private int _appOpensBeforeFirst = 5;

        [Tooltip("Optional minimum session count.")]
        [Min(0)][SerializeField] private int _minSessionsBeforeFirst = 3;

        public int MinDaysBetween => _minDaysBetween;
        public int MaxShownPerYear => _maxShownPerYear;
        public int AppOpensBeforeFirst => _appOpensBeforeFirst;
        public int MinSessionsBeforeFirst => _minSessionsBeforeFirst;
    }
}
