using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    public static PlayerStatus instance { get; private set; }

    public enum WeaponType
    {
        None,
        LongSword,
        ShortSword,
        ThrowObject
    }

    private float _maxHp = 100;
    private float _currentHp = 100;
    private float _shortSwordDamageRate = 1;
    private float _longSwordDamageRate = 1;
    private float _throwObjectDamageRate = 1;

    public WeaponType _leftWeapon = WeaponType.None;
    public WeaponType _rightWeapon = WeaponType.None;

    private WeaponData _leftShortSword=null;
    private WeaponData _rightShortSword=null;
    private WeaponData _longSword=null;
    private WeaponData _leftThrowObject=null;
    private WeaponData _rightThrowObject=null;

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

    public void EquipNewWeapon(bool isLeftHand, WeaponType type,WeaponData input)
    {
        if (type != input.type)//올바르지 않은 접근 일때
            return;
        
        if (isLeftHand)
        {
            switch (type)
            {
                case WeaponType.ShortSword:
                {
                     _leftShortSword=input;
                     break;
                }
                case WeaponType.LongSword:
                {
                     _longSword=input;
                    break;
                }
                case WeaponType.ThrowObject:
                {
                     _leftThrowObject=input;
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
                     _rightShortSword=input;
                     break;
                }
                case WeaponType.LongSword:
                {
                     _longSword=input;
                     break;
                }
                case WeaponType.ThrowObject:
                {
                     _rightThrowObject=input;
                     break;
                }

            }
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
    public void Testsetting()
    {
        EquipNewWeapon(true, WeaponType.ShortSword, ArmoryScript.instance.shortSwords[0]);
        EquipNewWeapon(true, WeaponType.ThrowObject, ArmoryScript.instance.throwObjects[0]);
        EquipNewWeapon(false, WeaponType.ShortSword, ArmoryScript.instance.shortSwords[0]);
        EquipNewWeapon(false, WeaponType.ThrowObject, ArmoryScript.instance.throwObjects[0]);
        EquipNewWeapon(false, WeaponType.LongSword, ArmoryScript.instance.longSwords[0]);
    }
}
