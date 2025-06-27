using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E3ShootHandler : MonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;

    public void SpawnBullet(float paringTime, Vector3 midPoint, float distance, Vector3 direction)
    {
        GameObject bullet = Instantiate(_bulletPrefab);
        bullet.transform.position = midPoint;
        bullet.transform.localScale = new Vector3(0.05f, distance, 0.05f);
        bullet.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);

        E3Bullet paring = bullet.AddComponent<E3Bullet>();
        paring.ShrinkOverTime(paringTime);

        //bullet.transform.SetParent(transform, worldPositionStays: true);
    }
}
