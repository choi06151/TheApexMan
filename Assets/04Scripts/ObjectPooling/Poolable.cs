using UnityEngine;

public class Poolable : MonoBehaviour
{
    private Pool _pool;
    private bool _inPool = true;

    public void SetPool(Pool pool)
    {
        _pool = pool;
        _inPool = true;
    }

    private void OnEnable() => _inPool = false; 

    public void ReturnToPool()
    {
        if (_pool == null) { Debug.LogWarning($"[Poolable] 풀 연결이 없습니다: {name}"); return; }
        if (_inPool) return; 
        _inPool = true;
        _pool.Push(gameObject);
    }
}