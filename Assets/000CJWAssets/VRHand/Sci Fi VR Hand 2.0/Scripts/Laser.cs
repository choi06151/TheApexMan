using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    public Rigidbody projectile; // Projectile prefab
    public float speed = 5; // Projectile speed
    public float projectileLifetime = 2.0f; // Projectile destroy time in seconds

    // Update is called once per frame
    void Update()
    {
        if (OVRInput.Get(OVRInput.RawButton.B))
        {
            Rigidbody instantiatedProjectile = Instantiate(projectile, transform.position, transform.rotation) as Rigidbody;
            instantiatedProjectile.velocity = transform.TransformDirection(new Vector3(0, 0, speed));

            // Destroy the projectile after projectileLifetime seconds
            Destroy(instantiatedProjectile.gameObject, projectileLifetime);
        }
    }
}
