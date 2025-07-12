using UnityEngine;

public class B2AvoidHandler : MonoBehaviour
{
    private Boss2 _enemy;
    private int _maxDamagedAvoidCount;
    private int _minDamagedAvoidCount;

    private int _damagedAvoidCount;
    private int _curDamagedAvoidCount;

    private B2AttackTimeHandler _attackTimeHandler;

    private bool _isAvoid;
    public bool IsAvoid => _isAvoid;

    public void SetIsAvoidTrue() => _isAvoid = true;

    private void Awake()
    {
        _attackTimeHandler = GetComponent<B2AttackTimeHandler>();
    }

    public void Initialize(Boss2 enemy, int minDamagedAvoidCount, int maxDamagedAvoidCount)
    {
        _enemy = enemy;
        _minDamagedAvoidCount = minDamagedAvoidCount;
        _maxDamagedAvoidCount = maxDamagedAvoidCount;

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
            _enemy.ChangeState(Boss2State.Damaged);
            _curDamagedAvoidCount++;
        }
        else
        {
            _isAvoid = true;
            _attackTimeHandler.SetAvoidAttack();
        }
    }
}
