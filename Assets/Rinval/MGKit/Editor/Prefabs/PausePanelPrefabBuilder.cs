using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit.Editor
{
    public static class PausePanelPrefabBuilder
    {
        private const string Path = "Assets/Rinval/MGKit/Prefabs/PausePanel.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build Pause Panel")]
        public static void Build()
        {
            var canvas = PrefabUiHelpers.MakeCanvas("PausePanel", sortingOrder: 900);
            canvas.AddComponent<UIPanel>();
            canvas.AddComponent<UIPanelAutoRegister>();
            var controller = canvas.AddComponent<PausePanelController>();

            PrefabUiHelpers.MakeImage(canvas.transform, "Backdrop", PrefabUiHelpers.BackdropColor, true);
            var panel = PrefabUiHelpers.MakePanelRoot(canvas.transform, "Panel", new Vector2(820, 1100), PrefabUiHelpers.PanelColor);

            var title = PrefabUiHelpers.MakeText(panel.transform, "Title", "Paused", 64, FontStyles.Bold);
            PrefabUiHelpers.Anchor(title.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -80), new Vector2(720, 90), pivot: new Vector2(0.5f, 1f));

            var resumeBtn = CreateButton(panel.transform, "ResumeButton", "Resume", PrefabUiHelpers.AccentGreen, 1);
            var restartBtn = CreateButton(panel.transform, "RestartButton", "Restart", PrefabUiHelpers.AccentBlue, 2);
            var settingsBtn = CreateButton(panel.transform, "SettingsButton", "Settings", PrefabUiHelpers.SecondaryButton, 3);
            var menuBtn = CreateButton(panel.transform, "MainMenuButton", "Main Menu", PrefabUiHelpers.SecondaryButton, 4);

            controller.resumeButton = resumeBtn.GetComponent<Button>();
            controller.restartButton = restartBtn.GetComponent<Button>();
            controller.settingsButton = settingsBtn.GetComponent<Button>();
            controller.mainMenuButton = menuBtn.GetComponent<Button>();
            controller.settingsPanelId = "SettingsPanel";

            if (canvas.GetComponent<CanvasGroup>() == null) canvas.AddComponent<CanvasGroup>();
            var prefab = PrefabUiHelpers.SavePrefab(canvas, Path);
            Selection.activeObject = prefab;
            AssetDatabase.SaveAssets();
        }

        private static GameObject CreateButton(Transform parent, string name, string label, Color bg, int row)
        {
            var btn = PrefabUiHelpers.MakeButton(parent, name, label, bg, new Vector2(680, 110));
            float y = -260 - (row - 1) * 140;
            PrefabUiHelpers.Anchor(btn, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, y), new Vector2(680, 110), pivot: new Vector2(0.5f, 1f));
            return btn;
        }
    }
}
