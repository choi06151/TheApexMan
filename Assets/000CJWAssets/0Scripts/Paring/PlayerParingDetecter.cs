using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PlayerParingDetecter : MonoBehaviour
{
    public GameObject successVfx;
    public Transform handler;
    private IStunable Istunable;
    public IDamageable Damageable=>Idamageable;
    
    private IDamageable Idamageable;
    private IJudgeAttackable iJudgeAttackable;
    // Start is called before the first frame update

    private void Awake()
    {
        Istunable=handler.GetComponent<IStunable>();
        Idamageable=handler.GetComponent<IDamageable>();
        iJudgeAttackable=handler.GetComponent<IJudgeAttackable>();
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
        if (other.CompareTag("PlayerWeapon") && iJudgeAttackable.IsAttacking)
        {
            PlayerStatus.instance.damageController.OnParingSuccess();
            SoundManager.Instance.PlaySound(GameManager.instance.paringSuccessSfx);
            // 트리거 충돌 위치 유사값 계산
            Vector3 hitPoint = other.ClosestPoint(transform.position);

            // 이펙트 소환
            GameObject vfx = Instantiate(successVfx, hitPoint, Quaternion.identity);
            vfx.transform.localScale = Vector3.one * 0.7f;

            // 일정 시간 후 제거
            Destroy(vfx, 2.0f);

            
            if (GameManager.instance.CurrentState == GameManager.GameState.WeaponSelect)//튜토리얼중이라면 
            {
                GameManager.instance.isParingSuccess = true;
                Idamageable.GetDamaged(999999);
                return;
            }
            
            // 패링 성공 처리
            Idamageable.GetDamaged(10);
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
        else if (other.CompareTag("MainCamera")&&iJudgeAttackable.IsAttacking)
        {
            PlayerStatus.instance.damageController.CalculateGetDamage(10); //플레이어한테 데미지 주기
        }
    }


}
