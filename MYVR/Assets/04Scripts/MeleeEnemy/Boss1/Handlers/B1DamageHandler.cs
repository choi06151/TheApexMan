using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1DamageHandler : MonoBehaviour
{
    private float _maxHealth;
    private float _curHealth;
    private bool _isDamaged;
    private bool _hasChangedState; 

    private B1AvoidHandler _avoidHandler;
    private Boss1 _enemy;

    public bool HasChangedState => _hasChangedState;
    public bool IsDamaged => _isDamaged;

    private void Awake()
    {
        _avoidHandler = GetComponent<B1AvoidHandler>();
    }

    public void Initialize(Boss1 enemy, float maxHealth)
    {
        _enemy = enemy;
        _maxHealth = maxHealth;
        _curHealth = _maxHealth;
        _hasChangedState = false; 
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

        if (_curHealth <= _maxHealth * 0.5f && !_hasChangedState)
        {
            _enemy.ChangeState(Boss1State.PhazeChange);
            _hasChangedState = true;
            _isDamaged = false;
            _avoidHandler.SetIsAvoidTrue();
        }

        if (_curHealth <= 0f)
        {
            Debug.Log("사망이용~~!");
        }
        else
        {
            if (!_avoidHandler.IsAvoid)
            {
                Debug.Log("Hi");
                _isDamaged = true;
            }

            Debug.Log("Hi");
        }
    }
}

