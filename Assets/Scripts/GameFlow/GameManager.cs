using System.Collections;
using System.Collections.Generic;
using System.Threading;
using DG.Tweening;
using TMPro;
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
        public float timeLimit = 90f;
        public float spawnInterval = 5f;
        public List <int> enemyIdx;
    }

    public static GameManager instance { get; private set; }

    public GameState CurrentState { get; private set; }
    
    [Header("Player UISettings")]
    public TextMeshProUGUI percentText;
    public GameObject percentBar;
    public GameObject hpUI;
    [Header("Stage Settings")]
    public List<StageInfo> stages = new List<StageInfo>();
    public int currentStage = 1;
    public int maxStage = 8;

    [Header("Spawn Settings")]
     
 
        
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
        HandStatusDetectScript.instance.SwitchIsMakeAble(true);
        //SetState(GameState.WaitingToStart);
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
        WatchController.Instance.SetCanOnHandStatusAll(false);
        HandStatusDetectScript.instance.SwitchIsMakeAble(true);// 플레이어 무기 생성 불가능 
        if (_isFirstConneted)
        {
            
        }
        else
        {
            _isFirstConneted = true;
            DialogueText.Instance.ShowDialogue(0);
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
        
        percentText.text = currentStage+"라운드";
        percentText.GetComponent<UITextMeshTypeWriter>().startText();
        
        percentBar.SetActive(true);
        hpUI.SetActive(true);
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
        DOVirtual.DelayedCall(4f, () =>
        {
            // 적 스폰 방식 처리
            if (stage.enemySpawnType == EnemySpawnType.RandomWave)
                StartCoroutine(RandomWaveRoutine(stage));
            else if (stage.enemySpawnType == EnemySpawnType.BossOnly)
                SpawnBoss(stage);

            // 종료 조건 처리
            if (stage.stageType == StageType.Timed)
                StartCoroutine(TimedStageRoutine(stage.timeLimit));
            else if (stage.stageType == StageType.Boss)
                StartCoroutine(BossStageRoutine());
        });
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
                FindWallAndBroker.Instance.BreakWall();
                FindWallAndBroker.Instance.BreakWall();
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
            if (stage.enemyIdx.Count > 0)//&& stage.enemyPrefabs.Count > 0
            {
                int random = Random.Range(0, 2);

                if (random == 0)//한명소환 or 여러명 소환 
                {
                    int randomIndex = Random.Range(0, stage.enemyIdx.Count);
                    int randomValue = stage.enemyIdx[randomIndex]; //소환가능 한 적들중랜덤한 적 소환
                    FindWallAndBroker.Instance.MoveHoverTowardsCircle(randomValue);
                   
                }
                else
                {
                    int randomCount = Random.Range(2, 4); // 2 또는 3개

                    List<int> selectedValues = new List<int>();
                    for (int i = 0; i < randomCount; i++)
                    {
                        int randIdx = Random.Range(0, stage.enemyIdx.Count);
                        selectedValues.Add(stage.enemyIdx[randIdx]);
                    }
                    FindWallAndBroker.Instance.MovePlatformTowardsCircle(selectedValues);
                  
                }
                
                
                
                
            }

            yield return new WaitForSeconds(stage.spawnInterval);
        }
    }

    private void SpawnBoss(StageInfo stage)
    {
        if (stage.enemyIdx.Count > 0)//&& stage.enemyPrefabs.Count > 0
        {
            int randomIndex = Random.Range(0, stage.enemyIdx.Count);
            int randomValue = stage.enemyIdx[randomIndex];
            
            List<int> selectedValues = new List<int>();
            selectedValues.Add(stage.enemyIdx[randomValue]);
            FindWallAndBroker.Instance.MovePlatformTowardsCircle(selectedValues);
        }
    }

    private void EndStage()
    {
        percentBar.SetActive(false);
        percentText.text = "특성칩을 선택하세요";
        
        percentText.GetComponent<UITextMeshTypeWriter>().startText();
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
