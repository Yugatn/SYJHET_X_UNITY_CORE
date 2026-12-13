using System.Collections.Generic;
using UnityEngine;

namespace AmbivalentSolipsism.Core.Pooling
{
    public sealed class MonoPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Stack<T> _free = new Stack<T>();

        public MonoPool(T prefab, Transform parent, int prewarm = 0)
        {
            _prefab = prefab;
            _parent = parent;
            for (int i = 0; i < prewarm; i++) Release(CreateInstance());
        }

        private T CreateInstance()
        {
            T instance = Object.Instantiate(_prefab, _parent);
            instance.gameObject.SetActive(false);
            return instance;
        }

        public T Get(Vector3 position)
        {
            T instance = _free.Count > 0 ? _free.Pop() : CreateInstance();
            instance.transform.position = position;
            instance.gameObject.SetActive(true);
            return instance;
        }

        public void Release(T instance)
        {
            if (instance == null) return;
            instance.gameObject.SetActive(false);
            _free.Push(instance);
        }

        public int FreeCount { get { return _free.Count; } }
    }
}
