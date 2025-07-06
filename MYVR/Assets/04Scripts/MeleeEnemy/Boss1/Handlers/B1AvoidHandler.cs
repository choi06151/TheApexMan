using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1AvoidHandler : MonoBehaviour
{
    private Boss1 _enemy;
    private int _maxDamagedAvoidCount;
    private int _minDamagedAvoidCount;
    private int _maxAttackAvoidCount;
    private int _minAttackAvoidCount;

    private int _damagedAvoidCount;
    private int _curDamagedAvoidCount;
    private int _attackAvoidCount;
    private int _curAttackAvoidCount;

    private B1AttackTimeHandler _attackTimeHandler;

    private bool _isAvoid;
    public bool IsAvoid => _isAvoid;

    private void Awake()
    {
        _attackTimeHandler = GetComponent<B1AttackTimeHandler>();
    }

    public void Initialize(Boss1 enemy, int minDamagedAvoidCount, int maxDamagedAvoidCount, int minAttackAvoidCount, int maxAttackAvoidCount)
    {
        _enemy = enemy;
        _minDamagedAvoidCount = minDamagedAvoidCount;
        _maxDamagedAvoidCount= maxDamagedAvoidCount;
        _minAttackAvoidCount= minAttackAvoidCount;
        _maxAttackAvoidCount= maxAttackAvoidCount;

        _damagedAvoidCount = Random.Range(_minDamagedAvoidCount, _maxDamagedAvoidCount);
        _attackAvoidCount = Random.Range(_minAttackAvoidCount, _maxAttackAvoidCount);
    }

    public void ResetIsAvoid()
    {
        _isAvoid = false;
        _damagedAvoidCount = Random.Range(_minDamagedAvoidCount, _maxDamagedAvoidCount);
        _curDamagedAvoidCount = 0;
        _attackAvoidCount = Random.Range(_minAttackAvoidCount, _maxAttackAvoidCount);
        _curAttackAvoidCount = 0;
    }

    public void GetDamagedWhileDamagedState()
    {
        if (_curDamagedAvoidCount < _damagedAvoidCount)
        {
            _enemy.ChangeState(Boss1State.Phaze2Damaged);
            _curDamagedAvoidCount++;
        }
        else
        {
            _isAvoid = true;
            _attackTimeHandler.SetAvoidAttack();
        }
    }
    public void GetDamagedWhileAttackState()
    {
        if (_curAttackAvoidCount < _attackAvoidCount)
        {
            _enemy.ChangeState(Boss1State.Phaze2Damaged);
            _curAttackAvoidCount++;
        }
        else
        {
            _isAvoid = true;
        }
    }
}
