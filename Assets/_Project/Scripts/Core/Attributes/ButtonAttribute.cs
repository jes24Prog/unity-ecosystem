using System;

namespace UnityEcosystem.Core.Attributes
{
    /// <summary>
    /// Mark a method in a MonoBehaviour to draw a clickable Button in the Inspector window.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public sealed class ButtonAttribute : Attribute
    {
        public string ButtonText { get; }

        public ButtonAttribute(string buttonText = null)
        {
            ButtonText = buttonText;
        }
    }
}
