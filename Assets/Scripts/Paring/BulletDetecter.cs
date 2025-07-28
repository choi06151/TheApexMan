using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDetecter : MonoBehaviour
{
    
    public GameObject successVfx;
    public Transform detectLocation;
    public float radius = 0.3f;
    public float distance = 1.0f;

    void Start() { }

    void Update() { }

    public void IsKnifeIn()
    {
        Vector3 point1 = detectLocation.position + detectLocation.up * 10f;
        Vector3 point2 = detectLocation.position + detectLocation.up * -10f;

        Collider[] hits = Physics.OverlapCapsule(point1, point2, radius);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("PlayerWeapon"))
            {
                GameObject vfx = Instantiate(successVfx, hit.transform.position, Quaternion.identity);

                return;
                
            }
        }
        PlayerStatus.instance.damageController.CalculateGetDamage(10);

       
    }


    private void OnDrawGizmos()
    {
        if (detectLocation == null) return;

        Vector3 point1 = detectLocation.position + detectLocation.up * 10f;
        Vector3 point2 = detectLocation.position + detectLocation.up * -10f;

        Gizmos.color = Color.red;

        // 양 끝 원 그리기
        Gizmos.DrawWireSphere(point1, radius);
        Gizmos.DrawWireSphere(point2, radius);

        // 네 방향에서 연결선 그려서 원기둥 느낌
        Vector3 right = detectLocation.right * radius;
        Vector3 forward = detectLocation.forward * radius;

        Gizmos.DrawLine(point1 + right, point2 + right);
        Gizmos.DrawLine(point1 - right, point2 - right);
        Gizmos.DrawLine(point1 + forward, point2 + forward);
        Gizmos.DrawLine(point1 - forward, point2 - forward);
    }


}