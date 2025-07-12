using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1AvoidHandler : MonoBehaviour
{
    private Boss1 _enemy;
    private int _maxDamagedAvoidCount;
    private int _minDamagedAvoidCount;

    private int _damagedAvoidCount;
    private int _curDamagedAvoidCount;

    private bool _isAvoid;
    public bool IsAvoid => _isAvoid;
    public void SetIsAvoidTrue() => _isAvoid = true;

    public void Initialize(Boss1 enemy, int minDamagedAvoidCount, int maxDamagedAvoidCount)
    {
        _enemy = enemy;
        _minDamagedAvoidCount = minDamagedAvoidCount;
        _maxDamagedAvoidCount= maxDamagedAvoidCount;

        _damagedAvoidCount = Random.Range(_minDamagedAvoidCount, _maxDamagedAvoidCount);
    }

    public void ResetIsAvoid()
    {
        _isAvoid = false;
        _damagedAvoidCount = Random.Range(_minDamagedAvoidCount, _maxDamagedAvoidCount);
        _curDamagedAvoidCount = 0;
    }

    public void GetDamagedWhileDamagedState()
    {
        if (_curDamagedAvoidCount < _damagedAvoidCount)
        {
            _enemy.ChangeState(Boss1State.Damaged);
            _curDamagedAvoidCount++;
        }
        else
        {
            _isAvoid = true;
        }
    }
}
