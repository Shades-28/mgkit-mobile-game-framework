using UnityEngine;

namespace Rinval.MSKit.Demo
{
    /// <summary>Demo scene flow helper. Lives in the bootstrap scene; once MGKitBootstrap finishes booting globals it asks SceneFlowManager to load the demo scene with the loading-overlay choreography. Lets the demo show the realistic two-scene flow without forcing buyers to write any code.</summary>
    [AddComponentMenu("MGKit/Demo/Bootstrap To Demo Loader")]
    public class BootstrapToDemoLoader : MonoBehaviour
    {
        [SerializeField] private string _sceneToLoad = "MGKitDemo";

        private void Start()
        {
            if (!MGKitBootstrap.HasInstance)
            {
                MSLogger.Warn("BootstrapToDemoLoader: no MGKitBootstrap in scene. Add one or remove this loader.");
                return;
            }
            MGKitBootstrap.Instance.ServicesReady += OnReady;
            if (MGKitBootstrap.Instance.IsReady) OnReady();
        }

        private void OnDestroy()
        {
            if (MGKitBootstrap.HasInstance) MGKitBootstrap.Instance.ServicesReady -= OnReady;
        }

        private void OnReady()
        {
            MGKitBootstrap.Instance.ServicesReady -= OnReady;
            if (SceneFlowManager.HasInstance)
                SceneFlowManager.Instance.GoTo(_sceneToLoad);
            else
                SceneLoader.LoadAsync(_sceneToLoad, SceneTransition.None);
        }
    }
}
