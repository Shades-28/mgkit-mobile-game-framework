using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit.Editor
{
    public static class ResultPanelPrefabBuilder
    {
        private const string Path = "Assets/Rinval/MGKit/Prefabs/ResultPanel.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build Result Panel")]
        public static void Build()
        {
            var canvas = PrefabUiHelpers.MakeCanvas("ResultPanel", sortingOrder: 1050);
            canvas.AddComponent<ResultPanel>();
            canvas.AddComponent<UIPanelAutoRegister>();

            PrefabUiHelpers.MakeImage(canvas.transform, "Backdrop", PrefabUiHelpers.BackdropColor, true);
            var panel = PrefabUiHelpers.MakePanelRoot(canvas.transform, "Panel", new Vector2(900, 1100), PrefabUiHelpers.PanelColor);

            var title = PrefabUiHelpers.MakeText(panel.transform, "Title", "Level Complete!", 60, FontStyles.Bold);
            PrefabUiHelpers.Anchor(title.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -90), new Vector2(800, 80), pivot: new Vector2(0.5f, 1f));

            // 3 stars row
            var starsRoot = new GameObject("StarsRoot", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            starsRoot.transform.SetParent(panel.transform, false);
            PrefabUiHelpers.Anchor(starsRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -240), new Vector2(540, 180), pivot: new Vector2(0.5f, 1f));
            var hlg = starsRoot.GetComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.spacing = 30;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var stars = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                var star = PrefabUiHelpers.MakeImage(starsRoot.transform, "Star" + (i + 1), PrefabUiHelpers.AccentAmber, false);
                var rt = (RectTransform)star.transform;
                rt.sizeDelta = new Vector2(140, 140);
                stars[i] = star.GetComponent<Image>();
            }

            // Reward count
            var reward = PrefabUiHelpers.MakeText(panel.transform, "RewardText", "+0", 56, FontStyles.Bold);
            reward.color = PrefabUiHelpers.AccentAmber;
            PrefabUiHelpers.Anchor(reward.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(700, 90));

            var continueBtn = PrefabUiHelpers.MakeButton(panel.transform, "ContinueButton", "Continue", PrefabUiHelpers.AccentBlue, new Vector2(680, 110));
            PrefabUiHelpers.Anchor(continueBtn, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 240), new Vector2(680, 110));

            var retryBtn = PrefabUiHelpers.MakeButton(panel.transform, "RetryButton", "Retry", PrefabUiHelpers.SecondaryButton, new Vector2(680, 96));
            PrefabUiHelpers.Anchor(retryBtn, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 110), new Vector2(680, 96));

            var rp = canvas.GetComponent<ResultPanel>();
            rp.titleText = title;
            rp.stars = stars;
            rp.rewardText = reward;
            rp.continueButton = continueBtn.GetComponent<Button>();
            rp.retryButton = retryBtn.GetComponent<Button>();

            if (canvas.GetComponent<CanvasGroup>() == null) canvas.AddComponent<CanvasGroup>();
            var prefab = PrefabUiHelpers.SavePrefab(canvas, Path);
            Selection.activeObject = prefab;
            AssetDatabase.SaveAssets();
        }
    }
}
