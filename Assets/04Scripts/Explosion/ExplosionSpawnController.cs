using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionSpawnController : MonoBehaviour
{
    [SerializeField] private GameObject _explosionPrefab;

    //public void Initialize(GameObject explosionPrefab)
    //{
    //    _explosionPrefab = explosionPrefab;
    //}

    public void ExecuteExplosion()
    {
        GameObject explosion = Instantiate(_explosionPrefab);
        explosion.transform.position = this.transform.position + new Vector3(0, 0.5f, 0);
    }
}
