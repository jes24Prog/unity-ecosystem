using UnityEngine;

namespace UnityEcosystem.Core.DI
{
    /// <summary>
    /// Base class for scene dependency bootstrapping.
    /// Derived scripts should register services inside InstallBindings().
    /// </summary>
    public abstract class MonoInstaller : MonoBehaviour
    {
        [Tooltip("If true, binds services to the Global locator, otherwise only local (if hierarchy locators are implemented).")]
        [SerializeField] protected bool isGlobal = true;

        protected virtual void Awake()
        {
            InstallBindings();
        }

        /// <summary>
        /// Perform binding registrations to the ServiceLocator here.
        /// </summary>
        protected abstract void InstallBindings();
        
        /// <summary>
        /// Binds a service instance to the correct ServiceLocator instance.
        /// </summary>
        protected void Bind<T>(T instance) where T : class
        {
            if (isGlobal)
            {
                ServiceLocator.Global.Register<T>(instance);
            }
            else
            {
                // In a multi-context system, you would register to a local context locator.
                // For simplicity and AAA standard, we default to the Global locator.
                ServiceLocator.Global.Register<T>(instance);
            }
        }
    }
}
