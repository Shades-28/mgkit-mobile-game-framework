using UnityEditor;
using UnityEngine;

namespace Rinval.MSKit.Editor
{
    /// <summary>Builds the MGKitBootstrap prefab with all global services + the LoadingPanel + SceneFlowManager parented as children. Drag into scene 0 of any new project and you're booted with full transition machinery.</summary>
    public static class MGKitBootstrapPrefabBuilder
    {
        private const string Path = "Assets/Rinval/MGKit/Prefabs/MGKitBootstrap.prefab";
        private const string LoadingPanelPath = "Assets/Rinval/MGKit/Prefabs/LoadingPanel.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build MGKitBootstrap")]
        public static void Build()
        {
            var root = new GameObject("MGKitBootstrap");
            var bootstrap = root.AddComponent<MGKitBootstrap>();

            var audio = AddChildService<AudioManager>(root.transform, "AudioManager");
            var haptic = AddChildService<HapticManager>(root.transform, "HapticManager");
            var consent = AddChildService<ConsentService>(root.transform, "ConsentService");
            var rate = AddChildService<RateGameService>(root.transform, "RateGameService");
            var connectivityGo = new GameObject("ConnectivityWatcher");
            connectivityGo.transform.SetParent(root.transform, false);
            var connectivity = connectivityGo.AddComponent<ConnectivityWatcher>();

            var flow = AddChildService<SceneFlowManager>(root.transform, "SceneFlowManager");

            LoadingPanel loadingPanel = null;
            var loadingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(LoadingPanelPath);
            if (loadingPrefab != null)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(loadingPrefab);
                instance.name = "LoadingPanel";
                instance.transform.SetParent(root.transform, false);
                loadingPanel = instance.GetComponent<LoadingPanel>();
            }
            else
            {
                Debug.LogWarning($"MGKitBootstrapPrefabBuilder: {LoadingPanelPath} not found; build the Loading Panel prefab first or run Build All Prefabs.");
            }

            if (loadingPanel != null)
            {
                var flowSo = new SerializedObject(flow);
                flowSo.FindProperty("_loadingPanel").objectReferenceValue = loadingPanel;
                flowSo.ApplyModifiedPropertiesWithoutUndo();

                var bsSo = new SerializedObject(bootstrap);
                bsSo.FindProperty("_loadingPanel").objectReferenceValue = loadingPanel;
                bsSo.ApplyModifiedPropertiesWithoutUndo();
            }

            var so = new SerializedObject(bootstrap);
            var prop = so.FindProperty("_services");
            prop.arraySize = 6;
            prop.GetArrayElementAtIndex(0).objectReferenceValue = consent;
            prop.GetArrayElementAtIndex(1).objectReferenceValue = audio;
            prop.GetArrayElementAtIndex(2).objectReferenceValue = haptic;
            prop.GetArrayElementAtIndex(3).objectReferenceValue = rate;
            prop.GetArrayElementAtIndex(4).objectReferenceValue = connectivity;
            prop.GetArrayElementAtIndex(5).objectReferenceValue = flow;
            so.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUiHelpers.SavePrefab(root, Path);
            Selection.activeObject = prefab;
            AssetDatabase.SaveAssets();
        }

        private static T AddChildService<T>(Transform parent, string name) where T : MonoBehaviour
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.AddComponent<T>();
        }
    }
}
