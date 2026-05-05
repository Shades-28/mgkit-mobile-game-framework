using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>One-flag tracker for "is this the very first time the user opened the app?". Set by Bootstrap after the consent flow resolves so unfinished first launches don't get marked as "seen".</summary>
    public static class FirstLaunch
    {
        private const string Key = "Rinval.MGKit.FirstLaunch";

        public static bool IsFirstLaunch => PlayerPrefs.GetInt(Key, 0) == 0;

        public static void MarkLaunched()
        {
            PlayerPrefs.SetInt(Key, 1);
            PlayerPrefs.Save();
        }

        public static void ResetForTests()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
