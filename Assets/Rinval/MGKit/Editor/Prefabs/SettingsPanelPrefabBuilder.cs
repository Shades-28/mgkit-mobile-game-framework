using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit.Editor
{
    public static class SettingsPanelPrefabBuilder
    {
        private const string Path = "Assets/Rinval/MGKit/Prefabs/SettingsPanel.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build Settings Panel")]
        public static void Build()
        {
            var canvas = PrefabUiHelpers.MakeCanvas("SettingsPanel", sortingOrder: 950);
            canvas.AddComponent<UIPanel>();
            canvas.AddComponent<UIPanelAutoRegister>();
            var controller = canvas.AddComponent<SettingsPanelController>();

            PrefabUiHelpers.MakeImage(canvas.transform, "Backdrop", PrefabUiHelpers.BackdropColor, true);
            var panel = PrefabUiHelpers.MakePanelRoot(canvas.transform, "Panel", new Vector2(900, 1300), PrefabUiHelpers.PanelColor);

            var title = PrefabUiHelpers.MakeText(panel.transform, "Title", "Settings", 56, FontStyles.Bold);
            PrefabUiHelpers.Anchor(title.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -70), new Vector2(720, 80), pivot: new Vector2(0.5f, 1f));

            var sfxSlider = CreateSliderRow(panel.transform, "SfxRow", "SFX Volume", 1, 1f);
            var musicSlider = CreateSliderRow(panel.transform, "MusicRow", "Music Volume", 2, 1f);
            var hapticsToggle = CreateToggleRow(panel.transform, "HapticsRow", "Haptics", 3, true);

            // Manage Privacy is self-wired via ConsentManageButton.
            var manageBtn = PrefabUiHelpers.MakeButton(panel.transform, "ManagePrivacyButton", "Manage Privacy", PrefabUiHelpers.SecondaryButton, new Vector2(680, 96));
            manageBtn.AddComponent<ConsentManageButton>();
            PrefabUiHelpers.Anchor(manageBtn, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 240), new Vector2(680, 96));

            var closeBtn = PrefabUiHelpers.MakeButton(panel.transform, "CloseButton", "Close", PrefabUiHelpers.AccentBlue, new Vector2(680, 110));
            PrefabUiHelpers.Anchor(closeBtn, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 100), new Vector2(680, 110));

            controller.sfxSlider = sfxSlider;
            controller.musicSlider = musicSlider;
            controller.hapticsToggle = hapticsToggle;
            controller.closeButton = closeBtn.GetComponent<Button>();

            if (canvas.GetComponent<CanvasGroup>() == null) canvas.AddComponent<CanvasGroup>();
            var prefab = PrefabUiHelpers.SavePrefab(canvas, Path);
            Selection.activeObject = prefab;
            AssetDatabase.SaveAssets();
        }

        private static Slider CreateSliderRow(Transform parent, string name, string label, int row, float startValue)
        {
            float y = -200 - (row - 1) * 120;
            var lbl = PrefabUiHelpers.MakeText(parent, name + "Label", label, 30, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            lbl.color = PrefabUiHelpers.SubTextColor;
            PrefabUiHelpers.Anchor(lbl.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-160, y), new Vector2(360, 60), pivot: new Vector2(0.5f, 0.5f));

            var s = PrefabUiHelpers.MakeSlider(parent, name + "Slider", startValue);
            PrefabUiHelpers.Anchor(s, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(160, y), new Vector2(380, 50), pivot: new Vector2(0.5f, 0.5f));
            return s.GetComponent<Slider>();
        }

        private static Toggle CreateToggleRow(Transform parent, string name, string label, int row, bool startOn)
        {
            float y = -200 - (row - 1) * 120;
            var lbl = PrefabUiHelpers.MakeText(parent, name + "Label", label, 30, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            lbl.color = PrefabUiHelpers.SubTextColor;
            PrefabUiHelpers.Anchor(lbl.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-160, y), new Vector2(360, 60), pivot: new Vector2(0.5f, 0.5f));

            var t = PrefabUiHelpers.MakeToggle(parent, name + "Toggle", "", startOn);
            PrefabUiHelpers.Anchor(t, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(160, y), new Vector2(60, 60), pivot: new Vector2(0.5f, 0.5f));
            return t.GetComponent<Toggle>();
        }
    }
}
