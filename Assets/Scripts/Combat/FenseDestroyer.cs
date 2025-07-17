using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FenseDestroyer : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Fence"))
        {
            Rigidbody fenceRb = other.gameObject.GetComponent<Rigidbody>();
            if (fenceRb != null)
            {
                Vector3 playerPos = Camera.main.transform.position;

              
                Vector3 forceDir = (playerPos - other.transform.position).normalized;

                float forcePower = 5f;
                fenceRb.AddForce(forceDir * forcePower, ForceMode.Impulse);

             
                Debug.DrawRay(other.transform.position, forceDir * 2, Color.green, 2f);
                Debug.Log($"Fence에 Force {forceDir * forcePower} 적용");

                Destroy(other.gameObject, 4f);
            }
        }
    }

}