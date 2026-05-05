using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit.Editor
{
    public static class ToastPrefabBuilder
    {
        private const string ToastPath = "Assets/Rinval/MGKit/Prefabs/Toast.prefab";
        private const string QueuePath = "Assets/Rinval/MGKit/Prefabs/ToastQueue.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build Toast + ToastQueue")]
        public static void Build()
        {
            // -- Toast prefab (single notification UI) --
            var toastGo = new GameObject("Toast", typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(Toast));
            var bg = toastGo.GetComponent<Image>();
            bg.color = new Color(0.18f, 0.20f, 0.27f, 0.95f);
            var rt = (RectTransform)toastGo.transform;
            rt.sizeDelta = new Vector2(700, 110);

            var lbl = PrefabUiHelpers.MakeText(toastGo.transform, "Label", "Toast", 32, FontStyles.Bold);
            var lblRt = (RectTransform)lbl.transform;
            lblRt.anchorMin = Vector2.zero; lblRt.anchorMax = Vector2.one;
            lblRt.offsetMin = new Vector2(40, 0); lblRt.offsetMax = new Vector2(-40, 0);

            var toast = toastGo.GetComponent<Toast>();
            toast.background = bg;
            toast.canvasGroup = toastGo.GetComponent<CanvasGroup>();
            toast.labelText = lbl;

            var toastPrefab = PrefabUiHelpers.SavePrefab(toastGo, ToastPath);

            // -- ToastQueue prefab (Canvas + queue + reference to toast prefab) --
            var canvas = PrefabUiHelpers.MakeCanvas("ToastQueue", sortingOrder: 1500);
            var spawnRoot = new GameObject("SpawnRoot", typeof(RectTransform), typeof(VerticalLayoutGroup));
            spawnRoot.transform.SetParent(canvas.transform, false);
            PrefabUiHelpers.Anchor(spawnRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 200), new Vector2(700, 600), pivot: new Vector2(0.5f, 0f));
            var vlg = spawnRoot.GetComponent<VerticalLayoutGroup>();
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;
            vlg.spacing = 12;
            vlg.childAlignment = TextAnchor.LowerCenter;

            var queue = canvas.AddComponent<ToastQueue>();
            var so = new SerializedObject(queue);
            so.FindProperty("_toastPrefab").objectReferenceValue = toastPrefab.GetComponent<Toast>();
            so.FindProperty("_spawnRoot").objectReferenceValue = spawnRoot.GetComponent<RectTransform>();
            so.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUiHelpers.SavePrefab(canvas, QueuePath);
            Selection.activeObject = prefab;
            AssetDatabase.SaveAssets();
        }
    }
}
