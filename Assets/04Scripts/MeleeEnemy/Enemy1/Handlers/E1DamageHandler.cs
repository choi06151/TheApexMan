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
    private Enemy1 _enemy;

    public bool IsDamaged => _isDamaged;
    public bool IsDead => _isDead;
    public float CurHealth => _curHealth;

    private void Awake()
    {
        _avoidHandler = GetComponent<E1AvoidHandler>();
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
        
        _curHealth -= damage;
        _curHealth = Mathf.Clamp(_curHealth, 0f, _maxHealth);

        if (_curHealth <= 0f && !_isDead)
        {
            _isDead = true;
            _enemy.ChangeState(Enemy1State.Die);
            return;
        }
        //Debug.Log(_curHealth);
        //if (!_avoidHandler.IsAvoid && !_isDead)
        //    _isDamaged = true;
    }
}
