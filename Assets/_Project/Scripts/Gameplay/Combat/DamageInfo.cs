using UnityEngine;

namespace UnityEcosystem.Gameplay.Combat
{
    /// <summary>
    /// Struct containing complete information about a damage event.
    /// Passed to damageable targets.
    /// </summary>
    public struct DamageInfo
    {
        public float Amount;
        public GameObject Source;
        public DamageType Type;
        public bool IsCritical;
        public Vector3 HitPoint;
        public Vector3 HitDirection;

        public DamageInfo(float amount, GameObject source, DamageType type = DamageType.Physical, bool isCritical = false, Vector3 hitPoint = default, Vector3 hitDirection = default)
        {
            Amount = amount;
            Source = source;
            Type = type;
            IsCritical = isCritical;
            HitPoint = hitPoint;
            HitDirection = hitDirection;
        }
    }
}
