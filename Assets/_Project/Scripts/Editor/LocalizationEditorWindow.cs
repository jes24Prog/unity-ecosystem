using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using UnityEcosystem.Gameplay.Localization;

namespace UnityEcosystem.Editor
{
    /// <summary>
    /// Custom editor window for managing localization keys and values.
    /// </summary>
    public class LocalizationEditorWindow : EditorWindow
    {
        private string _newKey = "new_key";
        private string _newValue = "Translation";

        [MenuItem("Ecosystem/Tools/Localization Editor")]
        public static void ShowWindow()
        {
            GetWindow<LocalizationEditorWindow>("Localization Editor");
        }

        private void OnGUI()
        {
            GUILayout.Label("Localization Database Editor", EditorStyles.boldLabel);

            // Add new translation item
            EditorGUILayout.Space();
            GUILayout.Label("Add New Translation", EditorStyles.miniBoldLabel);
            _newKey = EditorGUILayout.TextField("Key", _newKey);
            _newValue = EditorGUILayout.TextField("Value", _newValue);

            if (GUILayout.Button("Add Entry"))
            {
                if (string.IsNullOrEmpty(_newKey))
                {
                    Debug.LogWarning("[LocalizationEditor] Key cannot be empty.");
                    return;
                }
                LocalizationSystem.SetTranslation(_newKey, _newValue);
                Debug.Log($"[LocalizationEditor] Added entry: {_newKey} = '{_newValue}'");
            }

            // List existing items
            EditorGUILayout.Space();
            GUILayout.Label("Active Translations List", EditorStyles.miniBoldLabel);

            var database = LocalizationSystem.GetAllTranslations();
            var keysCopy = new List<string>(database.Keys);

            foreach (var key in keysCopy)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(key, GUILayout.Width(150));
                string value = database[key];
                string updatedValue = EditorGUILayout.TextField(value);
                if (updatedValue != value)
                {
                    LocalizationSystem.SetTranslation(key, updatedValue);
                }
                EditorGUILayout.EndHorizontal();
            }
        }
    }
}
