using System.Collections;
using UnityEngine;

namespace Rinval.MSKit
{
    internal class CoroutineRunner : MonoBehaviour
    {
        private static CoroutineRunner _i;
        public static void Run(IEnumerator r)
        {
            if (_i == null)
            {
                var go = new GameObject("Rinval.MGKit.CoroutineRunner");
                if (Application.isPlaying) DontDestroyOnLoad(go);
                _i = go.AddComponent<CoroutineRunner>();
            }
            _i.StartCoroutine(r);
        }
    }
}
