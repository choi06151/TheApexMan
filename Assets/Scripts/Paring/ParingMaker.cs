using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParingMaker : MonoBehaviour
{
    public static ParingMaker instance { get; private set; }
    
    public GameObject paringPrefab;
    public GameObject bulletParingPrefab;
    [SerializeField] private GameObject circleParingPrefab;

    // Start is called before the first frame update


    private void Awake()
    {

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }


        instance = this;

    }

    public void SpawnSwordParing(float paringTime, GameObject caller, float zAngle, Vector3 addPos)
    {
        if (caller == null) return;

        Transform enemy = caller.transform;
        Vector3 localOffset = enemy.TransformDirection(addPos);
        // ✅ caller 기준 앞 방향으로 0.5m, 위로 1m, 추가 위치 보정
        Vector3 forward = enemy.forward;
        Vector3 up = enemy.up;
        float forwardDistance = 0.35f;

        Vector3 spawnPos = enemy.position + forward * forwardDistance + up * 1.0f + localOffset;

        // 🔹 plane 생성
        GameObject plane = Instantiate(paringPrefab);
        plane.transform.position = spawnPos;

        // 🔹 caller 쪽으로 고정 회전 (자기 기준 뒤쪽을 보도록)
        Quaternion lookRotation = Quaternion.LookRotation(-forward); // 칼이 적을 바라보게
        Quaternion zRoll = Quaternion.AngleAxis(zAngle, forward);
        Vector3 rot = (zRoll * lookRotation).eulerAngles;
        plane.transform.rotation = Quaternion.Euler(0f, rot.y, rot.z);

        // 🔹 실행 및 부모 설정
        plane.GetComponent<Paring>().ShrinkOverTime(paringTime, caller);
        plane.transform.SetParent(transform, worldPositionStays: true);
    }





    public void SpawnBulletParing(float paringTime, GameObject caller, Vector3 midPoint, float distance, Vector3 direction)
    {
        
        // 🔹 생성
        GameObject bullet = Instantiate(bulletParingPrefab);
        bullet.transform.position = midPoint;

        // ✅ 길이를 y축으로 설정
        bullet.transform.localScale = new Vector3(0.05f, distance, 0.05f);

        // ✅ 방향 회전 (y축을 direction으로)
        bullet.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);

        // 🔹 Shrink
        Paring paring = bullet.AddComponent<Paring>();
        paring.ShrinkOverTime(paringTime, caller);

        // 🔹 부모 설정
        bullet.transform.SetParent(transform, worldPositionStays: true);
    }

    public void SpawnCircleParing(float duration, GameObject caller, float radius, Vector3 offset)
    {
        if (caller == null || circleParingPrefab == null) return;

        Transform enemy = caller.transform;

        // ✅ caller 기준 위치 (SwordParing처럼 앞/위 + 로컬 오프셋)
        Vector3 forward = enemy.forward;
        Vector3 up = enemy.up;
        float forwardDistance = 0.35f;

        // 로컬 offset 적용
        Vector3 localOffset = enemy.TransformDirection(offset);

        Vector3 spawnPos = enemy.position 
                           + forward * forwardDistance 
                           + up * 1.0f 
                           + localOffset;

        // 🔹 circle 생성
        GameObject circle = Instantiate(circleParingPrefab, spawnPos, Quaternion.identity);

        // 🔹 caller 방향 바라보게 + X축 90도 회전
        Quaternion lookRotation = Quaternion.LookRotation(-forward);  // Sword처럼 caller 뒤쪽 바라보기
        Vector3 euler = lookRotation.eulerAngles;
        euler.x = 90f; // 원판이 수평으로 보이게
        circle.transform.rotation = Quaternion.Euler(euler);

        // 🔹 ShrinkOverTime 호출
        Paring p = circle.GetComponent<Paring>();
        if (p != null)
            p.ShrinkOverTime(duration, caller);

        circle.transform.SetParent(transform, worldPositionStays: true);
    }

}