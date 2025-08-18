using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParingMaker : MonoBehaviour
{
    public static ParingMaker instance { get; private set; }
    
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
        Vector3 forward = enemy.forward;
        Vector3 up = enemy.up;
        float forwardDistance = 0.35f;

        Vector3 spawnPos = enemy.position + forward * forwardDistance + up * 1.0f + localOffset;

        GameObject paringObject=PoolManager.Instance.GetFromPool("Paring");
        paringObject.transform.position = spawnPos;
      
        Quaternion lookRotation = Quaternion.LookRotation(-forward); // 칼이 적을 바라보게
        Quaternion zRoll = Quaternion.AngleAxis(zAngle, forward);
        Vector3 rot = (zRoll * lookRotation).eulerAngles;
        paringObject.transform.rotation=Quaternion.Euler(0f, rot.y, rot.z);
        paringObject.GetComponent<Paring>().ShrinkOverTime(paringTime, caller);
        paringObject.transform.SetParent(transform, worldPositionStays: true);
        
     
    }





    public void SpawnBulletParing(float paringTime, GameObject caller, Vector3 midPoint, float distance, Vector3 direction)
    {
        GameObject bulletParingObject=PoolManager.Instance.GetFromPool("BulletParing");
        bulletParingObject.transform.position=midPoint;
        bulletParingObject.transform.localScale=new Vector3(0.05f, distance, 0.05f);
        bulletParingObject.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
        Paring paring = bulletParingObject.AddComponent<Paring>();
        paring.ShrinkOverTime(paringTime, caller);
        // 🔹 부모 설정
        bulletParingObject.transform.SetParent(transform, worldPositionStays: true);
       
    }

    public void SpawnCircleParing(float duration, GameObject caller, float radius, Vector3 offset)
    {
        if (caller == null) return;

        Transform enemy = caller.transform;

       
        Vector3 forward = enemy.forward;
        Vector3 up = enemy.up;
        float forwardDistance = 0.35f;

        // 로컬 offset 적용
        Vector3 localOffset = enemy.TransformDirection(offset);

        Vector3 spawnPos = enemy.position 
                           + forward * forwardDistance 
                           + up * 1.0f 
                           + localOffset;

        GameObject circleParingObject=PoolManager.Instance.GetFromPool("CircleParing");
        Quaternion lookRotation = Quaternion.LookRotation(-forward);  // Sword처럼 caller 뒤쪽 바라보기
        Vector3 euler = lookRotation.eulerAngles;
        euler.x = 90f; // 원판이 수평으로 보이게
        circleParingObject.transform.rotation = Quaternion.Euler(euler);

       
        Paring p = circleParingObject.GetComponent<Paring>();
        if (p != null)
            p.ShrinkOverTime(duration, caller);

        circleParingObject.transform.SetParent(transform, worldPositionStays: true);
        
        
        
    }

}