using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponDamageTag : MonoBehaviour
{

    private float _damage;
    private WatchController.WatchType _handLocation;
    private PlayerStatus.WeaponType _weaponType;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InitSetting(float damage,WatchController.WatchType location,PlayerStatus.WeaponType type)
    {
        _damage=damage;
        _handLocation=location;
        _weaponType = type;
    }

    public void StartDamageCal(GameObject target)
    {
        PlayerStatus.instance.damageController.CalculateDamage(_damage,_weaponType,_handLocation,target);
    }
}
