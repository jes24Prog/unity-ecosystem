using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEcosystem.Core.Save;

namespace UnityEcosystem.Gameplay.Inventory
{
    [Serializable]
    public class InventorySlot
    {
        public InventoryItem Item;
        public int Count;

        public InventorySlot(InventoryItem item, int count)
        {
            Item = item;
            Count = count;
        }
    }

    [Serializable]
    public class InventorySaveData
    {
        public List<string> ItemIds = new();
        public List<int> ItemCounts = new();
    }

    /// <summary>
    /// Component managing player or container items, slots, adding/removing logic.
    /// Integrates with the Core Save System.
    /// </summary>
    public class Inventory : MonoBehaviour, ISaveable
    {
        [Header("Settings")]
        [SerializeField] private int maxSlots = 24;
        [SerializeField] private float maxWeight = 100f;
        [SerializeField] private string saveKey = "PlayerInventory";

        [Header("Starting Items")]
        [SerializeField] private List<InventorySlot> startingItems = new();

        public List<InventorySlot> Slots { get; private set; } = new();
        public int MaxSlots => maxSlots;
        public float MaxWeight => maxWeight;
        public string SaveKey => saveKey;

        public event Action OnInventoryChanged;

        private void Awake()
        {
            InitializeInventory();
        }

        private void InitializeInventory()
        {
            Slots.Clear();
            foreach (var slot in startingItems)
            {
                if (slot.Item != null)
                {
                    AddItem(slot.Item, slot.Count);
                }
            }
        }

        /// <summary>
        /// Try to add an item to the inventory.
        /// </summary>
        public bool AddItem(InventoryItem item, int count)
        {
            if (item == null || count <= 0) return false;

            // Calculate current total weight
            float currentWeight = GetTotalWeight();
            if (currentWeight + (item.Weight * count) > maxWeight)
            {
                Debug.LogWarning("[Inventory] Cannot add item. Max weight limit exceeded.");
                return false;
            }

            // Check if item is stackable and exists in slots
            if (item.IsStackable)
            {
                foreach (var slot in Slots)
                {
                    if (slot.Item.ItemId == item.ItemId && slot.Count < slot.Item.MaxStackSize)
                    {
                        int amountToAdd = Mathf.Min(count, slot.Item.MaxStackSize - slot.Count);
                        slot.Count += amountToAdd;
                        count -= amountToAdd;

                        if (count <= 0)
                        {
                            OnInventoryChanged?.Invoke();
                            return true;
                        }
                    }
                }
            }

            // Add remaining items to new slots if space permits
            while (count > 0 && Slots.Count < maxSlots)
            {
                int stackCount = Mathf.Min(count, item.MaxStackSize);
                Slots.Add(new InventorySlot(item, stackCount));
                count -= stackCount;
            }

            OnInventoryChanged?.Invoke();
            return count <= 0;
        }

        /// <summary>
        /// Try to remove an item from the inventory.
        /// </summary>
        public bool RemoveItem(InventoryItem item, int count)
        {
            if (item == null || count <= 0) return false;

            // Check if we have enough items
            int totalCount = GetItemCount(item);
            if (totalCount < count) return false;

            for (int i = Slots.Count - 1; i >= 0; i--)
            {
                if (Slots[i].Item.ItemId == item.ItemId)
                {
                    if (Slots[i].Count > count)
                    {
                        Slots[i].Count -= count;
                        count = 0;
                    }
                    else
                    {
                        count -= Slots[i].Count;
                        Slots.RemoveAt(i);
                    }

                    if (count <= 0) break;
                }
            }

            OnInventoryChanged?.Invoke();
            return true;
        }

        public int GetItemCount(InventoryItem item)
        {
            int count = 0;
            foreach (var slot in Slots)
            {
                if (slot.Item != null && slot.Item.ItemId == item.ItemId)
                {
                    count += slot.Count;
                }
            }
            return count;
        }

        public float GetTotalWeight()
        {
            float total = 0f;
            foreach (var slot in Slots)
            {
                if (slot.Item != null)
                {
                    total += slot.Item.Weight * slot.Count;
                }
            }
            return total;
        }

        #region ISaveable Implementation

        public void PopulateSaveData(SaveDataContainer container)
        {
            InventorySaveData data = new();
            foreach (var slot in Slots)
            {
                if (slot.Item != null)
                {
                    data.ItemIds.Add(slot.Item.ItemId);
                    data.ItemCounts.Add(slot.Count);
                }
            }
            container.SetData(SaveKey, data);
        }

        public void LoadFromSaveData(SaveDataContainer container)
        {
            InventorySaveData data = container.GetData<InventorySaveData>(SaveKey);
            if (data == null) return;

            Slots.Clear();
            for (int i = 0; i < data.ItemIds.Count; i++)
            {
                string itemId = data.ItemIds[i];
                int count = data.ItemCounts[i];

                // Load resource from Resources folder (in production, use Addressables or reference manager)
                InventoryItem item = Resources.Load<InventoryItem>($"Items/{itemId}");
                if (item != null)
                {
                    Slots.Add(new InventorySlot(item, count));
                }
                else
                {
                    Debug.LogWarning($"[Inventory] Failed to load item resource with ID: {itemId}");
                }
            }

            OnInventoryChanged?.Invoke();
        }

        #endregion
    }
}
