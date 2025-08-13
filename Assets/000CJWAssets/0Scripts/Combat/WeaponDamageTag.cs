using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponDamageTag : MonoBehaviour
{
    private float _damage;
    private WatchController.WatchType _handLocation;
    private PlayerStatus.WeaponType _weaponType;

    // 공격 쿨타임 설정
    [SerializeField] private float _attackCooldown = 0.7f; // 무기별로 0.3~1.0f로 조절 가능
    private float _lastAttackTime = -Mathf.Infinity;

    public void InitSetting(float damage, WatchController.WatchType location, PlayerStatus.WeaponType type)
    {
        _damage = damage;
        _handLocation = location;
        _weaponType = type;
    }
    public void StartDamageCal(GameObject target, float speed)
    {
        if (Time.time - _lastAttackTime >= _attackCooldown)
        {
            float minSpeed = 1.0f;
            float maxSpeed = 5.0f;

            float normalizedSpeed = Mathf.Clamp01((speed - minSpeed) / (maxSpeed - minSpeed)); // 0~1
            float scaledSpeed = 1.0f + normalizedSpeed * 1.0f; // 1~2

            PlayerStatus.instance.damageController.CalculateDamage(_damage * scaledSpeed, _weaponType, _handLocation, target);
            _lastAttackTime = Time.time;
        }
    }

}