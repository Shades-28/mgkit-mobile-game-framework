using System.Collections.Generic;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Generic Component pool. Built around the typical mobile-game pattern: a prefab, a container Transform, and a free-list. Get returns an active instance, Return SetActive(false)s and re-stacks. Initial size pre-warms allocations so the first burst of spawns doesn't hitch.</summary>
    public class ObjectPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Stack<T> _free = new Stack<T>();

        public int CountAll { get; private set; }
        public int CountFree => _free.Count;
        public int CountActive => CountAll - CountFree;

        public ObjectPool(T prefab, Transform parent = null, int prewarm = 0)
        {
            _prefab = prefab;
            _parent = parent;
            for (int i = 0; i < prewarm; i++)
            {
                var inst = Object.Instantiate(_prefab, _parent);
                inst.gameObject.SetActive(false);
                _free.Push(inst);
                CountAll++;
            }
        }

        public T Get()
        {
            T inst;
            if (_free.Count > 0)
            {
                inst = _free.Pop();
            }
            else
            {
                inst = Object.Instantiate(_prefab, _parent);
                CountAll++;
            }
            inst.gameObject.SetActive(true);
            return inst;
        }

        public void Return(T inst)
        {
            if (inst == null) return;
            inst.gameObject.SetActive(false);
            if (_parent != null && inst.transform.parent != _parent)
                inst.transform.SetParent(_parent, false);
            _free.Push(inst);
        }

        public void Clear(bool destroyInstances = true)
        {
            if (destroyInstances)
            {
                while (_free.Count > 0)
                {
                    var inst = _free.Pop();
                    if (inst != null) Object.Destroy(inst.gameObject);
                }
            }
            else _free.Clear();
            CountAll = 0;
        }
    }
}
