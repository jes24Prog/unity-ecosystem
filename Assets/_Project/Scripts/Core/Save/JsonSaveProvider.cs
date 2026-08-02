using System.IO;
using UnityEngine;

namespace UnityEcosystem.Core.Save
{
    /// <summary>
    /// Save provider that serializes data into JSON files on the disk.
    /// Supports optional AES encryption.
    /// </summary>
    public class JsonSaveProvider : ISaveProvider
    {
        private readonly bool _encrypt;
        private readonly string _saveDirectory;

        public JsonSaveProvider(bool encrypt = true)
        {
            _encrypt = encrypt;
            _saveDirectory = Path.Combine(Application.persistentDataPath, "Saves");

            if (!Directory.Exists(_saveDirectory))
            {
                Directory.CreateDirectory(_saveDirectory);
            }
        }

        private string GetFilePath(string key)
        {
            return Path.Combine(_saveDirectory, $"{key}.json");
        }

        public void Save<T>(string key, T data) where T : class
        {
            string path = GetFilePath(key);
            string json = JsonUtility.ToJson(data, true);

            if (_encrypt)
            {
                json = EncryptionUtils.Encrypt(json);
            }

            File.WriteAllText(path, json);
        }

        public T Load<T>(string key) where T : class
        {
            string path = GetFilePath(key);
            if (!File.Exists(path))
            {
                Debug.LogWarning($"[JsonSaveProvider] Save file not found at path: {path}");
                return null;
            }

            string fileContent = File.ReadAllText(path);

            if (_encrypt)
            {
                fileContent = EncryptionUtils.Decrypt(fileContent);
            }

            try
            {
                return JsonUtility.FromJson<T>(fileContent);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[JsonSaveProvider] Failed to deserialize save file {key}: {ex.Message}");
                return null;
            }
        }

        public bool Exists(string key)
        {
            return File.Exists(GetFilePath(key));
        }

        public void Delete(string key)
        {
            string path = GetFilePath(key);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
