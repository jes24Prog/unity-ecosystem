using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEcosystem.Core.Attributes;

namespace UnityEcosystem.Editor
{
    [CustomEditor(typeof(MonoBehaviour), true)]
    [CanEditMultipleObjects]
    public class ButtonEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            // Draw default fields
            DrawDefaultInspector();

            // Find methods with ButtonAttribute
            var targetType = target.GetType();
            var methods = targetType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            foreach (var method in methods)
            {
                var buttonAttr = method.GetCustomAttribute<ButtonAttribute>();
                if (buttonAttr != null)
                {
                    string label = string.IsNullOrEmpty(buttonAttr.ButtonText) ? method.Name : buttonAttr.ButtonText;
                    if (GUILayout.Button(label))
                    {
                        method.Invoke(target, null);
                    }
                }
            }
        }
    }
}
