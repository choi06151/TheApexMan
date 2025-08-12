using System;
using System.Collections.Generic;
using UnityEngine;

public class Pool
{
    private readonly Stack<GameObject> _stackPool;
    private readonly HashSet<int> _memberIds;
    private GameObject _prefab;
    private Transform _parent;

    public Pool(GameObject prefab, Transform parent, int initialSize)
    {
        _prefab = prefab ?? throw new ArgumentNullException(nameof(prefab));
        _parent = parent;
        _stackPool = new Stack<GameObject>(Mathf.Max(1, initialSize));
        _memberIds = new HashSet<int>();

        for (int i = 0; i < initialSize; i++)
            CreatePoolObj();
    }

    void CreatePoolObj()
    {
        GameObject obj = UnityEngine.Object.Instantiate(_prefab, _parent);
        int id = obj.GetInstanceID();
        if (!_memberIds.Add(id))
            Debug.LogWarning($"[Pool] InstanceID 중복 감지: {obj.name}");

        obj.SetActive(false);
        obj.GetOrAddComponent<Poolable>().SetPool(this);
        _stackPool.Push(obj);
    }

    public GameObject Pop()
    {
        GameObject obj;
        if (_stackPool.Count > 0)
        {
            obj = _stackPool.Pop();
        }
        else
        {
            obj = UnityEngine.Object.Instantiate(_prefab, _parent);
            int id = obj.GetInstanceID();
            if (!_memberIds.Add(id))
                Debug.LogWarning($"[Pool] InstanceID 중복 감지: {obj.name}");

            obj.SetActive(false);
            obj.GetOrAddComponent<Poolable>().SetPool(this);
            _stackPool.Push(obj);
        }

        obj.SetActive(true);
        return obj;
    }

    public void Push(GameObject obj)
    {
        if (obj == null) return;
        int id = obj.GetInstanceID();

        if (!_memberIds.Contains(id))
        {
            Debug.LogWarning($"[Pool] 이 풀의 멤버가 아닌 오브젝트를 반납하려 했습니다: {obj.name}");
            return;
        }

        obj.transform.SetParent(_parent, false);
        obj.SetActive(false);
        _stackPool.Push(obj);
    }

    public void ClearInactive()
    {
        while (_stackPool.Count > 0)
        {
            var go = _stackPool.Pop();
            if (go != null)
            {
                _memberIds.Remove(go.GetInstanceID());
                UnityEngine.Object.Destroy(go);
            }
        }
    }
}