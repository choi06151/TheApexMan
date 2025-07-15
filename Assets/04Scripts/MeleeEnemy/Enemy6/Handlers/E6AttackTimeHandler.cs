using System.Collections;
using UnityEngine;

public class E6AttackTimeHandler : MonoBehaviour
{
    private float _minWaitTime;
    private float _maxWaitTime;

    private bool _canAttack;
    private Coroutine _attackTimerRoutine;

    public bool CanAttack => _canAttack;

    public void Initialize(float minWaitTime, float maxWaitTime)
    {
        _minWaitTime = minWaitTime;
        _maxWaitTime = maxWaitTime;

        StartAttackTimer();
    }

    public void SetAvoidAttack()
    {
        if (_attackTimerRoutine != null)
        {
            StopCoroutine(_attackTimerRoutine);
            _attackTimerRoutine = null;
        }
        _canAttack = true;
    }

    public void StartAttackTimer()
    {
        if (_attackTimerRoutine != null)
            StopCoroutine(_attackTimerRoutine);

        _attackTimerRoutine = StartCoroutine(AttackTimerRoutine());
    }

    public void ResetAttackFlag()
    {
        _canAttack = false;
        StartAttackTimer();
    }

    private IEnumerator AttackTimerRoutine()
    {
        float waitTime = Random.Range(_minWaitTime, _maxWaitTime);
        yield return new WaitForSeconds(waitTime);
        _canAttack = true;
    }
}

