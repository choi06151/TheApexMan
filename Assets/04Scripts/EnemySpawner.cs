using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _player;

    [SerializeField] private GameObject _enemy1Prefab;
    [SerializeField] private GameObject _enemy2Prefab;
    [SerializeField] private GameObject _enemy3Prefab;
    [SerializeField] private GameObject _enemy4Prefab;
    [SerializeField] private GameObject _enemy5Prefab;
    [SerializeField] private GameObject _enemy6Prefab;
    [SerializeField] private GameObject _boss1Prefab;
    [SerializeField] private GameObject _boss2Prefab;

    [SerializeField] private Transform[] _spawnPositions;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Keypad1))
            SpawnEnemy1AtRandomSpawnPosition();
        if (Input.GetKeyDown(KeyCode.Keypad2))
            SpawnEnemy2AtRandomSpawnPosition();
        if (Input.GetKeyDown(KeyCode.Keypad3))
            SpawnEnemy3AtRandomSpawnPosition();
        if (Input.GetKeyDown(KeyCode.Keypad4))
            SpawnEnemy4AtRandomSpawnPosition();
        if (Input.GetKeyDown(KeyCode.Keypad5))
            SpawnEnemy5AtRandomSpawnPosition();
        if (Input.GetKeyDown(KeyCode.Keypad6))
            SpawnEnemy6AtRandomSpawnPosition();
        if (Input.GetKeyDown(KeyCode.Keypad7))
            SpawnBoss1AtRandomSpawnPosition();
        if (Input.GetKeyDown(KeyCode.Keypad8))
            SpawnBoss2AtRandomSpawnPosition();

    }

    private void SpawnEnemy1AtRandomSpawnPosition()
    {
        int posNum = Random.Range(0, _spawnPositions.Length);

        GameObject e1Clone = Instantiate(_enemy1Prefab);
        e1Clone.transform.position = _spawnPositions[posNum].position + new Vector3(Random.Range(-2f,2f), 0, Random.Range(-2f, 2f));

        Enemy1 enemy1 = e1Clone.GetComponent<Enemy1>();
        enemy1.Initialize(_player);
    }

    private void SpawnEnemy2AtRandomSpawnPosition()
    {
        int posNum = Random.Range(0, _spawnPositions.Length);

        GameObject e2Clone = Instantiate(_enemy2Prefab);
        e2Clone.transform.position = _spawnPositions[posNum].position + new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f));

        Enemy2 enemy2 = e2Clone.GetComponent<Enemy2>();
        enemy2.Initialize(_player);
    }

    private void SpawnEnemy3AtRandomSpawnPosition()
    {
        int posNum = Random.Range(0, _spawnPositions.Length);

        GameObject e3Clone = Instantiate(_enemy3Prefab);
        e3Clone.transform.position = _spawnPositions[posNum].position + new Vector3(Random.Range(-2f, 2f), 3, Random.Range(-2f, 2f));

        Enemy3 enemy3 = e3Clone.GetComponent<Enemy3>();
        enemy3.Initialize(_player);
    }

    private void SpawnEnemy4AtRandomSpawnPosition()
    {
        int posNum = Random.Range(0, _spawnPositions.Length);

        GameObject e4Clone = Instantiate(_enemy4Prefab);
        e4Clone.transform.position = _spawnPositions[posNum].position + new Vector3(Random.Range(-2f, 2f), 3, Random.Range(-2f, 2f));

        Enemy4 enemy4 = e4Clone.GetComponent<Enemy4>();
        enemy4.Initialize(_player);
    }
    private void SpawnEnemy5AtRandomSpawnPosition()
    {
        int posNum = Random.Range(0, _spawnPositions.Length);

        GameObject e5Clone = Instantiate(_enemy5Prefab);
        e5Clone.transform.position = _spawnPositions[posNum].position + new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f));

        Enemy1 enemy5 = e5Clone.GetComponent<Enemy1>();
        enemy5.Initialize(_player);
    }
    private void SpawnEnemy6AtRandomSpawnPosition()
    {
        int posNum = Random.Range(0, _spawnPositions.Length);

        GameObject e6Clone = Instantiate(_enemy6Prefab);
        e6Clone.transform.position = _spawnPositions[posNum].position + new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f));

        Enemy6 enemy6 = e6Clone.GetComponent<Enemy6>();
        enemy6.Initialize(_player);
    }
    private void SpawnBoss1AtRandomSpawnPosition()
    {
        int posNum = Random.Range(0, _spawnPositions.Length);

        GameObject b1Clone = Instantiate(_boss1Prefab);
        b1Clone.transform.position = _spawnPositions[posNum].position + new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f));

        Boss1 boss1 = b1Clone.GetComponent<Boss1>();
        boss1.Initialize(_player);
    }
    private void SpawnBoss2AtRandomSpawnPosition()
    {
        int posNum = Random.Range(0, _spawnPositions.Length);

        GameObject b2Clone = Instantiate(_boss2Prefab);
        b2Clone.transform.position = _spawnPositions[posNum].position + new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f));

        Boss2 boss2 = b2Clone.GetComponent<Boss2>();
        boss2.Initialize(_player);
    }

    public void SpawnEnemy(int type) // CJW 제작 임시 생성
    {
        switch (type)
        {
            case 0:
                SpawnEnemy1AtRandomSpawnPosition();
                break;
            case 1:
                SpawnEnemy2AtRandomSpawnPosition();
                break;
            case 2:
                SpawnEnemy3AtRandomSpawnPosition();
                break;
            case 3:
                SpawnEnemy4AtRandomSpawnPosition();
                break;
            case 4:
                SpawnEnemy5AtRandomSpawnPosition();
                break;
            case 5:
                SpawnEnemy6AtRandomSpawnPosition();
                break;
            case 6:
                SpawnBoss1AtRandomSpawnPosition();
                break;
            case 7:
                SpawnBoss2AtRandomSpawnPosition();
                break;
            
            
        }
    }
}
