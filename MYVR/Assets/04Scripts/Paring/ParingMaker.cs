using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParingMaker : MonoBehaviour
{
    public static ParingMaker instance { get; private set; }
    
    
    public GameObject paringPrefab;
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

        DontDestroyOnLoad(gameObject);
    }

    public void SpawnSwordParing(float paringTime, GameObject caller, float zAngle, Vector3 addPos)
    {
        if (caller == null) return;

        Transform cam = Camera.main.transform;
        Transform player = this.transform;

        // ✅ caller 방향으로 0.4m 전진한 위치
        Vector3 toCallerDir = (caller.transform.position - cam.position).normalized;
        float forwardDistance = 0.7f;
        Vector3 spawnPos = cam.position + toCallerDir * forwardDistance + cam.up + addPos;

        // 🔹 plane 생성
        GameObject plane = Instantiate(paringPrefab);
        plane.transform.position = spawnPos;

        // 🔹 caller 쪽 바라보기
        // z값 매개변수 인자로 초기화 추가함.
        Quaternion lookRotation = Quaternion.LookRotation(caller.transform.position - spawnPos);
        Quaternion zRoll = Quaternion.AngleAxis(zAngle, (caller.transform.position - spawnPos).normalized);

        //추가부분 x,y축 회전 0
        Vector3 rot = (zRoll * lookRotation).eulerAngles;
        plane.transform.rotation = Quaternion.Euler(0f, 0f, rot.z);
        plane.GetComponent<Paring>().ShrinkOverTime(paringTime, caller);
        plane.transform.SetParent(transform, worldPositionStays: true);
    }




    public void SpawnBulletParing(float paringTime, GameObject caller, Vector3 midPoint, float distance, Vector3 direction)
    {
        // 🔹 생성
        GameObject bullet = Instantiate(paringPrefab);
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

        Transform cam = Camera.main.transform;

        // ✅ 카메라에서 caller까지 방향
        Vector3 toCallerDir = (caller.transform.position - cam.position).normalized;

        // ✅ 카메라와 caller 사이 중간 위치 (Z 보정 포함)
        Vector3 midPoint = cam.position + toCallerDir * 2.0f + Vector3.up * 0.2f; //+ offset;

        // 🔹 프리팹 생성
        GameObject circle = Instantiate(circleParingPrefab, midPoint, Quaternion.identity);

        // 🔹 caller 방향 바라보게 + X축 90도 회전 + Z축 고정
        Quaternion lookRotation = Quaternion.LookRotation(caller.transform.position - midPoint);
        Vector3 euler = lookRotation.eulerAngles;
        euler.x = 90f;   // 수직 회전 고정
        circle.transform.rotation = Quaternion.Euler(euler);

        // 🔹 ShrinkOverTime 호출
        Paring p = circle.GetComponent<Paring>();
        if (p != null)
            p.ShrinkOverTime(duration, caller);

        circle.transform.SetParent(transform, worldPositionStays: true);
    }

}