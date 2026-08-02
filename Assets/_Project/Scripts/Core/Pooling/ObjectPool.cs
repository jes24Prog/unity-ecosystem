using System.Collections.Generic;
using UnityEngine;

namespace UnityEcosystem.Core.Pooling
{
    /// <summary>
    /// A performance-optimized Object Pool manager for Unity prefabs.
    /// Reduces GC allocation by recycling active game objects.
    /// </summary>
    public class ObjectPool<T> where T : PoolableMonoBehaviour
    {
        private readonly T _prefab;
        private readonly Queue<T> _poolQueue = new();
        private readonly Transform _parentTransform;
        private readonly List<T> _activeObjects = new();

        public IReadOnlyList<T> ActiveObjects => _activeObjects;

        public ObjectPool(T prefab, int initialSize, Transform parent = null)
        {
            _prefab = prefab;
            _parentTransform = parent;

            Prewarm(initialSize);
        }

        private void Prewarm(int size)
        {
            for (int i = 0; i < size; i++)
            {
                T obj = CreateNewInstance();
                obj.gameObject.SetActive(false);
                _poolQueue.Enqueue(obj);
            }
        }

        private T CreateNewInstance()
        {
            T obj = Object.Instantiate(_prefab, _parentTransform);
            return obj;
        }

        /// <summary>
        /// Spawn an object from the pool.
        /// </summary>
        public T Spawn(Vector3 position, Quaternion rotation)
        {
            T obj;
            if (_poolQueue.Count > 0)
            {
                obj = _poolQueue.Dequeue();
            }
            else
            {
                // Pool is exhausted, allocate a new one
                obj = CreateNewInstance();
            }

            obj.transform.SetPositionAndRotation(position, rotation);
            obj.OnSpawn();
            _activeObjects.Add(obj);
            return obj;
        }

        /// <summary>
        /// Despawn an object back into the pool.
        /// </summary>
        public void Despawn(T obj)
        {
            if (obj == null) return;

            if (_activeObjects.Contains(obj))
            {
                _activeObjects.Remove(obj);
                obj.OnDespawn();
                _poolQueue.Enqueue(obj);
            }
            else
            {
                // Object does not belong to this pool, destroy it
                Object.Destroy(obj.gameObject);
            }
        }

        /// <summary>
        /// Despawn all active objects managed by this pool.
        /// </summary>
        public void DespawnAll()
        {
            for (int i = _activeObjects.Count - 1; i >= 0; i--)
            {
                Despawn(_activeObjects[i]);
            }
        }

        /// <summary>
        /// Clear the pool, destroying all pooled objects.
        /// </summary>
        public void Clear()
        {
            DespawnAll();
            while (_poolQueue.Count > 0)
            {
                T obj = _poolQueue.Dequeue();
                if (obj != null)
                {
                    Object.Destroy(obj.gameObject);
                }
            }
            _activeObjects.Clear();
        }
    }
}
