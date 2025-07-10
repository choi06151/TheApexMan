using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class DamageController : MonoBehaviour
{
    public GameObject center;
    public GameObject damageIndicator;
    
    private float _LlastAttackTime = -10f; //단검 
    private int _LcomboCount = 0;
    private float _LcomboTimeWindow = 2f;
    private float _LcomboDamageIncrease = 0.1f;
    private bool _LShortComboOn;
    
    private float _RlastAttackTime = -10f;//단검
    private int _RcomboCount = 0;
    private float _RcomboTimeWindow = 2f;
    private float _RcomboDamageIncrease = 0.1f; 
    private bool _RShortComboOn;
    
    
    
    
    private float _longLastAttackTime = -10f; //장검
    private float _longDamageBonus = 0.001f; // 초기 0.1%
    private float _longFullBonus = 0.05f; // 5%
    private float _longBonusReset = 0.001f; // 때릴 때 초기화 값
    private float _longChargeTime = 5f; // 5초
    private bool _longEnhancerOn;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void CalculateDamage(float inputDamage,PlayerStatus.WeaponType usingWeapon,WatchController.WatchType location,GameObject target)
    {
        float skillDamage=1;
        
        //아래는 추가효과
        if (usingWeapon == PlayerStatus.WeaponType.LongSword&&_longEnhancerOn)
        {
            float elapsed = Time.time - _longLastAttackTime;
            float ratio = Mathf.Clamp01(elapsed / _longChargeTime);
            _longDamageBonus = ratio * _longFullBonus;

            skillDamage = 1 + _longDamageBonus;

            _longDamageBonus = _longBonusReset; // 때리면 바로 0.1%로 초기화
            _longLastAttackTime = Time.time;
        }
        else if (location == WatchController.WatchType.LeftWatch) //왼손에 대한 데미지 계산 
        {
            if (usingWeapon == PlayerStatus.WeaponType.ShortSword&&_LShortComboOn) // 왼손 단검이라면
            {
                if (Time.time - _LlastAttackTime <= _LcomboTimeWindow)
                {
                    _LcomboCount++;
                    if(_LcomboCount>=10)
                        _LcomboCount=10;
                }
                else
                {
                    _LcomboCount = 1;
                }
                _LlastAttackTime = Time.time;

                 skillDamage = 1 + (_LcomboCount - 1) * _LcomboDamageIncrease;
                
            }
            else if(usingWeapon == PlayerStatus.WeaponType.ThrowObject) // 왼손 투척물이라면
            {
                
            }
        }
        else // 오른손에 대한 데미지 계산 
        {
            if (usingWeapon == PlayerStatus.WeaponType.ShortSword&&_RShortComboOn) // 오른손 단검이라면 또한 특성을 가지고 있다면
            {
                if (Time.time - _RlastAttackTime <= _RcomboTimeWindow)
                {
                    _RcomboCount++;
                    
                    if(_RcomboCount>=10)
                        _RcomboCount=10;
                }
                else
                {
                    _RcomboCount = 1;
                }
                _RlastAttackTime = Time.time;

                skillDamage = 1 + (_RcomboCount - 1) * _RcomboDamageIncrease;
            }
            else if(usingWeapon == PlayerStatus.WeaponType.ThrowObject)// 왼손 투척물이라면
            {
                
            }
        }

        float result = inputDamage;//무기가 가진 고유 공격력
        float usingRate;
        PlayerStatus stat =PlayerStatus.instance;
        
        usingRate=stat.GetStatValue(usingWeapon, location); //플레이어의 스탯
        
        result*=usingRate; // 플레이어스탯 * 무기 공격력
        result *= skillDamage; //특성적용데미지
        
        Debug.Log(result.ToString());
        Collider col = target.GetComponent<Collider>();
        float offsetY = 0.1f;
        Vector3 spawnPos;
        if (col != null)
        {
            spawnPos = col.bounds.center + Vector3.up * (col.bounds.extents.y + offsetY);
        }
        else
        {
            spawnPos = target.transform.position + Vector3.up * offsetY;
        }

        GameObject indicator = Instantiate(damageIndicator, spawnPos, Quaternion.identity);

        indicator.GetComponent<DamageIndicator>().InitSet(Mathf.FloorToInt(result));
        
        center.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.1f)
            .OnComplete(() =>
            {
                center.transform.DOScale(Vector3.one, 0.1f);
            });


        if (WatchController.Instance.CheckIsContainType(ChipCreator.ChipType.ApplyAbsorbFuntion, true) ||
            WatchController.Instance.CheckIsContainType(ChipCreator.ChipType.ApplyAbsorbFuntion, false))
        {
            //흡수 칩을 가지고있다면 
            stat.getHp(result*0.5f);
        }
        
      
    }
    public void OnLongEnhancer( )
    {

        _longEnhancerOn = true;

    }
    public void OnShortEnhancer(bool isLeft)
    {
        if (isLeft)
        {
            _LShortComboOn = true;
        }
        else
        {
            _RShortComboOn = true;
        }
    }
}
