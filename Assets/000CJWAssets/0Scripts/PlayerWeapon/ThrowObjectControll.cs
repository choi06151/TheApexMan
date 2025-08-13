using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowObjectControll : MonoBehaviour
{

    private Transform _target;
    private bool _isOnHomingMode;
    private Rigidbody _rb;
    
    public float homingRadius = 4.5f;
    public float baseHomingStrength = 10f;  // 기본값
    public float maxSpeed = 20f;            // 속도가 이 이상이면 회전력 최소
    public float minStrength = 1f;
    public float maxStrength = 20f;
    
    
    // Start is called before the first frame update
    void Start()
    {
     Destroy(gameObject,5);   
    }

    // Update is called once per frame
    void Update()
    {
        if (_isOnHomingMode && _target == null)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, homingRadius);
            float closestDist = float.MaxValue;

            Camera cam = Camera.main;

            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    Vector3 toEnemy = (hit.transform.position - cam.transform.position).normalized;
                    float dot = Vector3.Dot(cam.transform.forward, toEnemy);

                    if (dot > 0.5f) // 카메라 전방 60도 이내
                    {
                        
                        

                        float dist = Vector3.Distance(transform.position, hit.transform.position);
                        if (dist < closestDist)
                        {
                            closestDist = dist;
                            _target = hit.transform;
                        }
                    }
                }
            }
        }


        if (_isOnHomingMode && _target != null)
        {
            
            Vector3 direction = (_target.GetComponent<Collider>().bounds.center - transform.position).normalized;
            
            float speed = _rb.velocity.magnitude;
            float adjustedHomingStrength = Mathf.Lerp(maxStrength, minStrength, speed / maxSpeed); 
            
            _rb.velocity = Vector3.Lerp(_rb.velocity, direction * speed, Time.deltaTime * adjustedHomingStrength);
            // 또는 rb.AddForce(...) 방식도 가능
        }
    }


    public void ThrowStart(Vector3 throwVelocity)
    {
        
        _rb = gameObject.AddComponent<Rigidbody>();
        _rb.isKinematic = false;
        _rb.useGravity = true;
        
        transform.SetParent(null);
        SoundManager.Instance.PlaySound(GameManager.instance.throwStartSfx); //표창 투척 시작 소리 
        
        
        
        
        Vector3 cameraForward = Camera.main.transform.forward;
        cameraForward.y = 0f; // 수평 방향만 반영 (선택사항)

        Vector3 finalDirection = Vector3.Lerp(throwVelocity.normalized, cameraForward.normalized, 0.7f);
        _rb.velocity = finalDirection * throwVelocity.magnitude * 5f;
        _rb.angularVelocity= transform.forward * 30;
        
        
        Instantiate(WeaponControl.instance.throwEffect, transform.position, transform.rotation, transform);
        _isOnHomingMode = true;


    }


    public void OnCollisionEnter(Collision  collision)
    {
        
        Debug.Log(collision.gameObject.name);
        if (collision.gameObject.CompareTag("Enemy"))
        {
            SoundManager.Instance.PlaySound(GameManager.instance.throwHitSfx);// 적에게 피격 소리 
            ContactPoint contact = collision.contacts[0]; 
            GameObject hitEffect=Instantiate(WeaponControl.instance.throwHitEffect, contact.point, Quaternion.LookRotation(contact.normal));
            Destroy(hitEffect,1);//히트 판정 2초후 알아서 삭제
            GetComponent<WeaponDamageTag>().StartDamageCal(collision.gameObject,1);
            Destroy(gameObject);
        }
    }
}
