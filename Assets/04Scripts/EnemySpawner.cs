using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.AI;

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
    [SerializeField] private Transform _tutorialSpawnPositon;
    [SerializeField] private DifficultyController _difficultyController;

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

    private void SpawnEnemy1AtRandomSpawnPosition(bool isTester = true)
    {
        int posNum = Random.Range(0, 4);

        GameObject e1Clone = Instantiate(_enemy1Prefab);
        //WarningMaker.Instance.NotifyWarning(e1Clone);
        if (isTester)
        {
            e1Clone.transform.position = _spawnPositions[posNum].position;
            
            Enemy1 enemy1 = e1Clone.GetComponent<Enemy1>();
            enemy1.Initialize(_player, _difficultyController.GetEnemy1Data());
            
        }
        else
        {
            FindWallAndBroker.Instance.GetSpawnedGameObject(e1Clone);
        
            NavMeshAgent agent = e1Clone.GetComponent<NavMeshAgent>();
            agent.enabled = false;
   
            Enemy1 enemy1 = e1Clone.GetComponent<Enemy1>();
            
            DOVirtual.DelayedCall(2.5f, () =>
            {
                enemy1.Initialize(_player, _difficultyController.GetEnemy1Data()); 
            });
        }     
    }

    private void SpawnEnemy2AtRandomSpawnPosition(bool isTester = true)
    {
        int posNum = Random.Range(0, 4);

        GameObject e2Clone = Instantiate(_enemy2Prefab);
        //WarningMaker.Instance.NotifyWarning(e2Clone);

        if (isTester)
        {
            e2Clone.transform.position = _spawnPositions[posNum].position;
            
            Enemy2 enemy2 = e2Clone.GetComponent<Enemy2>();
            enemy2.Initialize(_player);
            
        }
        else
        {
            FindWallAndBroker.Instance.GetSpawnedGameObject(e2Clone);
        
            NavMeshAgent agent = e2Clone.GetComponent<NavMeshAgent>();
            agent.enabled = false;

            Enemy2 enemy2 = e2Clone.GetComponent<Enemy2>();
            
            DOVirtual.DelayedCall(2.5f, () =>
            {
                enemy2.Initialize(_player);
            });
            
           
        }
        
        
    }

    private void SpawnEnemy3AtRandomSpawnPosition(bool isTester = true)
    {
        int posNum = Random.Range(0, 4);

        GameObject e3Clone = Instantiate(_enemy3Prefab);
        //WarningMaker.Instance.NotifyWarning(e3Clone);
        if (isTester)
        {
            e3Clone.transform.position = _spawnPositions[posNum].position ;
            
            Enemy3 enemy3 = e3Clone.GetComponent<Enemy3>();
            enemy3.Initialize(_player);
        }
        else
        {
            FindWallAndBroker.Instance.GetSpawnedGameObject(e3Clone);
        
            NavMeshAgent agent = e3Clone.GetComponent<NavMeshAgent>();
            agent.enabled = false;

     
            
            Enemy3 enemy3 = e3Clone.GetComponent<Enemy3>();
            enemy3.Initialize(_player);
        }
    }

    private void SpawnEnemy4AtRandomSpawnPosition(bool isTester = true)
    {
        int posNum = Random.Range(0, 4);

        GameObject e4Clone = Instantiate(_enemy4Prefab);
        //WarningMaker.Instance.NotifyWarning(e4Clone);
        if (isTester)
        {
            e4Clone.transform.position = _spawnPositions[posNum].position ;
            
            Enemy4 enemy4 = e4Clone.GetComponent<Enemy4>();
            enemy4.Initialize(_player);
           
        }
        else
        {
            FindWallAndBroker.Instance.GetSpawnedGameObject(e4Clone);
        
            NavMeshAgent agent = e4Clone.GetComponent<NavMeshAgent>();
            agent.enabled = false;

     
            Enemy4 enemy4 = e4Clone.GetComponent<Enemy4>();
            enemy4.Initialize(_player);
        }
      

        
    }
    private void SpawnEnemy5AtRandomSpawnPosition(bool isTester = true)
    {
        int posNum = Random.Range(0, 4);

        GameObject e5Clone = Instantiate(_enemy5Prefab);
        //WarningMaker.Instance.NotifyWarning(e5Clone);
        if (isTester)
        {
            e5Clone.transform.position = _spawnPositions[posNum].position ;
            
            Enemy1 enemy5 = e5Clone.GetComponent<Enemy1>();
            enemy5.Initialize(_player, _difficultyController.GetEnemy5Data());
            
        }
        else
        {
            FindWallAndBroker.Instance.GetSpawnedGameObject(e5Clone);
        
            NavMeshAgent agent = e5Clone.GetComponent<NavMeshAgent>();
            agent.enabled = false;

     
            Enemy1 enemy5 = e5Clone.GetComponent<Enemy1>();
            
            DOVirtual.DelayedCall(2.5f, () =>
            {
                enemy5.Initialize(_player, _difficultyController.GetEnemy5Data());
            });
            
            
        }
        

        
    }
    private void SpawnEnemy6AtRandomSpawnPosition(bool isTester = true)
    {
        int posNum = Random.Range(0, 4);

        GameObject e6Clone = Instantiate(_enemy6Prefab);
        //WarningMaker.Instance.NotifyWarning(e6Clone);
        if (isTester)
        {
            e6Clone.transform.position = _spawnPositions[posNum].position ;
            
            Enemy6 enemy6 = e6Clone.GetComponent<Enemy6>();
            enemy6.Initialize(_player);
            
        }
        else
        {
            FindWallAndBroker.Instance.GetSpawnedGameObject(e6Clone);
        
            NavMeshAgent agent = e6Clone.GetComponent<NavMeshAgent>();
            agent.enabled = false;

     
            
            
            Enemy6 enemy6 = e6Clone.GetComponent<Enemy6>();
            DOVirtual.DelayedCall(2.5f, () =>
            {
                enemy6.Initialize(_player);
            });
        }

     

      
    }
    private void SpawnBoss1AtRandomSpawnPosition(bool isTester = true)
    {
        int posNum = Random.Range(0, 4);

        GameObject b1Clone = Instantiate(_boss1Prefab);
        //WarningMaker.Instance.NotifyWarning(b1Clone);
        if (isTester)
        {
            b1Clone.transform.position = _spawnPositions[posNum].position;
            
            Boss1 boss1 = b1Clone.GetComponent<Boss1>();
            boss1.Initialize(_player);
            
        }
        else
        {
            FindWallAndBroker.Instance.GetSpawnedGameObject(b1Clone);
        
            NavMeshAgent agent = b1Clone.GetComponent<NavMeshAgent>();
            agent.enabled = false;

     
            Boss1 boss1 = b1Clone.GetComponent<Boss1>();
            
            DOVirtual.DelayedCall(2.5f, () =>
            {
                boss1.Initialize(_player);
            });
            
            
        }
    }
    private void SpawnBoss2AtRandomSpawnPosition(bool isTester = true)
    {
        int posNum = Random.Range(0, 4);

        GameObject b2Clone = Instantiate(_boss2Prefab);
        //WarningMaker.Instance.NotifyWarning(b2Clone);
        if (isTester)
        {
            b2Clone.transform.position = _spawnPositions[posNum].position;
            
            Boss2 boss2 = b2Clone.GetComponent<Boss2>();
            boss2.Initialize(_player);
            
        }
        else
        {
            FindWallAndBroker.Instance.GetSpawnedGameObject(b2Clone);

            NavMeshAgent agent = b2Clone.GetComponent<NavMeshAgent>();
            agent.enabled = false;


            Boss2 boss2 = b2Clone.GetComponent<Boss2>();
           
            DOVirtual.DelayedCall(2.5f, () =>
            {
                boss2.Initialize(_player);
            });

        }
    }

    public void SpawnEnemy(int type) // CJW 제작 임시 생성
    {
        //pos를 움직일 플렛폼위에 설정
        
        switch (type)//pos에 소환 
        {
            case 0:
                SpawnEnemy1AtRandomSpawnPosition(false);
                break;
            case 1:
                SpawnEnemy2AtRandomSpawnPosition(false);
                break;
            case 2:
                SpawnEnemy3AtRandomSpawnPosition(false);
                break;
            case 3:
                SpawnEnemy4AtRandomSpawnPosition(false);
                break;
            case 4:
                SpawnEnemy5AtRandomSpawnPosition(false);
                break;
            case 5:
                SpawnEnemy6AtRandomSpawnPosition(false);
                break;
            case 6:
                SpawnBoss1AtRandomSpawnPosition(false);
                break;
            case 7:
                SpawnBoss2AtRandomSpawnPosition(false);
                break;
        }
    }

    public void SpawnAirEnemy(bool isShoter)
    {
        if (isShoter)
        {
            SpawnEnemy3AtRandomSpawnPosition();
        }
        else
        {
            SpawnEnemy4AtRandomSpawnPosition();
        }
    }

    public void SetDfficulty(GameManager.GameDifficulty difficulty)
    {
        switch (difficulty)
        {
            case GameManager.GameDifficulty.Easy:
                _difficultyController.SetDifficulty(Difficulty.Easy);
                break;
            case GameManager.GameDifficulty.Normal:
                _difficultyController.SetDifficulty(Difficulty.Medium);
                break;
            case GameManager.GameDifficulty.Hard:
                _difficultyController.SetDifficulty(Difficulty.Hard);
                break;
        }
    }

    public void SpawnTutorialEnemy()
    {
        

        GameObject e5Clone = Instantiate(_enemy5Prefab);
        WarningMaker.Instance.NotifyWarning(e5Clone);
      
            e5Clone.transform.position = _tutorialSpawnPositon.position ;
            
            Enemy1 enemy5 = e5Clone.GetComponent<Enemy1>();
            enemy5.Initialize(_player, _difficultyController.GetEnemy5Data());
    }
}
