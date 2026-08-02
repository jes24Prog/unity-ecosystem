using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnityEcosystem.Gameplay.Templates
{
    /// <summary>
    /// Utility class for asynchronous scene transitions.
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Asynchronously load a scene.
        /// </summary>
        public void LoadSceneAsync(string sceneName, Action<float> onProgressCallback = null, Action onCompleteCallback = null)
        {
            StartCoroutine(LoadCoroutine(sceneName, onProgressCallback, onCompleteCallback));
        }

        private IEnumerator LoadCoroutine(string sceneName, Action<float> onProgress, Action onComplete)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false;

            while (!op.isDone)
            {
                // Unity async operation progress goes from 0 to 0.9, where 0.9 is fully loaded but not activated.
                float progress = Mathf.Clamp01(op.progress / 0.9f);
                onProgress?.Invoke(progress);

                if (op.progress >= 0.9f)
                {
                    op.allowSceneActivation = true;
                }

                yield return null;
            }

            onComplete?.Invoke();
        }
    }
}
