using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit.Editor
{
    public static class ConfirmDialogPrefabBuilder
    {
        private const string Path = "Assets/Rinval/MGKit/Prefabs/ConfirmDialog.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build Confirm Dialog")]
        public static void Build()
        {
            var canvas = PrefabUiHelpers.MakeCanvas("ConfirmDialog", sortingOrder: 1100);
            canvas.AddComponent<UIPanel>();
            canvas.AddComponent<UIPanelAutoRegister>();
            var controller = canvas.AddComponent<ConfirmDialogController>();

            PrefabUiHelpers.MakeImage(canvas.transform, "Backdrop", PrefabUiHelpers.BackdropColor, true);

            var panel = PrefabUiHelpers.MakePanelRoot(canvas.transform, "Panel", new Vector2(820, 480), PrefabUiHelpers.PanelColor);

            var title = PrefabUiHelpers.MakeText(panel.transform, "Title", "Are you sure?", 44, FontStyles.Bold);
            PrefabUiHelpers.Anchor(title.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -50), new Vector2(720, 70), pivot: new Vector2(0.5f, 1f));

            var body = PrefabUiHelpers.MakeText(panel.transform, "Body", "This action cannot be undone.", 28, FontStyles.Normal);
            body.color = PrefabUiHelpers.SubTextColor;
            PrefabUiHelpers.Anchor(body.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(720, 120));

            var yes = PrefabUiHelpers.MakeButton(panel.transform, "YesButton", "Yes", PrefabUiHelpers.AccentRed, new Vector2(330, 96));
            PrefabUiHelpers.Anchor(yes, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-180, 90), new Vector2(330, 96));

            var no = PrefabUiHelpers.MakeButton(panel.transform, "NoButton", "No", PrefabUiHelpers.SecondaryButton, new Vector2(330, 96));
            PrefabUiHelpers.Anchor(no, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(180, 90), new Vector2(330, 96));

            controller.titleText = title;
            controller.bodyText = body;
            controller.yesButton = yes.GetComponent<Button>();
            controller.noButton = no.GetComponent<Button>();

            if (canvas.GetComponent<CanvasGroup>() == null) canvas.AddComponent<CanvasGroup>();
            var prefab = PrefabUiHelpers.SavePrefab(canvas, Path);
            Selection.activeObject = prefab;
            AssetDatabase.SaveAssets();
        }
    }
}
