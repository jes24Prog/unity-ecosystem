using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEcosystem.Gameplay.Inventory;

namespace UnityEcosystem.Gameplay.Narrative
{
    public enum QuestStatus
    {
        NotStarted,
        Active,
        Completed,
        Failed
    }

    /// <summary>
    /// ScriptableObject representing a Quest definition in the ecosystem.
    /// </summary>
    [CreateAssetMenu(fileName = "NewQuest", menuName = "Ecosystem/Narrative/Quest")]
    public class Quest : ScriptableObject
    {
        [Header("Details")]
        public string QuestId;
        public string Title;
        [TextArea(3, 5)] public string Description;

        [Header("Prerequisites")]
        public List<Quest> PrerequisiteQuests = new();

        [Header("Objectives")]
        [Tooltip("Prefab references containing QuestStep scripts in sequence.")]
        public List<GameObject> StepPrefabs = new();

        [Header("Rewards")]
        public int GoldReward;
        public int ExperienceReward;
        public List<InventoryItem> ItemRewards = new();

        [HideInInspector] public QuestStatus Status = QuestStatus.NotStarted;
        [HideInInspector] public int CurrentStepIndex = 0;

        public bool CanStart(List<string> completedQuestIds)
        {
            foreach (var req in PrerequisiteQuests)
            {
                if (!completedQuestIds.Contains(req.QuestId))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
