using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEcosystem.Gameplay.Stats;

namespace UnityEcosystem.Gameplay.Inventory
{
    public enum EquipmentSlot
    {
        Weapon,
        Offhand,
        Head,
        Chest,
        Legs,
        Feet,
        Ring,
        Necklace
    }

    [Serializable]
    public struct EquipmentModifier
    {
        public string StatName; // e.g., MaxHealth, Damage, Speed
        public float Value;
        public StatModType Type;
    }

    /// <summary>
    /// Derived ScriptableObject for equipable gear (weapons, armor).
    /// Holds modifiers applied to the character stats.
    /// </summary>
    [CreateAssetMenu(fileName = "NewEquipment", menuName = "Ecosystem/Inventory/Equipment")]
    public class EquipmentItem : InventoryItem
    {
        public EquipmentSlot Slot;
        public List<EquipmentModifier> Modifiers = new();
    }

    /// <summary>
    /// Component managing equipped gear and dynamically applying stat modifiers.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class Equipment : MonoBehaviour
    {
        private readonly Dictionary<EquipmentSlot, EquipmentItem> _equippedItems = new();
        private Health _healthComponent;

        public event Action<EquipmentSlot, EquipmentItem> OnItemEquipped;
        public event Action<EquipmentSlot, EquipmentItem> OnItemUnequipped;

        private void Awake()
        {
            _healthComponent = GetComponent<Health>();
        }

        public EquipmentItem GetEquippedItem(EquipmentSlot slot)
        {
            _equippedItems.TryGetValue(slot, out var item);
            return item;
        }

        /// <summary>
        /// Equips gear into a slot, automatically returning previous items.
        /// </summary>
        public EquipmentItem Equip(EquipmentItem item)
        {
            if (item == null) return null;

            EquipmentSlot slot = item.Slot;
            EquipmentItem previousItem = Unequip(slot);

            _equippedItems[slot] = item;
            ApplyModifiers(item);

            OnItemEquipped?.Invoke(slot, item);
            return previousItem;
        }

        /// <summary>
        /// Unequips gear from a slot.
        /// </summary>
        public EquipmentItem Unequip(EquipmentSlot slot)
        {
            if (_equippedItems.TryGetValue(slot, out var item))
            {
                RemoveModifiers(item);
                _equippedItems.Remove(slot);

                OnItemUnequipped?.Invoke(slot, item);
                return item;
            }
            return null;
        }

        private void ApplyModifiers(EquipmentItem item)
        {
            if (item == null) return;

            foreach (var mod in item.Modifiers)
            {
                StatModifier statMod = new(mod.Value, mod.Type, item);
                if (mod.StatName == "MaxHealth" && _healthComponent.MaxHealth != null)
                {
                    _healthComponent.MaxHealth.AddModifier(statMod);
                }
                else if (mod.StatName == "MaxMana" && _healthComponent.MaxMana != null)
                {
                    _healthComponent.MaxMana.AddModifier(statMod);
                }
                else if (mod.StatName == "MaxStamina" && _healthComponent.MaxStamina != null)
                {
                    _healthComponent.MaxStamina.AddModifier(statMod);
                }
            }
        }

        private void RemoveModifiers(EquipmentItem item)
        {
            if (item == null) return;

            if (_healthComponent.MaxHealth != null) _healthComponent.MaxHealth.RemoveAllModifiersFromSource(item);
            if (_healthComponent.MaxMana != null) _healthComponent.MaxMana.RemoveAllModifiersFromSource(item);
            if (_healthComponent.MaxStamina != null) _healthComponent.MaxStamina.RemoveAllModifiersFromSource(item);
        }
    }
}
