using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1AvoidHandler : MonoBehaviour
{
    [SerializeField] private int _maxDamagedAvoidCount = 6;
    [SerializeField] private int _minDamagedAvoidCount = 2;

    [SerializeField] private int _maxAttackAvoidCount = 4;
    [SerializeField] private int _minAttackAvoidCount = 2;

    private int _damagedAvoidCount;
    private int _curDamagedAvoidCount;

    private int _attackAvoidCount;
    private int _curAttackAvoidCount;

    [SerializeField] private Enemy1 _enemy;
    private E1AttackTimeHandler _attackTimeHandler;

    private bool _isAvoid;
    public bool IsAvoid => _isAvoid;

    private void Awake()
    {
        _attackTimeHandler = GetComponent<E1AttackTimeHandler>();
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
            _enemy.ChangeState(Enemy1State.Damaged);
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
            _enemy.ChangeState(Enemy1State.Damaged);
            _curAttackAvoidCount++;
        }
        else
        {
            _isAvoid = true;
        }
    }
}
