using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1DamageHandler : MonoBehaviour, IDamageable, IHealthable
{
    private float _maxHealth;
    
    private float _curHealth;
    private bool _isDamaged;
    private bool _isDead;
    private E1AvoidHandler _avoidHandler;
    private E1AttackTimeHandler _attackTimeHandler;
    private E1JudgeAttackHandler _judgeAttackHandler;
    private Enemy1 _enemy;

    public bool IsDamaged => _isDamaged;
    public bool IsDead => _isDead;
    public float CurHealth => _curHealth;

    private void Awake()
    {
        _avoidHandler = GetComponent<E1AvoidHandler>();
        _attackTimeHandler = GetComponent<E1AttackTimeHandler>();
        _judgeAttackHandler = GetComponent<E1JudgeAttackHandler>();
    }

    public void Initialize(Enemy1 enemy, float maxHealth)
    {
        _enemy = enemy;
        _maxHealth = maxHealth;
        _curHealth = _maxHealth;
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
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
        if (_isDead)
            return;

        _curHealth -= damage;
        _curHealth = Mathf.Clamp(_curHealth, 0f, _maxHealth);

        if (_curHealth <= 0f && !_isDead)
        {
            _isDead = true;
            _enemy.ChangeState(Enemy1State.Die);
            return;
        }

        if(_judgeAttackHandler.IsAttacking)
        {
            _isDamaged = true;
        }

        if (!_attackTimeHandler.CanAttack)
        {
            _isDamaged = true;
        }
    }
}
