using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Meta.XR.MRUtilityKit;
using UnityEngine;
using UnityEngine.AI;

public class FindWallAndBroker : MonoBehaviour
{
    [Header("벽에 붙일 프리팹")] 
    public GameObject spawnObject;
    
    [Header("벽이 터지기 직전 이펙트")] 
    public GameObject beforeExplosionEffect;
    
    [Header("벽이 터질때 이펙트")] 
    public GameObject explosionEffect;
    
    [Header("표면으로부터의 오프셋")] 
    public float offsetFromWall = 0;

    public AudioClip destroysfx;
    public AudioClip hoverSpawnSfx;
    public AudioClip platformSpawnSfx;
    
    [SerializeField] 
    private List<GameObject> _platforms;
    [SerializeField] 
    private List<GameObject> _hovers;
    [SerializeField] private List<Transform> _breakWallPoints;
    [SerializeField] private List<Transform> _spawnPoints;
    [SerializeField] private List<GameObject> _spawnedObjects;
    public static FindWallAndBroker Instance { get; private set; }

    
    public EnemySpawner enemySpawner; 
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
     
    }

    public void BreakWall()
    {
        if (MRUK.Instance)
        {
            MRUK.Instance.RegisterSceneLoadedCallback(SpawnOnWall);
                      

        }
    }

    private void SpawnOnWall()
    {
        var room = MRUK.Instance.GetCurrentRoom();
        if (room == null)
        {
            Debug.LogWarning("현재 방 정보를 찾을 수 없습니다.");
            return;
        }

        int spawned = 0;

        for (int i = 0; i < 1000 && spawned < 1; i++)
        {
            if (room.GenerateRandomPositionOnSurface(
                    MRUK.SurfaceType.VERTICAL,
                    0f,
                    new LabelFilter(MRUKAnchor.SceneLabels.WALL_FACE),
                    out var pos,
                    out var normal))
            {
                Vector3 finalPos = pos + normal * offsetFromWall;
                finalPos.y = -0.2f;
                Quaternion rot = Quaternion.LookRotation(-normal);

                // 👇 코루틴으로 벽 폭발 시퀀스 실행
                StartCoroutine(HandleWallBreak(finalPos, rot));
                WarningMaker.Instance.NotifyWarning(gameObject);
                spawned++;
            }
        }
    }

    private IEnumerator HandleWallBreak(Vector3 position, Quaternion rotation)
    {
        // 1. beforeExplosionEffect 생성
        GameObject before = Instantiate(beforeExplosionEffect, position, rotation, transform);
        SoundManager.Instance.PlaySound(destroysfx);
        // 2. 1초 대기
        yield return new WaitForSeconds(1f);

        // 3. before 이펙트 제거
        if (before != null)
        {
            Destroy(before);
        }

        // 4. explosionEffect 생성
        if (explosionEffect != null)
        {
            GameObject exEffect = Instantiate(explosionEffect, position, rotation, transform);
            Destroy(exEffect, 2);
        }

        // 5. spawnObject 생성
        if (spawnObject != null)
        {
            GameObject spawned = Instantiate(spawnObject, position, rotation, transform);
            Transform spawnPoint = spawned.transform;
            _breakWallPoints.Add(spawnPoint); //부서진 벽이 누적됌
        }

      
    }

    public void MovePlatformTowardsCircle(List<int> spawnInts)
{
    
    Vector3 playerPos = Camera.main.transform.position;
    float radius = 10f;

    int randomIndex = Random.Range(0, _breakWallPoints.Count);
    Vector3 breakWallPos = _breakWallPoints[randomIndex].position;

    Vector3 flatBreakWallPos = new Vector3(breakWallPos.x, playerPos.y, breakWallPos.z);
    Vector3 dir = (flatBreakWallPos - playerPos).normalized;
    Vector3 targetPos = playerPos + dir * radius;
    targetPos.y = -0.98f;

    int platformIdx = Random.Range(0, _platforms.Count);
    GameObject platform = _platforms[platformIdx];

    _spawnedObjects.Clear();

    foreach (var spawnType in spawnInts)
    {
        enemySpawner.SpawnEnemy(spawnType);
    }

    if (spawnInts.Count == 1)//보스 소환이라면
    {
        _spawnedObjects[0].AddComponent<BossIndicator>();
    }
    SoundManager.Instance.PlaySound(platformSpawnSfx); // 플랫폼 소환 소리 
    if (platform != null)
    {
        Vector3 originalPos = platform.transform.position;

        Vector3 startPos = targetPos;
        float offset = Random.Range(4f, 6f);
        startPos.y += (Random.value < 0.5f ? -offset : offset);
        startPos.z = targetPos.z;

        platform.transform.position = startPos;

        Sequence seq = DOTween.Sequence();

        foreach (var enemy in _spawnedObjects)
        {
            if (enemy == null) continue;

            // AI 및 충돌 비활성화
            var agent = enemy.GetComponent<NavMeshAgent>();
            if (agent != null) agent.enabled = false;

            var rb = enemy.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            var col = enemy.GetComponent<Collider>();
            if (col != null) col.enabled = false;

            enemy.transform.SetParent(platform.transform);
            enemy.transform.localPosition = Vector3.zero;

         
        }
        WarningMaker.Instance.NotifyWarning(platform);
        seq.AppendInterval(0.5f);
        seq.Append(platform.transform.DOMove(targetPos, 2f).SetEase(Ease.OutCubic));
        seq.Join(platform.transform.DOLookAt(playerPos, 2f, AxisConstraint.Y).SetEase(Ease.OutCubic));

        // ✅ 도착 후 적 내리기 + NavMeshAgent 활성화
        seq.AppendCallback(() =>
        {
            foreach (var enemy in _spawnedObjects)
            {
                if (enemy == null) continue;

                enemy.transform.SetParent(null);
                Vector3 lookTarget = new Vector3(playerPos.x, enemy.transform.position.y, playerPos.z);
                enemy.transform.LookAt(lookTarget);
                // NavMeshAgent 위치 보정 + 활성화
                var agent = enemy.GetComponent<NavMeshAgent>();
                if (agent != null)
                {
                    if (NavMesh.SamplePosition(enemy.transform.position, out var hit, 1.0f, NavMesh.AllAreas))
                    {
                        agent.Warp(hit.position);
                        agent.enabled = true;
                    }
                    else
                    {
                        Debug.LogWarning("⚠️ NavMesh 위가 아님: " + enemy.name);
                    }
                }

                // 충돌 복구
                var rb = enemy.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = false;

                var col = enemy.GetComponent<Collider>();
                if (col != null) col.enabled = true;
            }
        });

        seq.AppendInterval(3.5f);
        seq.Append(platform.transform.DOMove(originalPos, 2f).SetEase(Ease.InCubic));
    }
}



   public void MoveHoverTowardsCircle(int spawnType)
{
    Vector3 playerPos = Camera.main.transform.position;
    float radius = 10f;

    int randomIndex = Random.Range(0, _breakWallPoints.Count);
    Vector3 breakWallPos = _breakWallPoints[randomIndex].position;

    Vector3 flatBreakWallPos = new Vector3(breakWallPos.x, playerPos.y, breakWallPos.z);
    Vector3 dir = (flatBreakWallPos - playerPos).normalized;
    Vector3 targetPos = playerPos + dir * radius;
    targetPos.y = -0.98f;

    int hoverIndex = Random.Range(0, _hovers.Count);
    GameObject hover = _hovers[hoverIndex];

    _spawnedObjects.Clear();

    enemySpawner.SpawnEnemy(spawnType); // 적 1명 스폰됨

    if (hover != null)
    {
        Vector3 originalPos = hover.transform.position;

        Vector3 startPos = targetPos;
        float offset = Random.Range(4f, 6f);
        startPos.y += (Random.value < 0.5f ? -offset : offset);
        startPos.z = targetPos.z;

        // Hover 시작 위치로 이동
        hover.transform.position = startPos;
        SoundManager.Instance.PlaySound(hoverSpawnSfx); // 호버 소환 소리 
        Sequence seq = DOTween.Sequence();

        // 적을 hover에 부착 (이동 전)
        foreach (var enemy in _spawnedObjects)
        {
            if (enemy == null) continue;

            // AI, 물리 충돌 비활성화
            NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
            if (agent != null) agent.enabled = false;

            Rigidbody rb = enemy.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            Collider col = enemy.GetComponent<Collider>();
            if (col != null) col.enabled = false;

            enemy.transform.SetParent(hover.transform);
            enemy.transform.localPosition = Vector3.zero;

            
        }
        WarningMaker.Instance.NotifyWarning(hover);
        // 잠깐 대기 후 이동 시작
        seq.AppendInterval(0.5f);

        // Hover 이동
        seq.Append(hover.transform.DOMove(targetPos, 2f).SetEase(Ease.OutCubic));
        seq.Join(hover.transform.DOLookAt(playerPos, 2f, AxisConstraint.Y).SetEase(Ease.OutCubic));

        // 도착 후 적 분리 및 NavMeshAgent 재활성화
        seq.AppendCallback(() =>
        {
            foreach (var enemy in _spawnedObjects)
            {
                if (enemy == null) continue;

                enemy.transform.SetParent(null);
                Vector3 lookTarget = new Vector3(playerPos.x, enemy.transform.position.y, playerPos.z);
                enemy.transform.LookAt(lookTarget);
                // 위치 보정 및 NavMeshAgent 활성화
                NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
                if (agent != null)
                {
                    if (UnityEngine.AI.NavMesh.SamplePosition(enemy.transform.position, out var hit, 1f, UnityEngine.AI.NavMesh.AllAreas))
                    {
                        agent.Warp(hit.position);
                        agent.enabled = true;
                    }
                    else
                    {
                        Debug.LogWarning("⚠️ NavMesh 위에 없음: " + enemy.name);
                    }
                }

                // 물리 다시 켜기
                Rigidbody rb = enemy.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = false;

                Collider col = enemy.GetComponent<Collider>();
                if (col != null) col.enabled = true;
            }
        });

        // 도착 후 대기
        seq.AppendInterval(3.5f);

        // Hover 복귀
        seq.Append(hover.transform.DOMove(originalPos, 2f).SetEase(Ease.InCubic));
    }
}




    public void GetSpawnedGameObject(GameObject spawnedObject)
    {
        _spawnedObjects.Add(spawnedObject);
    }

}
