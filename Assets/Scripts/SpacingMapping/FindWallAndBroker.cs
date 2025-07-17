using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Meta.XR.MRUtilityKit;
using UnityEngine;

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


    private int _spawnCount=0;
    
    [SerializeField] private List<GameObject> _platforms;
    public static FindWallAndBroker Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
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
            GameManager.instance.breakWallPoint.Add(spawnPoint);
        }

        // ⭐ 6. _platforms를 원 위로 이동
        MovePlatformsTowardsCircle(position);
    }

    private void MovePlatformsTowardsCircle(Vector3 breakWallPos)
    {
        Vector3 playerPos = Camera.main.transform.position;
        float radius = 10f;

        Vector3 flatBreakWallPos = new Vector3(breakWallPos.x, playerPos.y, breakWallPos.z);
        Vector3 dir = (flatBreakWallPos - playerPos).normalized;
        Vector3 targetPos = playerPos + dir * radius;
        targetPos.y = -0.5f;

        GameObject platform = _platforms[_spawnCount];
        _spawnCount++;
        if (platform != null)
        {
            Vector3 startPos = targetPos;
            float offset = Random.Range(4f, 6f);
            startPos.y += (Random.value < 0.5f ? -offset : offset);
            startPos.z = targetPos.z;

            platform.transform.position = startPos;

            Rigidbody rb = platform.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.DOMove(targetPos, 2f)
                    .SetEase(Ease.OutCubic);

            }
            else
            {
                platform.transform.DOMove(targetPos, 2f)
                    .SetEase(Ease.OutCubic);

            }

            // ⭐ 추가: 자연스럽게 회전해서 플레이어 바라보게
            platform.transform.DOLookAt(playerPos, 2f, AxisConstraint.Y)
                .SetEase(Ease.OutCubic);
        }
    }





}
