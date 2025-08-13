using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

public class KnifeController : MonoBehaviour
{
    [SerializeField] private GameObject sparkEffect;
    [SerializeField] private GameObject hitEffect;
    private Rigidbody _rb;

    private Vector3 _initialLocalPosition;
    private Quaternion _initialLocalRotation;
    private Transform _originalParent;

    public float currentSpeed { get; private set; }
    private Vector3 _lastPosition;

    private float _lastSparkTime = 0f;
    private float _sparkCooldown = 0.05f;


    public WatchController.WatchType knifeLocation;
    
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.isKinematic = false;

        _lastPosition = transform.position;
        // 위치, 회전 저장
        _originalParent = transform.parent;
        _initialLocalPosition = transform.localPosition;
        _initialLocalRotation = transform.localRotation;
    }

    private void Update()
    {
        
        

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            HandStatusDetectScript hand=HandStatusDetectScript.instance;
            if (knifeLocation == WatchController.WatchType.LeftWatch)
            {
                if (hand.leftVelocity <= 0.2) // 속도가 너무 느리면 반환
                {
                    return;
                }
            }
            else
            {
                if (hand.rightVelocity <= 0.2) // 속도가 너무 느리면 반환
                {
                    return;
                }
            }
            
            
            

                Quaternion hitRotation = transform.rotation;


                DOVirtual.DelayedCall(0.05f, () =>
                {
                    SoundManager.Instance.PlaySound(GameManager.instance.knifeSlashSfx,0.2f);
                    GameObject hit = Instantiate(hitEffect, gameObject.transform.position, hitRotation);
                 
                    hit.transform.localScale = Vector3.zero;
                    
                    float speedScale;
                    
                    if (knifeLocation == WatchController.WatchType.LeftWatch)
                    {
                       speedScale = hand.leftVelocity*0.03f;
                    }
                    else
                    {
                        speedScale = hand.rightVelocity*0.03f;
                    }
                    currentSpeed=speedScale;

                    hit.transform.DOScale(Vector3.one * speedScale, 0.2f); // 1.2



                });




                GetComponent<WeaponDamageTag>().StartDamageCal(other.gameObject, currentSpeed);
            
        }
    }


    // private void OnCollisionEnter(Collision collision)
    // {
    //     if (collision.gameObject.CompareTag("Enemy"))
    //     {
    //         if (currentSpeed >= 1.0f) // ✅ 이 조건 추가! 1.0은 예시, 무기별로 조정 가능
    //         {
    //             //_rb.isKinematic = true;
    //
    //             ContactPoint contact = collision.contacts[0];
    //             GameObject HitEffect = Instantiate(hitEffect, contact.point, Quaternion.identity);
    //             Destroy(HitEffect, 0.2f);
    //             GetComponent<WeaponDamageTag>().StartDamageCal(collision.gameObject,currentSpeed);
    //         }
    //     }
    // }

    // private void OnCollisionStay(Collision collision)
    // {
    //     if (Time.time - _lastSparkTime < _sparkCooldown) return;
    //
    //     KnifeController otherKnife = collision.gameObject.GetComponent<KnifeController>();
    //     if (otherKnife == null) return;
    //
    //     if (this.currentSpeed > otherKnife.currentSpeed)
    //     {
    //         _lastSparkTime = Time.time;
    //
    //         ContactPoint contact = collision.contacts[0];
    //         Vector3 between = (transform.position - collision.transform.position).normalized;
    //
    //         Quaternion rotation = Quaternion.LookRotation(between, Vector3.up);
    //         GameObject spark = Instantiate(sparkEffect, contact.point, rotation);
    //
    //         Destroy(spark, 0.05f);
    //     }
    // }
    
    // private void OnCollisionExit(Collision collision)
    // {
    //     if (collision.gameObject.CompareTag("PlayerWeapon") && collision.gameObject != this.gameObject)
    //     {
    //         // 복귀 루틴 시작
    //         StartCoroutine(RestoreToInitialTransform());
    //     }
    //     else
    //     {
    //         StartCoroutine(RestoreToInitialTransform());
    //        
    //     }
    // }
    //
    // private IEnumerator RestoreToInitialTransform()
    // {
    //     _rb.isKinematic = true;
    //
    //     float duration = 0.3f;
    //     float elapsed = 0f;
    //
    //     Vector3 startLocalPos = transform.localPosition;
    //     Quaternion startLocalRot = transform.localRotation;
    //
    //     while (elapsed < duration)
    //     {
    //         elapsed += Time.deltaTime;
    //         float t = elapsed / duration;
    //
    //         transform.localPosition = Vector3.Lerp(startLocalPos, _initialLocalPosition, t);
    //         transform.localRotation = Quaternion.Slerp(startLocalRot, _initialLocalRotation, t);
    //
    //         yield return null;
    //     }
    //
    //     transform.localPosition = _initialLocalPosition;
    //     transform.localRotation = _initialLocalRotation;
    //
    //     _rb.isKinematic = false;
    // }

}
