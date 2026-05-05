using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit.Editor
{
    public static class SceneTemplatePrefabBuilder
    {
        private const string MainMenuPath = "Assets/Rinval/MGKit/Prefabs/MainMenuTemplate.prefab";
        private const string GameplayHudPath = "Assets/Rinval/MGKit/Prefabs/GameplayHudTemplate.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build Scene Templates")]
        public static void Build()
        {
            BuildMainMenu();
            BuildGameplayHud();
        }

        private static void BuildMainMenu()
        {
            var canvas = PrefabUiHelpers.MakeCanvas("MainMenuTemplate", sortingOrder: 50);
            canvas.AddComponent<SafeAreaFitter>();

            PrefabUiHelpers.MakeImage(canvas.transform, "Background", PrefabUiHelpers.SurfaceColor, true);

            var title = PrefabUiHelpers.MakeText(canvas.transform, "GameTitle", "GAME TITLE", 96, FontStyles.Bold);
            PrefabUiHelpers.Anchor(title.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 400), new Vector2(900, 140));

            CreateMenuButton(canvas.transform, "PlayButton", "PLAY", PrefabUiHelpers.AccentGreen, 0);
            CreateMenuButton(canvas.transform, "SettingsButton", "SETTINGS", PrefabUiHelpers.SecondaryButton, 1);
            CreateMenuButton(canvas.transform, "QuitButton", "QUIT", PrefabUiHelpers.SecondaryButton, 2);

            var version = PrefabUiHelpers.MakeText(canvas.transform, "Version", "v1.0.0", 24, FontStyles.Italic);
            version.color = PrefabUiHelpers.SubTextColor;
            PrefabUiHelpers.Anchor(version.gameObject, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 60), new Vector2(300, 40));

            var prefab = PrefabUiHelpers.SavePrefab(canvas, MainMenuPath);
            _ = prefab;
            AssetDatabase.SaveAssets();
        }

        private static void CreateMenuButton(Transform parent, string name, string label, Color color, int index)
        {
            var btn = PrefabUiHelpers.MakeButton(parent, name, label, color, new Vector2(680, 120), fontSize: 38);
            float y = 80 - index * 150;
            PrefabUiHelpers.Anchor(btn, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(680, 120));
        }

        private static void BuildGameplayHud()
        {
            var canvas = PrefabUiHelpers.MakeCanvas("GameplayHudTemplate", sortingOrder: 100);
            canvas.AddComponent<SafeAreaFitter>();

            // Coin display top-right.
            var coinHolder = new GameObject("CoinDisplayHolder", typeof(RectTransform));
            coinHolder.transform.SetParent(canvas.transform, false);
            PrefabUiHelpers.Anchor(coinHolder, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-30, -30), new Vector2(220, 80), pivot: new Vector2(1f, 1f));
            // Coins icon + number — built inline so the HUD prefab is self-contained.
            var coinIcon = PrefabUiHelpers.MakeImage(coinHolder.transform, "Icon", PrefabUiHelpers.AccentAmber, false);
            var coinIconRt = (RectTransform)coinIcon.transform;
            coinIconRt.anchorMin = coinIconRt.anchorMax = new Vector2(0, 0.5f);
            coinIconRt.pivot = new Vector2(0, 0.5f);
            coinIconRt.sizeDelta = new Vector2(64, 64);
            coinIconRt.anchoredPosition = Vector2.zero;
            var coinText = PrefabUiHelpers.MakeText(coinHolder.transform, "Value", "0", 36, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            var coinTextRt = (RectTransform)coinText.transform;
            coinTextRt.anchorMin = coinTextRt.anchorMax = new Vector2(0, 0.5f);
            coinTextRt.pivot = new Vector2(0, 0.5f);
            coinTextRt.sizeDelta = new Vector2(140, 64);
            coinTextRt.anchoredPosition = new Vector2(76, 0);
            // CurrencyDisplay [RequireComponent(TMP_Text)] — attach to the TMP child, not the holder.
            var coinDisplay = coinText.gameObject.AddComponent<CurrencyDisplay>();
            var so = new SerializedObject(coinDisplay);
            so.FindProperty("_currencyTag").stringValue = "coins";
            so.ApplyModifiedPropertiesWithoutUndo();

            // Pause button top-left.
            var pauseBtn = PrefabUiHelpers.MakeButton(canvas.transform, "PauseButton", "II", PrefabUiHelpers.SecondaryButton, new Vector2(96, 96), fontSize: 38);
            PrefabUiHelpers.Anchor(pauseBtn, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30, -30), new Vector2(96, 96), pivot: new Vector2(0f, 1f));

            // Score text top-center.
            var score = PrefabUiHelpers.MakeText(canvas.transform, "ScoreText", "Score: 0", 38, FontStyles.Bold);
            PrefabUiHelpers.Anchor(score.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -50), new Vector2(420, 60), pivot: new Vector2(0.5f, 1f));

            var prefab = PrefabUiHelpers.SavePrefab(canvas, GameplayHudPath);
            _ = prefab;
            AssetDatabase.SaveAssets();
        }
    }
}
