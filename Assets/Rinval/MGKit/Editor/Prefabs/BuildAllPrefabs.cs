using UnityEditor;

namespace Rinval.MSKit.Editor
{
    /// <summary>One-click rebuild of every MGKit prefab. Useful after upgrading the package or tweaking PrefabUiHelpers theme colors.</summary>
    public static class BuildAllPrefabs
    {
        [MenuItem("Tools/MGKit/Build All Prefabs", priority = 30)]
        public static void Build()
        {
            ConsentPopupPrefabBuilder.Create();
            LoadingPanelPrefabBuilder.Build();
            HudRootPrefabBuilder.Build();
            ServiceManagerPrefabBuilder.Build();
            MGKitBootstrapPrefabBuilder.Build();

            GenericPopupPrefabBuilder.Build();
            ConfirmDialogPrefabBuilder.Build();
            ToastPrefabBuilder.Build();
            PausePanelPrefabBuilder.Build();
            SettingsPanelPrefabBuilder.Build();
            ResultPanelPrefabBuilder.Build();
            NoConnectionBannerPrefabBuilder.Build();

            HudWidgetsPrefabBuilder.Build();
            ButtonPrefabBuilder.Build();
            SceneTemplatePrefabBuilder.Build();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("MGKit Prefabs",
                "All prefabs rebuilt to:\nAssets/Rinval/MGKit/Prefabs/",
                "OK");
        }
    }
}
