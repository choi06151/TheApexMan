using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        WaitingToStart,
        WeaponSelect,
        GameStarting,
        Playing,
        ChoosingTraits,
        GameEnded
    }

    public enum Difficulty
    {
        Easy,
        Normal,
        Hard,
    }
    public enum TraitType
    {
        Apply,
        Core
    }
    
    public enum StageType
    {
        Timed,
        Boss
    }

    public enum EnemySpawnType
    {
        BossOnly,
        RandomWave
    }

    [System.Serializable]
    public class StageInfo
    {
        public StageType stageType;
        public EnemySpawnType enemySpawnType;
        public TraitType traitType;
        public float timeLimit = 90f;
        public float spawnInterval = 5f;
        public List<GameObject> enemyPrefabs;
        public GameObject bossPrefab;
    }

    public static GameManager instance { get; private set; }

    public GameState CurrentState { get; private set; }
    
    [Header("Stage Settings")]
    public List<StageInfo> stages = new List<StageInfo>();
    public TraitType traitType;
    public int currentStage = 1;
    public int maxStage = 8;

    [Header("Spawn Settings")]
    public List<Transform> breakWallPoint = new List<Transform>();        // 일반 적 스폰 위치들
    public Transform bossSpawnPoint;            // 보스 전용 위치

    private float stageTimer = 0f;
    private bool bossDefeated = false;
    private bool _isFirstConneted;
    private List<SceneMeshCutterApplier.SceneCubeReplica>destroyedCubes = new List<SceneMeshCutterApplier.SceneCubeReplica>(); 
    public PlayerData playerData;
    public ChipCreator chipCreator;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        playerData=GetComponent<PlayerData>();
        
        SetState(GameState.WaitingToStart);
    }

    public void SetState(GameState newState)
    {
        CurrentState = newState;

        switch (newState)
        {
            case GameState.WaitingToStart:
                HandleWaitingToStart();
                break;

            case GameState.WeaponSelect:
                HandleWeaponSelect();
                break;
            
            case GameState.GameStarting:
                StartCoroutine(HandleGameStarting());
                break;

            case GameState.Playing:
                HandlePlaying();
                break;

            case GameState.ChoosingTraits:
                HandleChoosingTraits();
                break;

            case GameState.GameEnded:
                HandleGameEnded();
                break;
        }
    }

    private void HandleWaitingToStart()
    {
        WatchController.Instance.SetCanOnHandStatusAll(true);
        HandStatusDetectScript.instance.SwitchIsMakeAble(true);// 플레이어 무기 생성 불가능 
        if (_isFirstConneted)
        {
            
        }
        else
        {
            _isFirstConneted = true;
            //DialogueText.Instance.ShowDialogue(0);
        }
       
        
        // 플레이어 입장 대기 등
    }

    private void HandleWeaponSelect()
    {
        // 플레이어 무기고에서 
        WatchController.Instance.SetCanOnHandStatusAll(false);
        HandStatusDetectScript.instance.SwitchIsMakeAble(true);// 플레이어 무기 생성가능 
        
    }

    private IEnumerator HandleGameStarting()
    {
        HandStatusDetectScript.instance.SwitchIsMakeAble(true);// 플레이어 무기 생성가능 
        WatchController.Instance.SetCanOnHandStatusAll(true);
        // 시작 연출
        OffBarrier();
        
        yield return new WaitForSeconds(3f);
        SetState(GameState.Playing);
    }

    private void HandlePlaying()
    {
        StageInfo stage = stages[currentStage - 1];
        stageTimer = 0f;
        bossDefeated = false;
        SetStageDetail();

        // 적 스폰 방식 처리
        if (stage.enemySpawnType == EnemySpawnType.RandomWave)
            StartCoroutine(RandomWaveRoutine(stage));
        else if (stage.enemySpawnType == EnemySpawnType.BossOnly)
            SpawnBoss(stage.bossPrefab);

        // 종료 조건 처리
        if (stage.stageType == StageType.Timed)
            StartCoroutine(TimedStageRoutine(stage.timeLimit));
        else if (stage.stageType == StageType.Boss)
            StartCoroutine(BossStageRoutine());
    }

    private void SetStageDetail()
    {
        switch (currentStage)
        {
            case 1:
            {
                FindWallAndBroker.Instance.BreakWall();
                break;
            }
            case 2:
            {
                break;
            }
            case 3:
            {
                FindWallAndBroker.Instance.BreakWall();
                break;
            }
            case 4:
            {
                break;
            }
            case 5:
            {
                break;
            }
            case 6:
            {
                break;
            }
            case 7:
            {
                break;
            }
            case 8:
            {
                
                break;
            }
        }
        
        
    }

    private IEnumerator TimedStageRoutine(float timeLimit)
    {
        while (stageTimer < timeLimit)
        {
            stageTimer += Time.deltaTime;
            yield return null;
        }

        EndStage(); // 시간 초과로 종료
    }

    private IEnumerator BossStageRoutine()
    {
        while (!bossDefeated)
        {
            yield return null;
        }

        EndStage(); // 보스 처치로 종료
    }

    public void OnBossDefeated()
    {
        bossDefeated = true;
    }

    private IEnumerator RandomWaveRoutine(StageInfo stage)
    {
        while (CurrentState == GameState.Playing)
        {
            if (stage.enemyPrefabs.Count > 0 && breakWallPoint.Count > 0)
            {
                int enemyIndex = Random.Range(0, stage.enemyPrefabs.Count);
                int spawnIndex = Random.Range(0, breakWallPoint.Count);

                GameObject enemy = stage.enemyPrefabs[enemyIndex];
                Vector3 spawnPos = breakWallPoint[spawnIndex].position;

                Instantiate(enemy, spawnPos, Quaternion.identity);
            }

            yield return new WaitForSeconds(stage.spawnInterval);
        }
    }

    private void SpawnBoss(GameObject bossPrefab)
    {
        if (bossPrefab != null && bossSpawnPoint != null)
        {
            Instantiate(bossPrefab, bossSpawnPoint.position, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning("보스 프리팹 또는 스폰 위치가 설정되지 않았습니다.");
        }
    }

    private void EndStage()
    {
        
        OnBarrier();
        if (currentStage < maxStage)
        {
            SetState(GameState.ChoosingTraits);
        }
        else
        {
            SetState(GameState.GameEnded);
        }
    }

    private void HandleChoosingTraits()
    {
        WatchController.Instance.SetCanOnHandStatusAll(true);
        HandStatusDetectScript.instance.SwitchIsMakeAble(false);// 플레이어 무기 
        chipCreator.Create3PiecesChip();
        // 특성 선택 UI 활성화
        // 완료 시 OnTraitsSelected() 호출
    }

    public void OnTraitsSelected()
    {
       
        currentStage++;
        SetState(GameState.GameStarting);
    }

    private void HandleGameEnded()
    {
        WatchController.Instance.SetCanOnHandStatusAll(false);
        HandStatusDetectScript.instance.SwitchIsMakeAble(false);// 플레이어 무기 
        // 최종 게임 종료 처리
    }

    public void AddNewDestroyedCube(List<SceneMeshCutterApplier.SceneCubeReplica> cubes)
    {
        destroyedCubes.AddRange(cubes);
    }
    public void OnBarrier()
    {
        // 기존 BarrierGroup 있으면 삭제
        AssistAIController.Instance.ClearRoom();
        
        GameObject existing = GameObject.Find("BarrierGroup");
        if (existing != null)
            Destroy(existing);

        // 새로 만들기
        Transform barrierGroup = new GameObject("BarrierGroup").transform;

        foreach (var cube in destroyedCubes)
        {
            if (cube.replicaObject != null)
            {
                cube.replicaObject.GetComponent<Renderer>().enabled = true;
                cube.replicaObject.transform.SetParent(barrierGroup, worldPositionStays: true);
            }
        }
    }
    public void OffBarrier()
    {
        foreach (var cube in destroyedCubes)
        {
            if (cube.replicaObject != null)
            {
                cube.replicaObject.GetComponent<Renderer>().enabled = false;
            }
        }
    }
}
