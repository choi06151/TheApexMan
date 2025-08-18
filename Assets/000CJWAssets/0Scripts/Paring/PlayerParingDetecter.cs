using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PlayerParingDetecter : MonoBehaviour
{
    
    public Transform handler;
    private IStunable _Istunable;
    public IDamageable Damageable=>_Idamageable;
    
    private IDamageable _Idamageable;
    private IJudgeAttackable _iJudgeAttackable;
    // Start is called before the first frame update

    private void Awake()
    {
        _Istunable=handler.GetComponent<IStunable>();
        _Idamageable=handler.GetComponent<IDamageable>();
        _iJudgeAttackable=handler.GetComponent<IJudgeAttackable>();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerWeapon") && _iJudgeAttackable.IsAttacking)
        {
            PlayerStatus.instance.damageController.OnParingSuccess();
            SoundManager.Instance.PlaySound(GameManager.instance.paringSuccessSfx);
            // 트리거 충돌 위치 유사값 계산
            Vector3 hitPoint = other.ClosestPoint(transform.position);

            // 이펙트 소환
   
            GameObject paringSuccessEffect=PoolManager.Instance.GetFromPool("ParingSuccessVFX");
            paringSuccessEffect.transform.position = hitPoint;
            paringSuccessEffect.transform.rotation = Quaternion.identity;
            paringSuccessEffect.transform.localScale = Vector3.one*0.7f;

            DOVirtual.DelayedCall(2.0f, () =>
            {
                paringSuccessEffect.GetComponent<Poolable>().ReturnToPool();
            });

            
            if (GameManager.instance.CurrentState == GameManager.GameState.WeaponSelect)//튜토리얼중이라면 
            {
                GameManager.instance.isParingSuccess = true;
                _Idamageable.GetDamaged(999999);
                return;
            }
            
            // 패링 성공 처리
            _Idamageable.GetDamaged(10);
            PlayerStatus.instance.damageController.CalculateDamage(-10, PlayerStatus.WeaponType.LongSword,
                WatchController.WatchType.LeftWatch, gameObject);

            

        // Istunable.ParingSuccessed();
            // DOVirtual.DelayedCall(0.3f, () =>
            // {
            //     Idamageable.GetDamaged(10);
            //     PlayerStatus.instance.damageController.CalculateDamage(-10, PlayerStatus.WeaponType.LongSword,
            //         WatchController.WatchType.LeftWatch, gameObject);
            // });
            
        }
        else if (other.CompareTag("MainCamera")&&_iJudgeAttackable.IsAttacking)
        {
            PlayerStatus.instance.damageController.CalculateGetDamage(10); //플레이어한테 데미지 주기
        }
    }


}
