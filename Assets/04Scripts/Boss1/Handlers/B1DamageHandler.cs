using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1DamageHandler : MonoBehaviour, IDamageable, IHealthable
{
    private float _maxHealth;
    private float _curHealth;
    private bool _isDamaged;
    private bool _phaze2Entered = false;
    private bool _isDead = false;

    private B1AvoidHandler _avoidHandler;
    private Boss1 _boss;

    public bool IsDamaged => _isDamaged;
    public bool IsDead => _isDead;
    public float CurHealth => _curHealth;

    private void Awake()
    {
        _avoidHandler = GetComponent<B1AvoidHandler>();
    }

    public void Initialize(Boss1 boss, float maxHealth)
    {
        _boss = boss;
        _maxHealth = maxHealth;
        _curHealth = _maxHealth;
        _phaze2Entered = false;
        _isDead = false;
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
        Debug.Log(_curHealth);

        if (!_phaze2Entered && _curHealth <= _maxHealth * 0.5f)
        {
            _phaze2Entered = true;
            _boss.SetBossPhaze(Boss1Phaze.Phaze2);
            _boss.ChangeState(Boss1State.PhazeChange);
            return;
        }

        if (_curHealth <= 0f && !_isDead)
        {
            _isDead = true;
            _boss.ChangeState(Boss1State.Die);
            return;
        }

        //if (!_avoidHandler.IsAvoid)
        //    _isDamaged = true;
    }
}

