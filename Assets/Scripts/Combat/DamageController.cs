using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class DamageController : MonoBehaviour
{
    public Image whiteScreen;
    public GameObject center;
    public GameObject damageIndicator;
    public GameObject CrackGlass;
    public GameObject paringFailFeedBack;
    public GameObject paringSheild;
    
    private bool _isParingFeedBackEnable;
    private bool _isParingDefenseEnable;
    private bool _isParingShieldOn;
    private float _AttackedDamage=0; //해당 게임의 누적 데미지
    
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
    private bool _isPlayerParingSuccess;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 왼손 단검 콤보 시간 초과시 초기화
        if (_LcomboCount > 0 && Time.time - _LlastAttackTime > _LcomboTimeWindow)
        {
            _LcomboCount = 0;
            WeaponControl.instance.SetSkillEffect(PlayerStatus.WeaponType.ShortSword,true,_LcomboCount);
        }

        // 오른손 단검 콤보 시간 초과시 초기화
        if (_RcomboCount > 0 && Time.time - _RlastAttackTime > _RcomboTimeWindow)
        {
            _RcomboCount = 0;
            WeaponControl.instance.SetSkillEffect(PlayerStatus.WeaponType.ShortSword,false,_RcomboCount);
        }
        Debug.Log(_RcomboCount);
        // 장검 보너스 실시간 증가
        if (_longEnhancerOn)
        {
            float elapsed = Time.time - _longLastAttackTime;
            float ratio = Mathf.Clamp01(elapsed / _longChargeTime);
            _longDamageBonus = ratio * _longFullBonus;
        }
    }

    public void CalculateGetDamage(float input)  //플레이어 데미지 받았을대 - 패링실패시
    {

        
        
        if (_isParingShieldOn||_isPlayerParingSuccess)
        {
            return;
        }
        PlayerStatus.instance.SetHpState(input);
        Image crackImage = CrackGlass.GetComponent<Image>();


        if (_isParingFeedBackEnable)
        {
            Instantiate(paringFailFeedBack,Camera.main.transform.position,Quaternion.identity);
        }

        if (_isParingDefenseEnable)
        {
            OnParingShield();
        }
        // 알파를 0.4로 설정
        Color color = crackImage.color;
        color.a = 0.4f;
        crackImage.color = color;
        // 2초 동안 알파를 0으로 페이드 아웃
        crackImage.DOFade(0f, 1f);
    }
    

    public void CalculateDamage(float inputDamage,PlayerStatus.WeaponType usingWeapon,WatchController.WatchType location,GameObject target)
    {

        if (inputDamage < 0)//패링 성공 데미지 주기 
        {
            Collider coll = target.GetComponent<Collider>();
            float offsetYY = 0f;
            Vector3 spawnPoss;
            if (coll != null)
            {
                spawnPoss = coll.bounds.center + Vector3.up * (coll.bounds.extents.y + offsetYY);
            }
            else
            {
                spawnPoss = target.transform.position + Vector3.up * offsetYY;
            }

            GameObject indicatorr = Instantiate(damageIndicator, spawnPoss, Quaternion.identity);

            indicatorr.GetComponent<DamageIndicator>().InitSet(Mathf.FloorToInt(-inputDamage));





            whiteScreen.DOFade(20f / 255f, 0.1f)
                .OnComplete(() =>
                {
                    whiteScreen.DOFade(0f, 0.1f);
                });
            
            Time.timeScale = 0.1f;
            Time.fixedDeltaTime = 0.02f * Time.timeScale; 


            DOVirtual.DelayedCall(0.2f, () =>
            {
                Time.timeScale = 1f;
                Time.fixedDeltaTime = 0.02f;
            });

            center.transform.DOScale(new Vector3(2.5f, 2.5f, 2.5f), 0.1f) // 1.2
                .OnComplete(() =>
                {
                    center.transform.DOScale(Vector3.one, 0.1f);
                });


            if (WatchController.Instance.CheckIsContainType(ChipCreator.ChipType.ApplyAbsorbFuntion, true) ||
                WatchController.Instance.CheckIsContainType(ChipCreator.ChipType.ApplyAbsorbFuntion, false))
            {
                //흡수 칩을 가지고있다면 
                PlayerStatus.instance.getHp(-inputDamage*0.5f);
            }

            if (target!=null)
            {
                IDamageable damageable = target.GetComponentInChildren<IDamageable>();
                if (damageable != null)
                    damageable.GetDamaged(-inputDamage);
                _AttackedDamage+=-inputDamage;
            }
            
            return;
        }
   
        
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
                
                    _LcomboCount++;
                    _LlastAttackTime = Time.time;
                
                    if(_LcomboCount>=10)
                        _LcomboCount=10;
                    
                     WeaponControl.instance.SetSkillEffect(PlayerStatus.WeaponType.ShortSword,true,_LcomboCount);
               

                     skillDamage = 1 + (_LcomboCount - 1) * _LcomboDamageIncrease;
                
            }
            else if(usingWeapon == PlayerStatus.WeaponType.ThrowObject) // 왼손 투척물이라면
            {
                
            }
        }
        else // 오른손에 대한 데미지 계산 
        {
            if (usingWeapon == PlayerStatus.WeaponType.ShortSword && _RShortComboOn) // 오른손 단검이라면 또한 특성을 가지고 있다면
            {

                _RcomboCount++;
                _RlastAttackTime = Time.time;
                
                if (_RcomboCount >= 10)
                    _RcomboCount = 10;


                WeaponControl.instance.SetSkillEffect(PlayerStatus.WeaponType.ShortSword, false, _RcomboCount);
                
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
        float offsetY = 0f;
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
        
        whiteScreen.DOFade(20f / 255f, 0.1f)
            .OnComplete(() =>
            {
                whiteScreen.DOFade(0f, 0.1f);
            });
        
        center.transform.DOScale(new Vector3(2.5f, 2.5f, 2.5f), 0.1f) // 1.2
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
        target.GetComponentInChildren<IDamageable>().GetDamaged(result);
        //Destroy(target.gameObject);
        _AttackedDamage+=result;
        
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

    public float GetAttackedDamage()
    {
        return _AttackedDamage;
    }

    public void OnParingFeedBack()
    {
        _isParingFeedBackEnable=true;
    }
    public void OnParingDefense()
    {
        _isParingDefenseEnable=true;
    }

    public void OnParingShield()
    {
        _isParingShieldOn = true;
        paringSheild.SetActive(true);
        DOVirtual.DelayedCall(10f, () =>
        {
            paringSheild.SetActive(false);
            _isParingShieldOn = false;
        });
        
    }

    public void OnParingSuccess()
    {
        _isPlayerParingSuccess=true;
        DOVirtual.DelayedCall(1f, () =>
        {
            _isPlayerParingSuccess=false;
        });
    }
}
