using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace UnityEcosystem.Core.DI
{
    /// <summary>
    /// A lightweight, high-performance Service Locator for Dependency Injection.
    /// Handles registration and automatic injection of dependencies.
    /// </summary>
    public class ServiceLocator
    {
        private static ServiceLocator _global;
        public static ServiceLocator Global => _global ??= new ServiceLocator();

        private readonly Dictionary<Type, object> _services = new();
        private readonly Dictionary<Type, List<MemberInfo>> _injectableMemberCache = new();

        public static void ResetGlobal()
        {
            _global = null;
        }

        /// <summary>
        /// Register a service instance.
        /// </summary>
        public void Register<T>(T service) where T : class
        {
            Type type = typeof(T);
            if (_services.ContainsKey(type))
            {
                Debug.LogWarning($"[ServiceLocator] Service of type {type.Name} is already registered. Overwriting.");
            }
            _services[type] = service;
        }

        /// <summary>
        /// Unregister a service.
        /// </summary>
        public void Unregister<T>() where T : class
        {
            Type type = typeof(T);
            if (_services.ContainsKey(type))
            {
                _services.Remove(type);
            }
        }

        /// <summary>
        /// Resolve a service instance. Throws exception if not registered.
        /// </summary>
        public T Resolve<T>() where T : class
        {
            Type type = typeof(T);
            if (_services.TryGetValue(type, out var service))
            {
                return (T)service;
            }
            throw new InvalidOperationException($"[ServiceLocator] Service of type {type.Name} is not registered.");
        }

        /// <summary>
        /// Try to resolve a service. Returns false if not found.
        /// </summary>
        public bool TryResolve<T>(out T service) where T : class
        {
            Type type = typeof(T);
            if (_services.TryGetValue(type, out var s))
            {
                service = (T)s;
                return true;
            }
            service = null;
            return false;
        }

        /// <summary>
        /// Inject dependencies into any object (usually MonoBehaviour fields/properties/methods marked with [Inject]).
        /// </summary>
        public void Inject(object target)
        {
            if (target == null) return;

            Type type = target.GetType();
            
            // Get cached injectable members or populate cache
            if (!_injectableMemberCache.TryGetValue(type, out var members))
            {
                members = FindInjectableMembers(type);
                _injectableMemberCache[type] = members;
            }

            foreach (var member in members)
            {
                if (member is FieldInfo field)
                {
                    Type fieldType = field.FieldType;
                    if (_services.TryGetValue(fieldType, out var dependency))
                    {
                        field.SetValue(target, dependency);
                    }
                    else
                    {
                        Debug.LogError($"[ServiceLocator] Failed to inject {fieldType.Name} into {type.Name}.{field.Name}. Service not registered.");
                    }
                }
                else if (member is PropertyInfo property)
                {
                    Type propType = property.PropertyType;
                    if (_services.TryGetValue(propType, out var dependency))
                    {
                        property.SetValue(target, dependency);
                    }
                    else
                    {
                        Debug.LogError($"[ServiceLocator] Failed to inject {propType.Name} into {type.Name}.{property.Name}. Service not registered.");
                    }
                }
                else if (member is MethodInfo method)
                {
                    var parameters = method.GetParameters();
                    var args = new object[parameters.Length];
                    bool success = true;

                    for (int i = 0; i < parameters.Length; i++)
                    {
                        Type paramType = parameters[i].ParameterType;
                        if (_services.TryGetValue(paramType, out var dependency))
                        {
                            args[i] = dependency;
                        }
                        else
                        {
                            Debug.LogError($"[ServiceLocator] Failed to inject method parameter of type {paramType.Name} in {type.Name}.{method.Name}.");
                            success = false;
                            break;
                        }
                    }

                    if (success)
                    {
                        method.Invoke(target, args);
                    }
                }
            }
        }

        private List<MemberInfo> FindInjectableMembers(Type type)
        {
            var list = new List<MemberInfo>();

            // Find fields
            var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (var field in fields)
            {
                if (field.IsDefined(typeof(InjectAttribute), true))
                {
                    list.Add(field);
                }
            }

            // Find properties
            var properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (var property in properties)
            {
                if (property.IsDefined(typeof(InjectAttribute), true) && property.CanWrite)
                {
                    list.Add(property);
                }
            }

            // Find methods
            var methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (var method in methods)
            {
                if (method.IsDefined(typeof(InjectAttribute), true))
                {
                    list.Add(method);
                }
            }

            return list;
        }
    }
}
