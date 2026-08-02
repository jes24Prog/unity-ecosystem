using UnityEngine;

namespace UnityEcosystem.Gameplay.Inventory
{
    public enum ItemType
    {
        Consumable,
        Weapon,
        Armor,
        Quest,
        Resource,
        Misc
    }

    /// <summary>
    /// ScriptableObject base representing a game item.
    /// </summary>
    [CreateAssetMenu(fileName = "NewItem", menuName = "Ecosystem/Inventory/Item")]
    public class InventoryItem : ScriptableObject
    {
        public string ItemId;
        public string DisplayName;
        [TextArea(3, 5)] public string Description;
        public Sprite Icon;
        public ItemType Type;
        public int MaxStackSize = 99;
        public float Weight = 0.1f;
        public bool IsStackable => MaxStackSize > 1;
    }
}
