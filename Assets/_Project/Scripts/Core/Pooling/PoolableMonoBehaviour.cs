using UnityEngine;

namespace UnityEcosystem.Core.Pooling
{
    /// <summary>
    /// Base class for MonoBehaviours that want to be pooled.
    /// Provides spawn and despawn lifecycle hooks.
    /// </summary>
    public abstract class PoolableMonoBehaviour : MonoBehaviour
    {
        public bool IsActiveInPool { get; private set; }

        /// <summary>
        /// Called when the object is retrieved from the pool.
        /// </summary>
        public virtual void OnSpawn()
        {
            IsActiveInPool = true;
            gameObject.SetActive(true);
        }

        /// <summary>
        /// Called when the object is returned to the pool.
        /// </summary>
        public virtual void OnDespawn()
        {
            IsActiveInPool = false;
            gameObject.SetActive(false);
        }
    }
}
