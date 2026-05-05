using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Boolean per-tutorial "has been shown" flag. Use a stable id like "intro" or "level_1_swipe" — keep them short, they live in PlayerPrefs forever.</summary>
    public static class TutorialFlags
    {
        private const string Prefix = "Rinval.MGKit.Tutorial.";

        public static bool HasShown(string id) => PlayerPrefs.GetInt(Prefix + id, 0) == 1;

        public static void MarkShown(string id)
        {
            PlayerPrefs.SetInt(Prefix + id, 1);
            PlayerPrefs.Save();
        }

        public static void Clear(string id)
        {
            PlayerPrefs.DeleteKey(Prefix + id);
            PlayerPrefs.Save();
        }
    }
}
