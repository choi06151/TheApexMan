using System.Collections;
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
    public float offsetFromWall = 0.01f;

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
                finalPos.y = 0.2f;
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

        // 2. 2초 대기
        yield return new WaitForSeconds(1f);

        // 3. before 이펙트 제거
        if (before != null)
        {
            Destroy(before);
        }

        // 4. explosionEffect 생성
        if (explosionEffect != null)
        {
            GameObject exEffect=Instantiate(explosionEffect, position, rotation, transform);
            Destroy(exEffect,2);
        }

        // 5. spawnObject 생성
        if (spawnObject != null)
        {
            GameObject spawned = Instantiate(spawnObject, position, rotation, transform);
            Transform spawnPoint = spawned.transform;
            GameManager.instance.breakWallPoint.Add(spawnPoint);
        }
    }
}
