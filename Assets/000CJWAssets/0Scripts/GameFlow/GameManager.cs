using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using ThreadPriority = System.Threading.ThreadPriority;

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

    public enum GameDifficulty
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
    [Header("SFXForOnes")] 
    public AudioClip armoryWeaponDisappearSfx;
    public AudioClip armoryWeaponSetSfx;
    public AudioClip throwStartSfx; //표창 던지기 시작소리 
    public AudioClip throwHitSfx; //표창 피격소리 
    public AudioClip knifeSlashSfx; //칼 피격소리 
    public AudioClip paringSuccessSfx;
    [Header("SFX")]
    public AudioClip pauseSfx;
    public AudioClip pauseCancelSfx;
    public AudioClip stageClearSfx;
    public AudioClip bossRoundBackGroundSfx;
    public AudioClip inGameBackGroundSfx;
    public AudioClip tutorialBackGroundSfx;
    public AudioClip armoryBackGroundSfx;
    public AudioClip robbyBackGroundSfx;
    public AudioClip vrRoomBackGroundSfx;
    public AudioClip GameOverSfx;
    public AudioClip ChipCreateSfx;
        
    [Header("GameEnd UISettings")]
    [SerializeField]
    private List<GameObject> endObjects = new List<GameObject>(); // 0 - 성공 1 -실패 
    [SerializeField] 
    private List<TextMeshProUGUI> difficultyText = new List<TextMeshProUGUI>();
    [SerializeField] 
    private List<TextMeshProUGUI> attackedDamageText = new List<TextMeshProUGUI>();
    [SerializeField]
    private List<TextMeshProUGUI> playTimeText = new List<TextMeshProUGUI>();
    [SerializeField]
    private List<TextMeshProUGUI> ConnectEndText = new List<TextMeshProUGUI>();
    
    [Header("Player UISettings")]
    public TextMeshProUGUI percentText;
    public GameObject percentBar;
    public GameObject hpUI;
    public Image enemyHpBar;
    public GameObject enemyHpBarObject;
    public GameObject pauseUiObject;
    public RuntimeAnimatorController  reverseController;
    public RuntimeAnimatorController  boxController;
    public RewardUI rewardUI;
    [Header("Stage Settings")]
    public List<StageInfo> stages = new List<StageInfo>();
    private GameDifficulty _currentDifficulty;
    public int currentStage = 1;
    private int maxStage => stages?.Count ?? 0;
    

    [Header("Tutorial")]
    public bool isParingSuccess=false;
    public bool isTraitUiQuestOn=false;
    public bool isTraitUiOn=false;
    
    private float stageTimer = 0f;
    private bool _isPaused = false;
    public bool isPaused => _isPaused;
    private bool bossDefeated = false;
    private bool _isFirstConneted;
    private List<SceneMeshCutterApplier.SceneCubeReplica>destroyedCubes = new List<SceneMeshCutterApplier.SceneCubeReplica>(); 
    public PlayerData currentplayerData;
    public ChipCreator chipCreator;
    
    private bool _isDataSelected = false;
    private float _dataPlaytime = 0;
    private float _previousDataPlaytime = 0;
    private bool _isFirstDataSelected = false;
    public bool isFirstDataSelected => _isFirstDataSelected;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        PoolManager.Instance.Initialize();
        
        
        PoolManager.Instance.CreatePool("Throw1", size: 1);
        PoolManager.Instance.CreatePool("Short1", size: 1);
        PoolManager.Instance.CreatePool("Short2", size: 1);
        PoolManager.Instance.CreatePool("Short3", size: 1);
        PoolManager.Instance.CreatePool("Long1", size: 1);
        PoolManager.Instance.CreatePool("Long2", size: 1);
        PoolManager.Instance.CreatePool("Long3", size: 1);
        PoolManager.Instance.CreatePool("Long4", size: 1);
        PoolManager.Instance.CreatePool("CircleParing", size: 1);
        PoolManager.Instance.CreatePool("BulletParing", size: 1);
        PoolManager.Instance.CreatePool("Paring", size: 1);
        PoolManager.Instance.CreatePool("SlashVFX", size: 0);
        PoolManager.Instance.CreatePool("ThrowHitVFX", size: 0);
        PoolManager.Instance.CreatePool("ThrowVFX", size: 0);
        PoolManager.Instance.CreatePool("ParingSuccessVFX", size: 1);
        PoolManager.Instance.CreatePool("BulletParingSuccessVFX", size: 0);
    }

    private void Update()
    {
        if(_isDataSelected)
            _dataPlaytime+=Time.deltaTime;
    }

    private void Start()
    {
       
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
        HandStatusDetectScript.instance.SwitchIsMakeAble(false);// 플레이어 무기 생성 불가능 
        SoundManager.Instance.PlayBackGroundSound(vrRoomBackGroundSfx);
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
        SoundManager.Instance.PlayBackGroundSound(armoryBackGroundSfx);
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

        if (stage.enemySpawnType ==EnemySpawnType.RandomWave)  //라운드에 따라 소리내기
        {
            SoundManager.Instance.PlayBackGroundSound(inGameBackGroundSfx);
        }
        else if(stage.enemySpawnType == EnemySpawnType.BossOnly)
        {
            SoundManager.Instance.PlayBackGroundSound(bossRoundBackGroundSfx);
        }
        
        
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
                if (_isFirstDataSelected)
                {
                  
                    
                }
                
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
                if(_isFirstDataSelected)
                    DialogueText.Instance.ShowDialogue(65);
                
                break;
            }
            case 5:
            {
                if(_isFirstDataSelected)
                    DialogueText.Instance.ShowDialogue(70);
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
       
        enemyHpBarObject.SetActive(false);
        bossDefeated = true;
        
    }

    private IEnumerator RandomWaveRoutine(StageInfo stage)
    {
        while (CurrentState == GameState.Playing)
        {
            if (stage.enemyIdx.Count > 0)//&& stage.enemyPrefabs.Count > 0
            {
                //int random = Random.Range(0, 2); //몇명 소환할지 결정 
                int random = 0;
                if (random == 0)//한명소환 or 여러명 소환 
                {
                    int randomIndex = Random.Range(0, stage.enemyIdx.Count); //몇개의 리스트 후보가 있는지 
                    int randomValue = stage.enemyIdx[randomIndex]; //소환가능 한 적들중랜덤한 적 소환
                    Debug.Log(randomValue+"소환된 적 idx");
                    if (randomValue == 2 )//비행형 적이라면
                    {
                        FindWallAndBroker.Instance.enemySpawner. SpawnAirEnemy(true);
                        Debug.Log("자폭형 적 소환");
                    }
                    else if ( randomValue == 3)
                    {
                        FindWallAndBroker.Instance.enemySpawner. SpawnAirEnemy(false);
                    }
                    else
                    {
                        FindWallAndBroker.Instance.MoveHoverTowardsCircle(randomValue);
                    }
                    
                   
                }
                else
                {
                    int randomCount = Random.Range(2, 3); // 몇명을 소환할지 ,2명으로 고정시킨상태

                    List<int> selectedValues = new List<int>();
                    for (int i = 0; i < randomCount; i++)
                    {
                        int randIdx = Random.Range(0, stage.enemyIdx.Count); //리스트에 가능한 애들중하나고르기
                        
                        if (stage.enemyIdx[randIdx]==2)
                        {
                            FindWallAndBroker.Instance.enemySpawner. SpawnAirEnemy(true);
                        }
                        else if(stage.enemyIdx[randIdx]==3)
                        {
                            FindWallAndBroker.Instance.enemySpawner. SpawnAirEnemy(false);
                        }
                        else
                        {
                            selectedValues.Add(stage.enemyIdx[randIdx]);
                        }
                        
                    }

                    if (selectedValues.Count == 1)//지상형적이 한개라면  안되니까 한개추가
                    {
                        selectedValues.Add(selectedValues[0]);
                        FindWallAndBroker.Instance.MovePlatformTowardsCircle(selectedValues);
                    }
                    else if (selectedValues.Count == 0) //전부다 공중형적
                    {
                        
                    }
                    else // 이미 잘 채워졌다면 그대로 소환 
                    {
                        FindWallAndBroker.Instance.MovePlatformTowardsCircle(selectedValues);
                    }
                    
                  
                }
                
                
                
                
            }

            yield return new WaitForSeconds(stage.spawnInterval);
        }
    }

    private void SpawnBoss(StageInfo stage)
    {
        enemyHpBarObject.SetActive(true);
        percentText.text = "남은 체력";
        percentText.GetComponent<UITextMeshTypeWriter>().startText();
        percentBar.SetActive(false);
       
        
        if (stage.enemyIdx.Count > 0)//&& stage.enemyPrefabs.Count > 0
        {
           
            
            
            
            List<int> selectedValues = new List<int>();
            selectedValues.Add(stage.enemyIdx[0]);
            FindWallAndBroker.Instance.MovePlatformTowardsCircle(selectedValues);
        }
    }

    private void EndStage()
    {
        SoundManager.Instance.PlaySound(stageClearSfx); // 스테이지 클리어
        percentBar.SetActive(false);
        percentText.text = "특성칩을 선택하세요";
        
        percentText.GetComponent<UITextMeshTypeWriter>().startText();
        OnBarrier();
        
        //각 스테이지가 끝날대마다 저장 
       
        currentplayerData.UpdateClearedStage(_currentDifficulty,currentStage); //현재까지 클리어한 데이터 저장 
        DataRecordMiddle();
        
        if (currentStage < maxStage)
        {
            SetState(GameState.ChoosingTraits);
        }
        else
        {
            SetState(GameState.GameEnded);
        }
    }

    private void GetStageEndReward() //종료 라운드에 따른 아이템 획득 
    {
        List<WeaponData> getWeapons = new List<WeaponData>();
            
        
        if (currentStage >= 5) // 무기 획득 
        {
            switch (_currentDifficulty)
            {
                case GameDifficulty.Easy:
                    
                    break;
                case GameDifficulty.Normal:
                    if (!currentplayerData.CheckIsCollected("short2"))
                    {
                        getWeapons.Add(ArmoryScript.instance.GetWeaponDatainDB("Short2"));
                        //rewardUI.ShowReward(ArmoryScript.instance.GetWeaponDatainDB("Short2"));
                        currentplayerData.GetNewWeapon("Short2");
                        
                    }break;
                case GameDifficulty.Hard:
                    if (!currentplayerData.CheckIsCollected("short3"))
                    {
                        getWeapons.Add(ArmoryScript.instance.GetWeaponDatainDB("Short3"));
                        //rewardUI.ShowReward(ArmoryScript.instance.GetWeaponDatainDB("Short3"));
                        currentplayerData.GetNewWeapon("Short3");
                    }
                    break;
            }
        }
        
        if (currentStage >= 7)
        {
            switch (_currentDifficulty)
            {
                case GameDifficulty.Easy:
                    if (!currentplayerData.CheckIsCollected("Long2"))
                    {
                        getWeapons.Add(ArmoryScript.instance.GetWeaponDatainDB("Long2"));
                        //rewardUI.ShowReward(ArmoryScript.instance.GetWeaponDatainDB("Long2"));
                        currentplayerData.GetNewWeapon("Long2");
                    }

                    break;
                case GameDifficulty.Normal:
                    if (!currentplayerData.CheckIsCollected("Long3"))
                    {
                        getWeapons.Add(ArmoryScript.instance.GetWeaponDatainDB("Long3"));
                        //rewardUI.ShowReward(ArmoryScript.instance.GetWeaponDatainDB("Long3"));
                        currentplayerData.GetNewWeapon("Long3");
                    }

                    break;
                case GameDifficulty.Hard:
                    if (!currentplayerData.CheckIsCollected("Long4"))
                    {
                        getWeapons.Add(ArmoryScript.instance.GetWeaponDatainDB("Long4"));
                        //rewardUI.ShowReward(ArmoryScript.instance.GetWeaponDatainDB("Long4"));
                        currentplayerData.GetNewWeapon("Long4");
                    }

                    break;
            }
        }
        
        rewardUI.ShowRewards(getWeapons);
        
        
        currentplayerData.UpdateClearedStage(_currentDifficulty,currentStage-1);
        DataUseEnd();
    }
    private void HandleChoosingTraits()
    {
        SoundManager.Instance.PlayBackGroundSound(ChipCreateSfx);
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
        
        SetEndUI(true);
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

    public void EnemySettingByDifficulty(GameDifficulty difficulty)
    {
        _currentDifficulty=difficulty;
        FindWallAndBroker.Instance.enemySpawner.SetDfficulty(_currentDifficulty);
    }

    public void SetEndUI(bool isSuccess)
    {
        Instantiate(AssistAIController.Instance.gameEndClearer);//적들 다 클리어 
        SoundManager.Instance.PlaySound(GameOverSfx);        
        
        
        GetStageEndReward();
        
        
        
        
        if (isSuccess)//성공이라면
        {
            Transform cam = Camera.main.transform;
            Transform obj = endObjects[0].transform;


            obj.position = cam.position + cam.forward * 3f;

            obj.LookAt(cam);
            
            endObjects[0].SetActive(true);
            string difficult="";
            switch (_currentDifficulty)
            {
                case GameDifficulty.Easy:
                    difficult = "쉬움";
                    break;
                case GameDifficulty.Normal:
                    difficult = "보통";
                    break;
                case GameDifficulty.Hard:
                    difficult = "어려움";
                    break;
            }
            difficultyText[0].text = "난이도:"+difficult;
            
            attackedDamageText[0].text ="입힌 피해량:"+PlayerStatus.instance.damageController.GetAttackedDamage().ToString();
            
            playTimeText[0].text = "플레이 시간:"+currentplayerData.GetAllPlayTime();
        }
        else
        {
            Transform cam = Camera.main.transform;
            Transform obj = endObjects[0].transform;


            obj.position = cam.position + cam.forward * 3f;

            obj.LookAt(cam);
            
            endObjects[1].SetActive(true);
            string difficult="";
            switch (_currentDifficulty)
            {
                case GameDifficulty.Easy:
                    difficult = "쉬움";
                    break;
                case GameDifficulty.Normal:
                    difficult = "보통";
                    break;
                case GameDifficulty.Hard:
                    difficult = "어려움";
                    break;
            }
            difficultyText[1].text = "난이도:"+difficult;
            
            attackedDamageText[1].text ="입힌 피해량:"+PlayerStatus.instance.damageController.GetAttackedDamage().ToString();
            
            playTimeText[1].text = "플레이 시간:"+currentplayerData.GetAllPlayTime();
        }

        DataUseEnd();
        ReStartCountdown();
    }
   

    private void ReStartCountdown()
    {
        int time = 30;

        DOTween.To(() => time, x => {
                time = x;
                ConnectEndText[0].text = "접속 종료 : " + time;
                ConnectEndText[1].text = "접속 종료 : " + time;
            }, 0, 10f)
            .SetEase(Ease.Linear)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                ConnectEndText[0].text = "접속 종료 : 0";
                ConnectEndText[1].text = "접속 종료 : 0";
                // 여기에 종료 처리 로직 넣어도 됨
                
                Scene currentScene = SceneManager.GetActiveScene();
                SceneManager.LoadScene(currentScene.name);
            });
    }

    public void SetPause(bool isPause)
    {
        
        _isPaused=isPause;
        Animator animator=pauseUiObject.GetComponent<Animator>();
        animator.speed = 3f;
        
        
        
        if (_isPaused) // 정지라면
        {
            
            // 플레이어 카메라 기준 전방 배치
            Transform cam = Camera.main.transform;
            pauseUiObject.transform.position = cam.position + cam.forward*0.4f; // 2미터 앞
          


            Quaternion baseRotation = Quaternion.LookRotation(pauseUiObject.transform.position - cam.position);
            Vector3 euler = baseRotation.eulerAngles;
           

            pauseUiObject.transform.rotation = Quaternion.Euler(euler);

            
            animator.runtimeAnimatorController = boxController;
            animator.Play("BOXAnimation");
            SoundManager.Instance.PlaySound(pauseSfx);//일시 정지 소리 
            
            pauseUiObject.SetActive(true);
            
            DOVirtual.DelayedCall(1f, () =>
            {
                pauseUiObject.transform.localScale=Vector3.one;
                Time.timeScale = 0f;
                
            }).SetUpdate(true); 
            
        }
        else // 재게 라면 
        {
            Time.timeScale = 1f;
            
            animator.runtimeAnimatorController = reverseController;
            animator.Play("BOXAnimation");
            SoundManager.Instance.PlaySound(pauseCancelSfx);//일시 정지 해제  소리 
            
            DOVirtual.DelayedCall(1f, () =>
            {
                
                pauseUiObject.SetActive(false);
                
            }).SetUpdate(true); 
            
            
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerFinger")&&!isPaused&&CurrentState==GameState.Playing)
        {
            SetPause(true);
        }
    }

    public void SetCurrentPlayData(PlayerData targetData) //현재 플레이할때 사용될 데이터
    {
        _isDataSelected = true;
        
        currentplayerData = targetData;
        if (currentplayerData.allPlayTime == 0)//최초 데이터 접속임
        {
            _isFirstDataSelected = true;
            currentplayerData.GetNewWeapon("Short1");
            currentplayerData.GetNewWeapon("Long1");
            currentplayerData.GetNewWeapon("ThrowObject1");
            
        }
        
        
        ArmoryScript.instance.ArmoryUpdateAsSave(currentplayerData);
    }

    public void DataUseEnd()
    {
        _isDataSelected = false;
        if (_previousDataPlaytime != 0)//이미 기록 된 적이 있다면 
        {
            currentplayerData.allPlayTime +=_dataPlaytime-_previousDataPlaytime; // 차이값만 더함
        }
        else // 새로 기록이라면 
        {
            currentplayerData.allPlayTime +=_dataPlaytime;
            _previousDataPlaytime = _dataPlaytime;
        }
        
        SaveManager.Instance.SavePlayerData(currentplayerData);
    }

    public void DataRecordMiddle()
    {
        

        if (_previousDataPlaytime != 0)//이미 기록 된 적이 있다면 
        {
            currentplayerData.allPlayTime +=_dataPlaytime-_previousDataPlaytime; // 차이값만 더함
        }
        else // 새로 기록이라면 
        {
            currentplayerData.allPlayTime +=_dataPlaytime;
            _previousDataPlaytime = _dataPlaytime;
        }
        
        SaveManager.Instance.SavePlayerData(currentplayerData);
    }

    public void GetFirstItemReward()
    {
        //처음 시도하는 전투네 내가 기본 무기를 줄게  
        List<WeaponData> getLists = new List<WeaponData>();
        getLists.Add(ArmoryScript.instance.GetWeaponDatainDB("Short1"));
        getLists.Add(ArmoryScript.instance.GetWeaponDatainDB("Long1"));
        getLists.Add(ArmoryScript.instance.GetWeaponDatainDB("ThrowObject1"));
        rewardUI.ShowRewards(getLists);
        
        
        
    }
    
    
    
}
