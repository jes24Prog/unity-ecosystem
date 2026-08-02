using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if USE_ADDRESSABLES
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
#endif

namespace UnityEcosystem.Core.Performance
{
    /// <summary>
    /// Decoupled loader for Addressables or Resources folder.
    /// Uses preprocessors to prevent compilation errors if Addressables package is not installed.
    /// </summary>
    public class AddressableLoader : MonoBehaviour
    {
        public static AddressableLoader Instance { get; private set; }

        private readonly Dictionary<string, object> _loadedAssets = new();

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
        /// Loads an asset asynchronously.
        /// </summary>
        public void LoadAssetAsync<T>(string key, Action<T> onComplete) where T : UnityEngine.Object
        {
            if (_loadedAssets.TryGetValue(key, out var cachedAsset))
            {
                onComplete?.Invoke((T)cachedAsset);
                return;
            }

            StartCoroutine(LoadAssetCoroutine(key, onComplete));
        }

        private IEnumerator LoadAssetCoroutine<T>(string key, Action<T> onComplete) where T : UnityEngine.Object
        {
#if USE_ADDRESSABLES
            AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(key);
            yield return handle;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                T asset = handle.Result;
                _loadedAssets[key] = asset;
                onComplete?.Invoke(asset);
            }
            else
            {
                Debug.LogError($"[AddressableLoader] Failed to load addressable asset: {key}");
                onComplete?.Invoke(null);
            }
#else
            // Fallback to standard Resources async loading
            ResourceRequest request = Resources.LoadAsync<T>(key);
            yield return request;

            if (request.asset != null)
            {
                T asset = (T)request.asset;
                _loadedAssets[key] = asset;
                onComplete?.Invoke(asset);
            }
            else
            {
                Debug.LogWarning($"[AddressableLoader] Failed to load resource asset: {key}. Addressables package not enabled.");
                onComplete?.Invoke(null);
            }
#endif
        }

        /// <summary>
        /// Releases a loaded asset.
        /// </summary>
        public void ReleaseAsset(string key)
        {
            if (_loadedAssets.TryGetValue(key, out var asset))
            {
#if USE_ADDRESSABLES
                Addressables.Release(asset);
#else
                // Resources unloading
                Resources.UnloadAsset((UnityEngine.Object)asset);
#endif
                _loadedAssets.Remove(key);
                Debug.Log($"[AddressableLoader] Released asset: {key}");
            }
        }
    }
}
