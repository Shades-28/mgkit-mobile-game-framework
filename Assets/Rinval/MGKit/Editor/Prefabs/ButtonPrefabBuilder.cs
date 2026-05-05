using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit.Editor
{
    public static class ButtonPrefabBuilder
    {
        private const string RatePath = "Assets/Rinval/MGKit/Prefabs/RateUsButton.prefab";
        private const string PrivacyPath = "Assets/Rinval/MGKit/Prefabs/ManagePrivacyButton.prefab";
        private const string NoAdsPath = "Assets/Rinval/MGKit/Prefabs/NoAdsButton.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build Buttons")]
        public static void Build()
        {
            BuildSimpleButton("RateUsButton", "Rate Us", PrefabUiHelpers.AccentAmber, RatePath, attachRate: true);
            BuildSimpleButton("ManagePrivacyButton", "Manage Privacy", PrefabUiHelpers.SecondaryButton, PrivacyPath, attachConsent: true);
            BuildNoAdsButton();
        }

        private static GameObject BuildSimpleButton(string name, string label, Color color, string path, bool attachRate = false, bool attachConsent = false)
        {
            var go = PrefabUiHelpers.MakeButton(null, name, label, color, new Vector2(420, 96), fontSize: 30);
            // Container has no parent, prefab-saved as standalone.
            if (attachRate) go.AddComponent<RateGameButton>();
            if (attachConsent) go.AddComponent<ConsentManageButton>();
            var prefab = PrefabUiHelpers.SavePrefab(go, path);
            return prefab;
        }

        private static void BuildNoAdsButton()
        {
            var go = PrefabUiHelpers.MakeButton(null, "NoAdsButton", "Remove Ads", PrefabUiHelpers.AccentGreen, new Vector2(420, 96), fontSize: 30);
            go.AddComponent<NoAdsButton>();
            var prefab = PrefabUiHelpers.SavePrefab(go, NoAdsPath);
            _ = prefab;
            AssetDatabase.SaveAssets();
        }
    }
}
