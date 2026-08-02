using System;

namespace UnityEcosystem.Core.DI
{
    /// <summary>
    /// Mark fields, properties, or methods to be injected by the Service Locator.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, Inherited = true)]
    public sealed class InjectAttribute : Attribute
    {
        public InjectAttribute() { }
    }
}
