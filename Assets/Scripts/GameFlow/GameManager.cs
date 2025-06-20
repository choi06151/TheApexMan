using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        WaitingToStart,
        GameStarting,
        Playing,
        ChoosingTraits,
        GameEnded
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
        public List<GameObject> enemyPrefabs;
        public GameObject bossPrefab;
    }

    public static GameManager instance { get; private set; }

    public GameState CurrentState { get; private set; }

    [Header("Stage Settings")]
    public List<StageInfo> stages = new List<StageInfo>();
    public int currentStage = 1;
    public int maxStage = 8;

    [Header("Spawn Settings")]
    public List<Transform> spawnPoints;         // 일반 적 스폰 위치들
    public Transform bossSpawnPoint;            // 보스 전용 위치

    private float stageTimer = 0f;
    private bool bossDefeated = false;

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
        // 플레이어 입장 대기 등
    }

    private IEnumerator HandleGameStarting()
    {
        // 시작 연출
        yield return new WaitForSeconds(3f);
        SetState(GameState.Playing);
    }

    private void HandlePlaying()
    {
        StageInfo stage = stages[currentStage - 1];
        stageTimer = 0f;
        bossDefeated = false;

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
            if (stage.enemyPrefabs.Count > 0 && spawnPoints.Count > 0)
            {
                int enemyIndex = Random.Range(0, stage.enemyPrefabs.Count);
                int spawnIndex = Random.Range(0, spawnPoints.Count);

                GameObject enemy = stage.enemyPrefabs[enemyIndex];
                Vector3 spawnPos = spawnPoints[spawnIndex].position;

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
        // 최종 게임 종료 처리
    }
}
