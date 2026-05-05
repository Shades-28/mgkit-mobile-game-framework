using UnityEditor;
using UnityEngine;

namespace Rinval.MSKit.Editor
{
    /// <summary>Empty scene-scoped ServiceManager. Drop in any scene that needs scene services and add children.</summary>
    public static class ServiceManagerPrefabBuilder
    {
        private const string Path = "Assets/Rinval/MGKit/Prefabs/ServiceManager.prefab";

        [MenuItem("Tools/MGKit/Prefabs/Build ServiceManager")]
        public static void Build()
        {
            var go = new GameObject("ServiceManager");
            go.AddComponent<ServiceManager>();
            var prefab = PrefabUiHelpers.SavePrefab(go, Path);
            Selection.activeObject = prefab;
            AssetDatabase.SaveAssets();
        }
    }
}
