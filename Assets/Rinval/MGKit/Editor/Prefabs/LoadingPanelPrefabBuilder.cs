using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit.Editor
{
    /// <summary>Builds the LoadingPanel prefab — a full-screen overlay used by SceneFlowManager. SortOrder is set high enough that nothing in any scene renders on top during a transition.</summary>
    public static class LoadingPanelPrefabBuilder
    {
        private const string Path = "Assets/Rinval/MGKit/Prefabs/LoadingPanel.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build Loading Panel")]
        public static void Build()
        {
            var canvas = PrefabUiHelpers.MakeCanvas("LoadingPanel", sortingOrder: 9000);
            var cg = canvas.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.blocksRaycasts = false;
            cg.interactable = false;

            var loading = canvas.AddComponent<LoadingPanel>();

            // Solid backdrop — prevents the previous scene from peeking through.
            var bg = PrefabUiHelpers.MakeImage(canvas.transform, "Backdrop", PrefabUiHelpers.SurfaceColor, true);

            var title = PrefabUiHelpers.MakeText(canvas.transform, "Title", "Loading...", 72, FontStyles.Bold);
            PrefabUiHelpers.Anchor(title.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 140), new Vector2(900, 100));

            var slider = PrefabUiHelpers.MakeSlider(canvas.transform, "ProgressBar", 0f);
            PrefabUiHelpers.Anchor(slider, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(720, 40));

            var percent = PrefabUiHelpers.MakeText(canvas.transform, "Percent", "0%", 32, FontStyles.Bold);
            percent.color = PrefabUiHelpers.SubTextColor;
            PrefabUiHelpers.Anchor(percent.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -70), new Vector2(300, 50));

            var tip = PrefabUiHelpers.MakeText(canvas.transform, "Tip", "", 30, FontStyles.Italic);
            tip.color = PrefabUiHelpers.SubTextColor;
            PrefabUiHelpers.Anchor(tip.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -200), new Vector2(900, 100));

            // Wire LoadingPanel references via SerializedObject (private fields).
            var so = new SerializedObject(loading);
            so.FindProperty("_canvasGroup").objectReferenceValue = cg;
            so.FindProperty("_progressBar").objectReferenceValue = slider.GetComponent<Slider>();
            so.FindProperty("_percentText").objectReferenceValue = percent;
            so.FindProperty("_tipText").objectReferenceValue = tip;
            so.FindProperty("_titleText").objectReferenceValue = title;
            so.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUiHelpers.SavePrefab(canvas, Path);
            Selection.activeObject = prefab;
            AssetDatabase.SaveAssets();
        }
    }
}
