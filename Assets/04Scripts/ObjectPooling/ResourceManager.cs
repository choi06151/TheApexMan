using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceManager
{
    private Dictionary<Type, Dictionary<string, UnityEngine.Object>> _resourceCache
        = new Dictionary<Type, Dictionary<string, UnityEngine.Object>>();

    public T LoadResource<T>(string path) where T : UnityEngine.Object
    {
        if (!_resourceCache.TryGetValue(typeof(T), out var cache))
        {
            cache = new Dictionary<string, UnityEngine.Object>();
            _resourceCache[typeof(T)] = cache;
        }

        if (cache.TryGetValue(path, out var cached))
            return cached as T;

        T resource = Resources.Load<T>(path);
        if (resource == null)
        {
            Debug.LogWarning($"[ResourceManager] {path} 리소스를 찾을 수 없습니다.");
        }
        else
        {
            cache[path] = resource;
        }
        return resource;
    }

    public void UnloadResource<T>(string path) where T : UnityEngine.Object
    {
        if (_resourceCache.TryGetValue(typeof(T), out var cache))
        {
            if (cache.TryGetValue(path, out var res))
            {
                Resources.UnloadAsset(res);
                cache.Remove(path);
            }
            else
            {
                Debug.LogWarning($"[ResourceManager] {path} 리소스는 아직 로드되지 않았습니다.");
            }
        }
    }

    public void UnloadAllResources<T>() where T : UnityEngine.Object
    {
        if (_resourceCache.TryGetValue(typeof(T), out var cache))
        {
            foreach (var res in cache.Values)
                Resources.UnloadAsset(res);
            cache.Clear();
        }
    }
}