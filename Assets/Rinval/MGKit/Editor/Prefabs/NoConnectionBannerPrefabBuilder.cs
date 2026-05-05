using TMPro;
using UnityEditor;
using UnityEngine;

namespace Rinval.MSKit.Editor
{
    public static class NoConnectionBannerPrefabBuilder
    {
        private const string Path = "Assets/Rinval/MGKit/Prefabs/NoConnectionBanner.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build No Connection Banner")]
        public static void Build()
        {
            var canvas = PrefabUiHelpers.MakeCanvas("NoConnectionBanner", sortingOrder: 1300);

            var banner = PrefabUiHelpers.MakeImage(canvas.transform, "Banner", PrefabUiHelpers.AccentRed, false);
            banner.AddComponent<CanvasGroup>();
            banner.AddComponent<ConnectivityBanner>();
            var rt = (RectTransform)banner.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0, 120);
            rt.anchoredPosition = new Vector2(0, 200); // off-screen above the top edge

            var lbl = PrefabUiHelpers.MakeText(banner.transform, "Label", "No internet connection", 32, FontStyles.Bold);
            PrefabUiHelpers.Anchor(lbl.gameObject, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var lblRt = (RectTransform)lbl.transform;
            lblRt.offsetMin = lblRt.offsetMax = Vector2.zero;

            var prefab = PrefabUiHelpers.SavePrefab(canvas, Path);
            Selection.activeObject = prefab;
            AssetDatabase.SaveAssets();
        }
    }
}
