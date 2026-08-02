using UnityEditor;
using UnityEngine;
using UnityEcosystem.Gameplay.Stats;
using UnityEcosystem.Gameplay.Inventory;

namespace UnityEcosystem.Editor
{
    /// <summary>
    /// Custom editor window acting as a developer cheat console at runtime.
    /// </summary>
    public class CheatConsoleWindow : EditorWindow
    {
        private float _healthAmount = 50f;
        private int _goldAmount = 100;
        private InventoryItem _itemToGive;

        [MenuItem("Ecosystem/Tools/Cheat Console")]
        public static void ShowWindow()
        {
            GetWindow<CheatConsoleWindow>("Cheat Console");
        }

        private void OnGUI()
        {
            GUILayout.Label("Runtime Cheat Console", EditorStyles.boldLabel);

            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("Cheat Console can only be used during Play Mode.", MessageType.Info);
                return;
            }

            // Health Cheat
            EditorGUILayout.Space();
            GUILayout.Label("Player Health Controls", EditorStyles.miniBoldLabel);
            _healthAmount = EditorGUILayout.FloatField("Heal Amount", _healthAmount);
            if (GUILayout.Button("Heal Active Player"))
            {
                var health = FindFirstObjectByType<Health>();
                if (health != null)
                {
                    health.Heal(_healthAmount);
                    Debug.Log($"[CheatConsole] Healed player for {_healthAmount}.");
                }
                else
                {
                    Debug.LogWarning("[CheatConsole] Player Health component not found in active scene.");
                }
            }

            // Inventory Cheat
            EditorGUILayout.Space();
            GUILayout.Label("Player Inventory Controls", EditorStyles.miniBoldLabel);
            _itemToGive = (InventoryItem)EditorGUILayout.ObjectField("Item", _itemToGive, typeof(InventoryItem), false);
            _goldAmount = EditorGUILayout.IntField("Count / Gold", _goldAmount);

            if (GUILayout.Button("Give Item"))
            {
                if (_itemToGive == null)
                {
                    Debug.LogWarning("[CheatConsole] Please select an item asset first.");
                    return;
                }

                var inv = FindFirstObjectByType<Inventory>();
                if (inv != null)
                {
                    inv.AddItem(_itemToGive, _goldAmount);
                    Debug.Log($"[CheatConsole] Gave player {_goldAmount}x {_itemToGive.DisplayName}.");
                }
                else
                {
                    Debug.LogWarning("[CheatConsole] Player Inventory component not found in active scene.");
                }
            }
        }
    }
}
