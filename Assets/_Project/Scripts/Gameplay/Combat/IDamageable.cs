namespace UnityEcosystem.Gameplay.Combat
{
    /// <summary>
    /// Interface that must be implemented by any entity that can take damage.
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(DamageInfo damageInfo);
    }
}
