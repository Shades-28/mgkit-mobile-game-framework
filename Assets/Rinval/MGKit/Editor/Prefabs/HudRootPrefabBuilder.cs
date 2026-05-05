using UnityEditor;
using UnityEngine;

namespace Rinval.MSKit.Editor
{
    public static class HudRootPrefabBuilder
    {
        private const string Path = "Assets/Rinval/MGKit/Prefabs/HudRoot.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build HUD Root")]
        public static void Build()
        {
            var canvas = PrefabUiHelpers.MakeCanvas("HudRoot", sortingOrder: 100);
            canvas.AddComponent<SafeAreaFitter>();
            // Empty intentionally — buyer adds CoinDisplay, score text, pause button, etc. as children.
            var prefab = PrefabUiHelpers.SavePrefab(canvas, Path);
            Selection.activeObject = prefab;
            AssetDatabase.SaveAssets();
        }
    }
}
