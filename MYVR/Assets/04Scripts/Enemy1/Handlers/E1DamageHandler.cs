using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1DamageHandler : MonoBehaviour
{
    private float _maxHealth;
    
    private float _curHealth;
    private bool _isDamaged;
    private E1AvoidHandler _avoidHandler;

    public bool IsDamaged => _isDamaged;

    private void Awake()
    {
        _avoidHandler = GetComponent<E1AvoidHandler>();
    }

    public void Initialize(float maxHealth)
    {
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

        //사망 이벤트 작성 예정
        if(_curHealth <= 0f) 
        {
            Debug.Log("사망이용~~!");
        }
        else
        {
            if(!_avoidHandler.IsAvoid)
                _isDamaged = true;
        }
    }
}
