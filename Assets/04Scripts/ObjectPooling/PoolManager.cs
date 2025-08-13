using System.Collections.Generic;
using UnityEngine;

public class PoolManager : Singleton<PoolManager>
{
    private ResourceManager _resourceManager;
    private const string PREFAB_PATH_FORMAT = "Prefabs/{0}";
    private readonly Dictionary<string, Pool> _poolMap = new Dictionary<string, Pool>();

    public void Initialize(ResourceManager resourceManager = null)
    {
        _resourceManager = resourceManager ?? _resourceManager ?? new ResourceManager();
    }

    // ========= 정적 멤버 =========
    public Pool CreatePool(string prefabName, int size = 1)
    {
        GameObject prefab = _resourceManager.LoadResource<GameObject>(string.Format(PREFAB_PATH_FORMAT, prefabName));
        if (prefab == null)
        {
            Debug.LogError($"[PoolManager] Prefabs/{prefabName} 프리팹을 찾을 수 없습니다.");
            return null;
        }
        return CreatePool(prefabName, prefab, size);
    }

    Pool CreatePool(string prefabName, GameObject prefab, int size = 1)
    {
        if (!_poolMap.TryGetValue(prefabName, out var pool))
        {
            Transform parent = new GameObject($"@Pool_{prefabName}").transform;
            Object.DontDestroyOnLoad(parent);
            pool = new Pool(prefab, parent, Mathf.Max(0, size));
            _poolMap[prefabName] = pool;
        }
        return pool;
    }

    public GameObject GetFromPool(string prefabName)
    {
        if (!_poolMap.TryGetValue(prefabName, out var pool))
            pool = CreatePool(prefabName);

        if (pool == null) return null;
        return pool.Pop();
    }

    public void ReturnToPool(GameObject go)
    {
        if (go == null) return;
        var poolable = go.GetComponent<Poolable>();
        if (poolable == null)
        {
            Debug.LogWarning($"[PoolManager] Poolable이 없는 오브젝트는 풀에 반납할 수 없습니다: {go.name}");
            return;
        }
        poolable.ReturnToPool();
    }

    public void ClearPool(string prefabName)
    {
        if (_poolMap.TryGetValue(prefabName, out var pool))
            pool.ClearInactive();
    }

    public void ClearAll()
    {
        foreach (var kv in _poolMap)
            kv.Value.ClearInactive();
    }

    // ========= Static 멤버 =========
    public static Pool CreatePoolStatic(string prefabName, int size = 1, int maxSize = 0, bool autoExpand = true)
        => Instance.CreatePool(prefabName, size); 

    public static GameObject GetFromPoolStatic(string prefabName, Vector3 position = default, Quaternion rotation = default)
    {
        var go = Instance.GetFromPool(prefabName);
        if (go != null)
        {
            if (position != default || rotation != default)
                go.transform.SetPositionAndRotation(position, rotation);
        }
        return go;
    }

    public static void ReturnToPoolStatic(GameObject obj)
        => Instance.ReturnToPool(obj);
}