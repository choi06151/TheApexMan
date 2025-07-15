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
        if (other.gameObject.CompareTag("Fense"))
        {
            Rigidbody fenceRb = other.gameObject.GetComponent<Rigidbody>();
            if (fenceRb != null)
            {
                // 충돌 방향으로 힘을 주기
                Vector3 forceDir = other.contacts[0].normal * -1; // 충돌면의 법선 반대방향
                float forcePower = 500f;

                fenceRb.AddForce(forceDir * forcePower);

                Destroy(other.gameObject,4f);
            }
        }
    }
}