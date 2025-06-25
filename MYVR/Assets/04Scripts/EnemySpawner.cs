using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _player;

    [SerializeField] private GameObject _enemy1Prefab;

    [SerializeField] private Transform[] _spawnPositions;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.P))
            SpawnEnemy1AtRandomSpawnPosition();
    }

    private void SpawnEnemy1AtRandomSpawnPosition()
    {
        int posNum = Random.Range(0, _spawnPositions.Length);

        GameObject e1Clone = Instantiate(_enemy1Prefab);
        e1Clone.transform.position = _spawnPositions[posNum].position + new Vector3(Random.Range(-2f,2f), 0, Random.Range(-2f, 2f));

        Enemy1 enemy1 = e1Clone.GetComponent<Enemy1>();
        enemy1.Initialize(_player);
    }
}
