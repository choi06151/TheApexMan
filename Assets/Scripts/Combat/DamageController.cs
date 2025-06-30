using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public float CalculateDamage(float inputDamage,PlayerStatus.WeaponType usingWeapon,WatchController.WatchType location)
    {
        float result = inputDamage;
        float usingRate;
        PlayerStatus stat =PlayerStatus.instance;
        
        usingRate=stat.GetStatValue(usingWeapon, location);
        
        if (usingWeapon == PlayerStatus.WeaponType.LongSword)
        {
            
        }
        
        
        
        if (location == WatchController.WatchType.LeftWatch) //왼손에 대한 데미지 계산 
        {
            if (usingWeapon == PlayerStatus.WeaponType.ShortSword) // 왼손 단검이라면
            {
                
            }
            else // 왼손 투척물이라면
            {
                
            }
        }
        else // 오른손에 대한 데미지 계산 
        {
            if (usingWeapon == PlayerStatus.WeaponType.ShortSword) // 오른손 단검이라면
            {
                
            }
            else // 왼손 투척물이라면
            {
                
            }
        }




        if (WatchController.Instance.CheckIsContainType(ChipCreator.ChipType.ApplyAbsorbFuntion, true) ||
            WatchController.Instance.CheckIsContainType(ChipCreator.ChipType.ApplyAbsorbFuntion, false))
        {
            //흡수 칩을 가지고있다면 
            stat.getHp(result*0.5f);
        }
        
        return result;
    }
}
