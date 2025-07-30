using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.UI;
using UnityEngine.UI;

public class PlayerStatus : MonoBehaviour
{
    public static PlayerStatus instance { get; private set; }

    public DamageController damageController;
    public HPIndicator hpIndicator;
    
    
    public enum WeaponType
    {
        None,
        LongSword,
        ShortSword,
        ThrowObject
    }

    private float _maxHp = 100;
    private float _currentHp = 100;
    private float _LshortSwordDamageRate = 1;
    private float _RshortSwordDamageRate = 1;
    private float _longSwordDamageRate = 1;
    private float _LthrowObjectDamageRate = 1;
    private float _RthrowObjectDamageRate = 1;

    public WeaponType _leftWeapon = WeaponType.None;
    public WeaponType _rightWeapon = WeaponType.None;

    [SerializeField]
    private WeaponData _leftShortSword = null;
    [SerializeField]
    private WeaponData _rightShortSword = null;
    [SerializeField]
    private WeaponData _longSword = null;
    [SerializeField]
    private WeaponData _leftThrowObject = null;
    [SerializeField]
    private WeaponData _rightThrowObject = null;

    [SerializeField]
    private List<HandUIWeapon> _weaponUILists = new List<HandUIWeapon>();

    public GameObject brokenGlass;
    
    [SerializeField]private Outline _rightHandOutline;
    [SerializeField]private Outline _leftHandOutline;
    
    private void Awake()
    {

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }


        instance = this;

        
    }

    private void Start()
    {
        damageController = GetComponent<DamageController>();
      
        
       ArmoryScript.instance.StartWeapon();
    }

    public WeaponData GetWeaponData(bool isLeftHand, WeaponType type)
    {
        if (isLeftHand)
        {
            switch (type)
            {
                case WeaponType.ShortSword:
                {
                    return _leftShortSword;
                }
                case WeaponType.LongSword:
                {
                    return _longSword;

                }
                case WeaponType.ThrowObject:
                {
                    return _leftThrowObject;
                }

            }
        }
        else
        {
            switch (type)
            {
                case WeaponType.ShortSword:
                {
                    return _rightShortSword;
                }
                case WeaponType.LongSword:
                {
                    return _longSword;
                }
                case WeaponType.ThrowObject:
                {
                    return _rightThrowObject;
                }

            }
        }

        return null;
    }

    public void EquipNewWeapon(bool isLeftHand, WeaponType type, WeaponData input)
    {
        if (type != input.type) //올바르지 않은 접근 일때
            return;

       
        Debug.Log("test"+_weaponUILists.Count);
        
        if (isLeftHand)
        {
            switch (type)
            {
                case WeaponType.ShortSword:
                {
                    _leftShortSword = input;
                    break;
                }
                case WeaponType.LongSword:
                {
                    _longSword = input;
                    break;
                }
                case WeaponType.ThrowObject:
                {
                    _leftThrowObject = input;
                    break;
                }

            }
        }
        else
        {
            switch (type)
            {
                case WeaponType.ShortSword:
                {
                    _rightShortSword = input;
                    break;
                }
                case WeaponType.LongSword:
                {
                    _longSword = input;
                    break;
                }
                case WeaponType.ThrowObject:
                {
                    _rightThrowObject = input;
                    break;
                }

            }
        }
        
        //무기가 바꿀때 

        foreach (var weaponUI in _weaponUILists)
        {
            Debug.Log("Renderer");
            //weaponUI.UpdateRenderer();
        }
    }

    public bool CheckPlayerHasLongSword()
    {
        if (_leftWeapon == WeaponType.LongSword || _rightWeapon == WeaponType.LongSword) //플레이어가 장검장착인지
        {
            return true;
        }

        return false;
    }



    public float GetStatValue(PlayerStatus.WeaponType usingWeapon, WatchController.WatchType location)
    {
        float result;


        if (usingWeapon == PlayerStatus.WeaponType.LongSword) //장검이라면
        {
            result = _longSwordDamageRate; 
        }



        if (location == WatchController.WatchType.LeftWatch) //왼손에 대한 데미지 계산 
        {
            if (usingWeapon == PlayerStatus.WeaponType.ShortSword) // 왼손 단검이라면
            {
                result = _LshortSwordDamageRate;
            }
            else // 왼손 투척물이라면
            {
                result = _LthrowObjectDamageRate;
            }
        }
        else // 오른손에 대한 데미지 계산  
        {
            if (usingWeapon == PlayerStatus.WeaponType.ShortSword) // 오른손 단검이라면
            {
                result = _RshortSwordDamageRate;
            }
            else // 왼손 투척물이라면
            {
                result = _RthrowObjectDamageRate;
            }
        }


        
        return result;

    }


    public void SetStatValue(float input, PlayerStatus.WeaponType usingWeapon, WatchController.WatchType location)
    {
        if (usingWeapon == PlayerStatus.WeaponType.LongSword) //장검이라면
        {
            _longSwordDamageRate += input; // 왼쑛 + 우쑛
        }



        if (location == WatchController.WatchType.LeftWatch) //왼손에 대한 데미지 계산 
        {
            if (usingWeapon == PlayerStatus.WeaponType.ShortSword) // 왼손 단검이라면
            {
                _LshortSwordDamageRate += input;
            }
            else // 왼손 투척물이라면
            {
                _LthrowObjectDamageRate += input;
            }
        }
        else // 오른손에 대한 데미지 계산  
        {
            if (usingWeapon == PlayerStatus.WeaponType.ShortSword) // 오른손 단검이라면
            {
                _RshortSwordDamageRate += input;
            }
            else // 왼손 투척물이라면
            {
                _RthrowObjectDamageRate += input;
            }
        }
    }

    public void SetMaxHpValue(float input)
    {
        _maxHp += input;
        _currentHp += 100;
        hpIndicator.UpdateHp();
    }

    public void getHp(float input) //체력을 얻기 
    {
        _currentHp += input;
    }
    public float getCurrentHpStat()
    {
        return _currentHp;
    }
    public float getMaxHpStat()
    {
        return _maxHp;
    }

    public void SetHpState(float input)
    {
        _currentHp -= input;
        hpIndicator.UpdateHp();
        if (_currentHp <= 0)
        {
            PlayerDie();
            //죽음처리
        }
    }

    private void PlayerDie()
    {
        // 이미지 컴포넌트 가져오기
        Image crackImage = brokenGlass.GetComponent<Image>();
        Color initialColor = crackImage.color;
        initialColor.a = 0f;
        crackImage.color = initialColor; // 처음에는 완전 투명

        // 알파값 0 → 0.4로 페이드
        crackImage.DOFade(0.4f, 1f)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true); // timeScale 영향 안 받게

        // 시간 슬로우
        DOTween.To(() => Time.timeScale, x => Time.timeScale = x, 0f, 1f)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                crackImage.DOFade(0f, 0.5f)
                    .SetEase(Ease.OutQuad);
                    
                
                Time.timeScale = 1;
                
                GameManager.instance.SetEndUI(false);
                //DialogueText.Instance.ShowDialogue(10);
            });
    }

    public float GetCaledDamage(WatchController.WatchType location, WeaponType weaponType)
    {
        float result = GetStatValue(weaponType, location);//현재 플레이어의 능력치 

        if (weaponType == PlayerStatus.WeaponType.LongSword) //장검이라면
        {
            result *= _longSword.damage; // 현재 무기의 공격력 
            return result;
        }



        if (location == WatchController.WatchType.LeftWatch) //왼손에 대한 데미지 계산 
        {
            if (weaponType == PlayerStatus.WeaponType.ShortSword) // 왼손 단검이라면
            {
                result *= _leftShortSword.damage;
            }
            else // 왼손 투척물이라면
            {
                  result *= _leftThrowObject.damage;
            }
        }
        else // 오른손에 대한 데미지 계산  
        {
            if (weaponType == PlayerStatus.WeaponType.ShortSword) // 오른손 단검이라면
            {
                result *= _rightShortSword.damage;
            }
            else // 왼손 투척물이라면
            {
                result *= _rightThrowObject.damage;
            }
        }
       
        return result;
       

    }

    public Mesh GetWeaponRender(WatchController.WatchType location, WeaponType weaponType)
    {
        
        if (weaponType == PlayerStatus.WeaponType.LongSword) //장검이라면
        {
            if (_longSword == null)
            {
                return null;
                
            }
                return _longSword.mesh;
        }



        if (location == WatchController.WatchType.LeftWatch) //왼손에 대한 데미지 계산 
        {
            if (weaponType == PlayerStatus.WeaponType.ShortSword) // 왼손 단검이라면
            {
                if (_leftShortSword == null)
                {
                    return null;
                
                }
                return _leftShortSword.mesh;
            }
            else // 왼손 투척물이라면
            {
                if (_leftThrowObject == null)
                {
                    return null;
                
                }
                return _leftThrowObject.mesh;
            }
        }
        else // 오른손에 대한 데미지 계산  
        {
            if (weaponType == PlayerStatus.WeaponType.ShortSword) // 오른손 단검이라면
            {
                if (_rightShortSword == null)
                {
                    return null;
                
                }
                return _rightShortSword.mesh;
            }
            else // 왼손 투척물이라면
            {
                if (_rightThrowObject == null)
                {
                    return null;
                
                }
                return _rightThrowObject.mesh;
            }
        }
        
    }


    public WeaponData GetWeaponData(WatchController.WatchType location, WeaponType weaponType)
    {
        if (weaponType == PlayerStatus.WeaponType.LongSword) //장검이라면
        {
            if (_longSword == null)
            {
                return null;
                
            }
            return _longSword;
        }



        if (location == WatchController.WatchType.LeftWatch) //왼손에 대한 데미지 계산 
        {
            if (weaponType == PlayerStatus.WeaponType.ShortSword) // 왼손 단검이라면
            {
                if (_leftShortSword == null)
                {
                    return null;
                
                }
                return _leftShortSword;
            }
            else // 왼손 투척물이라면
            {
                if (_leftThrowObject == null)
                {
                    return null;
                
                }
                return _leftThrowObject;
            }
        }
        else // 오른손에 대한 데미지 계산  
        {
            if (weaponType == PlayerStatus.WeaponType.ShortSword) // 오른손 단검이라면
            {
                if (_rightShortSword == null)
                {
                    return null;
                
                }
                return _rightShortSword;
            }
            else // 왼손 투척물이라면
            {
                if (_rightThrowObject == null)
                {
                    return null;
                
                }
                return _rightThrowObject;
            }
        }
    }
    
    public void UpdateWeaponUI()
    {
        foreach (var weaponUI in _weaponUILists)
        {
            
            weaponUI.UpdateRenderer();
        }
    }


    public void SwitchHandOutline(WatchController.WatchType Location, bool isOn)
    {
        if (Location == WatchController.WatchType.LeftWatch)
        {
            if (isOn)
            {
             
                _leftHandOutline.enabled = true;
            }
            else
            {
                _leftHandOutline.enabled = false;
            }
        }
        else
        {
            if (isOn)
            {
                _rightHandOutline.enabled = true;
            }
            else
            {
                _rightHandOutline.enabled = false;
            }
        }
    }
}
