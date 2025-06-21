using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParingMaker : MonoBehaviour
{
    public static ParingMaker instance { get; private set; }
    
    
    public GameObject paringPrefab;  
   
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

    public void SpawnSwordParing(float paringTime, GameObject caller, float zAngle)
    {
        if (caller == null) return;

        Transform cam = Camera.main.transform;
        Transform player = this.transform;

        // ✅ caller 방향으로 0.4m 전진한 위치
        Vector3 toCallerDir = (caller.transform.position - cam.position).normalized;
        float forwardDistance = 0.7f;
        float yOffset = Random.Range(0f, 0.2f);
        Vector3 spawnPos = cam.position + toCallerDir * forwardDistance + cam.up * yOffset;

        // 🔹 plane 생성
        GameObject plane = Instantiate(paringPrefab);
        plane.transform.position = spawnPos;

        // 🔹 caller 쪽 바라보기
        // z값 매개변수 인자로 초기화 추가함.
        Quaternion lookRotation = Quaternion.LookRotation(caller.transform.position - spawnPos);
        Quaternion zRoll = Quaternion.AngleAxis(zAngle, (caller.transform.position - spawnPos).normalized);
        //plane.transform.rotation = zRoll * lookRotation;

        //추가부분 x,y축 회전 0
        Vector3 rot = (zRoll * lookRotation).eulerAngles;
        plane.transform.rotation = Quaternion.Euler(0f, 0f, rot.z);
        plane.GetComponent<Paring>().ShrinkOverTime(paringTime, caller);
        plane.transform.SetParent(transform, worldPositionStays: true);
    }




    public void SpawnBulletParing(float paringTime, GameObject caller)
    {
        if (caller == null) return;

        Transform player = Camera.main.transform;

        // 🔹 caller 위치에 XYZ 오차 추가
        Vector3 from = caller.transform.position;
        from += new Vector3(
            Random.Range(-0.1f, 0.1f),
            Random.Range(-0.1f, 0.1f),
            Random.Range(-0.1f, 0.1f)
        );

        // 🔹 player 위치에도 XYZ 오차 추가
        Vector3 to = player.position;
        to += new Vector3(
            Random.Range(-0.1f, 0.1f),
            Random.Range(-0.1f, 0.1f),
            Random.Range(-0.1f, 0.1f)
        );
        to.y -= 0.1f;
        // 🔹 중간 위치
        Vector3 midPoint = (from + to) * 0.5f;

        // 🔹 방향과 거리
        Vector3 direction = (to - from).normalized;
        float distance = Vector3.Distance(from, to);

        // 🔹 생성
        GameObject bullet = Instantiate(paringPrefab);
        bullet.transform.position = midPoint;

        // ✅ 길이를 y축으로 설정
        bullet.transform.localScale = new Vector3(0.05f, distance, 0.05f);

        // ✅ 방향 회전 (y축을 direction으로)
        bullet.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);

        // 🔹 Shrink
        Paring paring = bullet.AddComponent<Paring>();
        paring.ShrinkOverTime(paringTime,caller);

        // 🔹 부모 설정
        bullet.transform.SetParent(transform, worldPositionStays: true);
    }





    



    
}