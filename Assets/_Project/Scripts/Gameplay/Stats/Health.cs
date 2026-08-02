using System;
using UnityEngine;
using UnityEcosystem.Core.Events;

namespace UnityEcosystem.Gameplay.Stats
{
    public struct HealthChangedEvent : IEvent
    {
        public float CurrentHealth;
        public float MaxHealth;
        public GameObject Target;

        public HealthChangedEvent(float currentHealth, float maxHealth, GameObject target)
        {
            CurrentHealth = currentHealth;
            MaxHealth = maxHealth;
            Target = target;
        }
    }

    public struct DeadEvent : IEvent
    {
        public GameObject DeadObject;
        public DeadEvent(GameObject deadObject)
        {
            DeadObject = deadObject;
        }
    }

    /// <summary>
    /// Core health, shields, mana, and stamina tracker for characters and destructibles.
    /// Publishes health changed events to the Event Bus.
    /// </summary>
    public class Health : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private float baseMaxHealth = 100f;
        [SerializeField] private float baseMaxMana = 50f;
        [SerializeField] private float baseMaxStamina = 100f;

        public Stat MaxHealth { get; private set; }
        public Stat MaxMana { get; private set; }
        public Stat MaxStamina { get; private set; }

        public float CurrentHealth { get; private set; }
        public float CurrentMana { get; private set; }
        public float CurrentStamina { get; private set; }
        public float CurrentShield { get; private set; }

        public bool IsDead => CurrentHealth <= 0f;

        protected virtual void Awake()
        {
            MaxHealth = new Stat(baseMaxHealth);
            MaxMana = new Stat(baseMaxMana);
            MaxStamina = new Stat(baseMaxStamina);

            CurrentHealth = MaxHealth.Value;
            CurrentMana = MaxMana.Value;
            CurrentStamina = MaxStamina.Value;
        }

        /// <summary>
        /// Take damage, applying shield mitigation first.
        /// </summary>
        public virtual void TakeDamage(float amount)
        {
            if (IsDead) return;

            if (CurrentShield > 0f)
            {
                if (amount <= CurrentShield)
                {
                    CurrentShield -= amount;
                    amount = 0;
                }
                else
                {
                    amount -= CurrentShield;
                    CurrentShield = 0;
                }
            }

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            EventBus.Publish(new HealthChangedEvent(CurrentHealth, MaxHealth.Value, gameObject));

            if (CurrentHealth <= 0f)
            {
                Die();
            }
        }

        /// <summary>
        /// Heal health points up to MaxHealth limit.
        /// </summary>
        public virtual void Heal(float amount)
        {
            if (IsDead) return;

            CurrentHealth = Mathf.Min(MaxHealth.Value, CurrentHealth + amount);
            EventBus.Publish(new HealthChangedEvent(CurrentHealth, MaxHealth.Value, gameObject));
        }

        public virtual void AddShield(float amount)
        {
            if (IsDead) return;
            CurrentShield += amount;
            EventBus.Publish(new HealthChangedEvent(CurrentHealth, MaxHealth.Value, gameObject));
        }

        public virtual void ConsumeMana(float amount)
        {
            CurrentMana = Mathf.Max(0f, CurrentMana - amount);
        }

        public virtual void RestoreMana(float amount)
        {
            CurrentMana = Mathf.Min(MaxMana.Value, CurrentMana + amount);
        }

        public virtual void ConsumeStamina(float amount)
        {
            CurrentStamina = Mathf.Max(0f, CurrentStamina - amount);
        }

        public virtual void RestoreStamina(float amount)
        {
            CurrentStamina = Mathf.Min(MaxStamina.Value, CurrentStamina + amount);
        }

        protected virtual void Die()
        {
            EventBus.Publish(new DeadEvent(gameObject));
            Debug.Log($"[Health] {gameObject.name} has died.");
        }
    }
}
