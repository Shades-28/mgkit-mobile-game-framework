using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Game-wide tunables. Buyers add their own fields (lives, score-per-coin, level count, etc.) — this ships with mobile-relevant defaults.</summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "MGKit/Game Config", order = 110)]
    public class GameConfig : ScriptableObject
    {
        [Header("Performance")]
        [Tooltip("Application.targetFrameRate at boot. -1 to leave unset.")]
        public int targetFrameRate = 60;

        [Header("Defaults")]
        public int defaultLives = 3;
        public int scorePerCoin = 10;

        [Header("Level Flow")]
        [Tooltip("Total number of levels. Buyer can ignore if their game is endless.")]
        public int totalLevels = 0;

        [Tooltip("Initial scene loaded after the boot/main-menu sequence. Empty = let the game manager decide.")]
        public string initialGameplayScene = "";
    }
}
