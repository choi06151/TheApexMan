using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

public class KnifeController : MonoBehaviour
{
    private float _currentSpeed;
    private Vector3 _lastPosition;
    

    public WatchController.WatchType knifeLocation;
    
    private void Start()
    {
        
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

                    var slashEffect = PoolManager.Instance.GetFromPool("SlashVFX");
                    slashEffect.transform.position = transform.position;
                    slashEffect.transform.rotation = hitRotation;
                   
                    
                    float speedScale;
                    
                    if (knifeLocation == WatchController.WatchType.LeftWatch)
                    {
                       speedScale = hand.leftVelocity*0.03f;
                    }
                    else
                    {
                        speedScale = hand.rightVelocity*0.03f;
                    }
                    _currentSpeed=speedScale;

                    slashEffect.transform
                        .DOScale(Vector3.one * speedScale, 1f) // 1.2
                        .OnComplete(() =>
                        {
                            slashEffect.GetComponent<Poolable>().ReturnToPool();
                        });
                    
                    


                });

            

                GetComponent<WeaponDamageTag>().StartDamageCal(other.gameObject, _currentSpeed);
            
        }
    }

    

}
