using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E4DamageHandler : MonoBehaviour, IDamageable, IHealthable
{
    private float _maxHealth;

    private float _curHealth;
    private bool _isDamaged;
    private bool _isDead;
    private Enemy4 _enemy;

    public bool IsDamaged => _isDamaged;
    public bool IsDead => _isDead;
    public float CurHealth => _curHealth;

    public void Initialize(Enemy4 enemy, float maxHealth)
    {
        _enemy = enemy;
        _maxHealth = maxHealth;
        _curHealth = _maxHealth;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            GetDamaged(10);
        }
    }

    public void ResetIsDamaged()
    {
        _isDamaged = false;
    }

    public void GetDamaged(float damage)
    {
        _curHealth -= damage;
        _curHealth = Mathf.Clamp(_curHealth, 0f, _maxHealth);

        if (_curHealth <= 0f && !_isDead)
        {
            _isDead = true;
            _enemy.ChangeState(Enemy4State.Die);
            return;
        }

        //if (!_isDead)
        //    _isDamaged = true;
    }
}
