using System.Collections.Generic;
using UnityEngine;

namespace UnityEcosystem.Gameplay.AI
{
    /// <summary>
    /// Shared key-value dictionary data registry for AI decision making (Behavior Trees, GOAP, HFSM).
    /// </summary>
    public class Blackboard
    {
        private readonly Dictionary<string, object> _data = new();

        public void Set(string key, object value)
        {
            _data[key] = value;
        }

        public T Get<T>(string key, T defaultValue = default)
        {
            if (_data.TryGetValue(key, out var val))
            {
                return (T)val;
            }
            return defaultValue;
        }

        public bool TryGet<T>(string key, out T value)
        {
            if (_data.TryGetValue(key, out var val))
            {
                value = (T)val;
                return true;
            }
            value = default;
            return false;
        }

        public bool ContainsKey(string key)
        {
            return _data.ContainsKey(key);
        }

        public bool Remove(string key)
        {
            return _data.Remove(key);
        }

        public void Clear()
        {
            _data.Clear();
        }
    }
}
