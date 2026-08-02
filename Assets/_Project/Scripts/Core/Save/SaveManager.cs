using System.Collections.Generic;
using UnityEngine;

namespace UnityEcosystem.Core.Save
{
    /// <summary>
    /// Classes implementing this interface will receive notifications to serialize/deserialize data.
    /// </summary>
    public interface ISaveable
    {
        string SaveKey { get; }
        void PopulateSaveData(SaveDataContainer container);
        void LoadFromSaveData(SaveDataContainer container);
    }

    /// <summary>
    /// Wrapper for mapping string keys to arbitrary JSON serialization structures.
    /// </summary>
    [System.Serializable]
    public class SaveDataContainer
    {
        public List<string> keys = new();
        public List<string> values = new();

        public void SetData<T>(string subKey, T data) where T : class
        {
            string json = JsonUtility.ToJson(data);
            int idx = keys.IndexOf(subKey);
            if (idx >= 0)
            {
                values[idx] = json;
            }
            else
            {
                keys.Add(subKey);
                values.Add(json);
            }
        }

        public T GetData<T>(string subKey) where T : class
        {
            int idx = keys.IndexOf(subKey);
            if (idx >= 0)
            {
                return JsonUtility.FromJson<T>(values[idx]);
            }
            return null;
        }
    }

    /// <summary>
    /// Main manager that coordinates all saveable objects in the game.
    /// Registers ISaveable instances and saves/loads state.
    /// </summary>
    public class SaveManager
    {
        private ISaveProvider _saveProvider;
        private readonly List<ISaveable> _saveables = new();
        private string _activeProfile = "DefaultProfile";

        public SaveManager(ISaveProvider saveProvider = null)
        {
            // Default to local JSON provider with encryption enabled
            _saveProvider = saveProvider ?? new JsonSaveProvider(encrypt: true);
        }

        public void SetSaveProvider(ISaveProvider provider)
        {
            _saveProvider = provider;
        }

        public void SetActiveProfile(string profileName)
        {
            _activeProfile = profileName;
        }

        /// <summary>
        /// Register an object to be saved/loaded.
        /// </summary>
        public void RegisterSaveable(ISaveable saveable)
        {
            if (!_saveables.Contains(saveable))
            {
                _saveables.Add(saveable);
            }
        }

        /// <summary>
        /// Unregister an object.
        /// </summary>
        public void UnregisterSaveable(ISaveable saveable)
        {
            _saveables.Remove(saveable);
        }

        /// <summary>
        /// Saves all registered saveable entities' state to disk.
        /// </summary>
        public void SaveGame()
        {
            SaveDataContainer container = new();
            foreach (var saveable in _saveables)
            {
                saveable.PopulateSaveData(container);
            }

            _saveProvider.Save(_activeProfile, container);
            Debug.Log($"[SaveManager] Game state saved successfully for profile '{_activeProfile}'.");
        }

        /// <summary>
        /// Loads save data from disk and populates all registered saveable entities.
        /// </summary>
        public void LoadGame()
        {
            if (!_saveProvider.Exists(_activeProfile))
            {
                Debug.LogWarning($"[SaveManager] Save profile '{_activeProfile}' does not exist. Skipping load.");
                return;
            }

            SaveDataContainer container = _saveProvider.Load<SaveDataContainer>(_activeProfile);
            if (container == null)
            {
                Debug.LogError($"[SaveManager] Failed to load data container for profile '{_activeProfile}'.");
                return;
            }

            foreach (var saveable in _saveables)
            {
                saveable.LoadFromSaveData(container);
            }
            Debug.Log($"[SaveManager] Game state loaded successfully for profile '{_activeProfile}'.");
        }

        /// <summary>
        /// Delete the active profile save.
        /// </summary>
        public void DeleteSave()
        {
            _saveProvider.Delete(_activeProfile);
            Debug.Log($"[SaveManager] Deleted save profile '{_activeProfile}'.");
        }
    }
}
