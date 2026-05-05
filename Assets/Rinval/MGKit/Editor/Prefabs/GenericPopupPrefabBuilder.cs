using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit.Editor
{
    public static class GenericPopupPrefabBuilder
    {
        private const string Path = "Assets/Rinval/MGKit/Prefabs/GenericPopup.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build Generic Popup")]
        public static void Build()
        {
            var canvas = PrefabUiHelpers.MakeCanvas("GenericPopup", sortingOrder: 1000);
            canvas.AddComponent<UIPanel>();
            canvas.AddComponent<UIPanelAutoRegister>();
            var controller = canvas.AddComponent<GenericPopupController>();

            var backdrop = PrefabUiHelpers.MakeImage(canvas.transform, "Backdrop", PrefabUiHelpers.BackdropColor, true);
            _ = backdrop;

            var panel = PrefabUiHelpers.MakePanelRoot(canvas.transform, "Panel", new Vector2(820, 600), PrefabUiHelpers.PanelColor);

            var title = PrefabUiHelpers.MakeText(panel.transform, "Title", "Title", 48, FontStyles.Bold);
            PrefabUiHelpers.Anchor(title.gameObject, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -50), new Vector2(720, 70), pivot: new Vector2(0.5f, 1f));

            var body = PrefabUiHelpers.MakeText(panel.transform, "Body", "Body text goes here.", 30, FontStyles.Normal);
            body.color = PrefabUiHelpers.SubTextColor;
            PrefabUiHelpers.Anchor(body.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 50), new Vector2(720, 240));

            var ok = PrefabUiHelpers.MakeButton(panel.transform, "OkButton", "OK", PrefabUiHelpers.AccentBlue, new Vector2(680, 96));
            PrefabUiHelpers.Anchor(ok, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 90), new Vector2(680, 96));

            controller.titleText = title;
            controller.bodyText = body;
            controller.okButton = ok.GetComponent<Button>();

            CanvasGroup cg = canvas.GetComponent<CanvasGroup>();
            if (cg == null) cg = canvas.AddComponent<CanvasGroup>();

            var prefab = PrefabUiHelpers.SavePrefab(canvas, Path);
            Selection.activeObject = prefab;
            AssetDatabase.SaveAssets();
        }
    }
}
