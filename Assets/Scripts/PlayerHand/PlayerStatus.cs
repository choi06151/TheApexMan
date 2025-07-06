using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    public static PlayerStatus instance { get; private set; }

    public DamageController damageController;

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

    private WeaponData _leftShortSword = null;
    private WeaponData _rightShortSword = null;
    private WeaponData _longSword = null;
    private WeaponData _leftThrowObject = null;
    private WeaponData _rightThrowObject = null;


    private List<HandUIWeapon> _weaponUILists = new List<HandUIWeapon>();

    private void Awake()
    {

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }


        instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        damageController = GetComponent<DamageController>();
        _weaponUILists=new List<HandUIWeapon>(FindObjectsOfType<HandUIWeapon>());
            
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
            weaponUI.UpdateRenderer();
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
    }

    public void getHp(float input)
    {
        _currentHp += input;
    }

    public float GetCaledDamage(WatchController.WatchType location, WeaponType weaponType)
    {
        float result = GetStatValue(weaponType, location);

        if (weaponType == PlayerStatus.WeaponType.LongSword) //장검이라면
        {
            result *= _longSword.damage; 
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
        Debug.Log(result);
        return result;
       

    }

    public Material GetWeaponRender(WatchController.WatchType location, WeaponType weaponType)
    {
        
        if (weaponType == PlayerStatus.WeaponType.LongSword) //장검이라면
        {
            return _longSword.prefab.GetComponent<MeshRenderer>().material;
        }



        if (location == WatchController.WatchType.LeftWatch) //왼손에 대한 데미지 계산 
        {
            if (weaponType == PlayerStatus.WeaponType.ShortSword) // 왼손 단검이라면
            {
                return _leftShortSword.prefab.GetComponent<MeshRenderer>().material;
            }
            else // 왼손 투척물이라면
            {
                return _leftThrowObject.prefab.GetComponent<MeshRenderer>().material;
            }
        }
        else // 오른손에 대한 데미지 계산  
        {
            if (weaponType == PlayerStatus.WeaponType.ShortSword) // 오른손 단검이라면
            {
                return _rightShortSword.prefab.GetComponent<MeshRenderer>().material;
            }
            else // 왼손 투척물이라면
            {
                return _rightThrowObject.prefab.GetComponent<MeshRenderer>().material;
            }
        }
        
    }

}
