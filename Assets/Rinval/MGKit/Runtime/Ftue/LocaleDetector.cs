using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Coarse system-language detection. Returns the device's language as a two-letter ISO code; unknown languages collapse to "en". Buyers integrating Unity Localization should use that instead — this is for kits that just need to pick the right copy at startup.</summary>
    public static class LocaleDetector
    {
        public static SystemLanguage Language => Application.systemLanguage;

        public static string TwoLetterCode
        {
            get
            {
                switch (Application.systemLanguage)
                {
                    case SystemLanguage.English: return "en";
                    case SystemLanguage.Spanish: return "es";
                    case SystemLanguage.French: return "fr";
                    case SystemLanguage.German: return "de";
                    case SystemLanguage.Japanese: return "ja";
                    case SystemLanguage.Korean: return "ko";
                    case SystemLanguage.ChineseSimplified: return "zh";
                    case SystemLanguage.ChineseTraditional: return "zh";
                    case SystemLanguage.Portuguese: return "pt";
                    case SystemLanguage.Italian: return "it";
                    case SystemLanguage.Russian: return "ru";
                    case SystemLanguage.Dutch: return "nl";
                    case SystemLanguage.Polish: return "pl";
                    case SystemLanguage.Turkish: return "tr";
                    case SystemLanguage.Arabic: return "ar";
                    default: return "en";
                }
            }
        }
    }
}
