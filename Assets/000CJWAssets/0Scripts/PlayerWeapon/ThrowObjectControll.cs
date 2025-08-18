using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ThrowObjectControll : MonoBehaviour
{

    private Transform _target;
    private bool _isOnHomingMode;
    private Rigidbody _rb;
    private GameObject _throwEffect;
    
    public float homingRadius = 4.5f;
    public float baseHomingStrength = 10f;  // 기본값
    public float maxSpeed = 20f;            // 속도가 이 이상이면 회전력 최소
    public float minStrength = 1f;
    public float maxStrength = 20f;
    
    
    // Start is called before the first frame update
    void Start()
    {
        DOVirtual.DelayedCall(5f, () =>
        {
            DestroySelf();
        });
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
        
        
        _throwEffect = PoolManager.Instance.GetFromPool("ThrowVFX");
        _throwEffect.transform.SetParent(transform);
        _throwEffect.transform.localPosition = Vector3.zero;
        _throwEffect.transform.localRotation = Quaternion.identity; 
        
        
        _isOnHomingMode = true;


    }


    public void OnCollisionEnter(Collision  collision)
    {
        
        if (collision.gameObject.CompareTag("Enemy"))
        {
            SoundManager.Instance.PlaySound(GameManager.instance.throwHitSfx);// 적에게 피격 소리 
            ContactPoint contact = collision.contacts[0]; 
            
            
            var throwHitEffect= PoolManager.Instance.GetFromPool("ThrowHitVFX");
            throwHitEffect.transform.position = contact.point;
            throwHitEffect.transform.rotation = Quaternion.LookRotation(contact.normal);
            DOVirtual.DelayedCall(1f, () =>
            {
                throwHitEffect.GetComponent<Poolable>().ReturnToPool();
            });

            
            GetComponent<WeaponDamageTag>().StartDamageCal(collision.gameObject,1);

            DestroySelf();
        }
    }



    private void DestroySelf()
    {
        _throwEffect.GetComponent<Poolable>().ReturnToPool();
        Destroy(gameObject);
    }
}
