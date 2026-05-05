using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit.Editor
{
    public static class HudWidgetsPrefabBuilder
    {
        private const string CoinDisplayPath = "Assets/Rinval/MGKit/Prefabs/CoinDisplay.prefab";
        private const string GemDisplayPath = "Assets/Rinval/MGKit/Prefabs/GemDisplay.prefab";
        private const string CoinFlyPath = "Assets/Rinval/MGKit/Prefabs/CoinFly.prefab";
        private const string StarRatingPath = "Assets/Rinval/MGKit/Prefabs/StarRating.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build HUD Widgets")]
        public static void Build()
        {
            BuildCurrencyDisplay("CoinDisplay", "coins", PrefabUiHelpers.AccentAmber, CoinDisplayPath);
            BuildCurrencyDisplay("GemDisplay", "gems", new Color(0.4f, 0.8f, 0.95f), GemDisplayPath);
            BuildCoinFly();
            BuildStarRating();
        }

        private static void BuildCurrencyDisplay(string name, string tag, Color iconColor, string path)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(HorizontalLayoutGroup));
            ((RectTransform)go.transform).sizeDelta = new Vector2(220, 80);
            var hlg = go.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            hlg.padding = new RectOffset(8, 8, 8, 8);

            var icon = PrefabUiHelpers.MakeImage(go.transform, "Icon", iconColor, false);
            ((RectTransform)icon.transform).sizeDelta = new Vector2(64, 64);

            var lbl = PrefabUiHelpers.MakeText(go.transform, "Value", "0", 36, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            ((RectTransform)lbl.transform).sizeDelta = new Vector2(140, 64);

            // CurrencyDisplay [RequireComponent(TMP_Text)] — must live on the TMP child, not the layout root.
            var display = lbl.gameObject.AddComponent<CurrencyDisplay>();
            var so = new SerializedObject(display);
            so.FindProperty("_currencyTag").stringValue = tag;
            so.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUiHelpers.SavePrefab(go, path);
            _ = prefab;
            AssetDatabase.SaveAssets();
        }

        private static void BuildCoinFly()
        {
            var go = new GameObject("CoinFly", typeof(RectTransform), typeof(Image));
            go.GetComponent<Image>().color = PrefabUiHelpers.AccentAmber;
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(48, 48);
            var prefab = PrefabUiHelpers.SavePrefab(go, CoinFlyPath);
            _ = prefab;
            AssetDatabase.SaveAssets();
        }

        private static void BuildStarRating()
        {
            var go = new GameObject("StarRating", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            ((RectTransform)go.transform).sizeDelta = new Vector2(420, 120);
            var hlg = go.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 16;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            for (int i = 0; i < 3; i++)
            {
                var s = PrefabUiHelpers.MakeImage(go.transform, "Star" + (i + 1), PrefabUiHelpers.AccentAmber, false);
                ((RectTransform)s.transform).sizeDelta = new Vector2(110, 110);
            }
            var prefab = PrefabUiHelpers.SavePrefab(go, StarRatingPath);
            _ = prefab;
            AssetDatabase.SaveAssets();
        }
    }
}
