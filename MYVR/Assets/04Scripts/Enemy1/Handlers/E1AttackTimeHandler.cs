using System.Collections;
using UnityEngine;

public class E1AttackTimeHandler : MonoBehaviour
{
    [SerializeField] private Enemy1 _enemy;

    [Header("추후 상위 관리자가 초기화")]
    [SerializeField] private float _minWaitTime = 1f;
    [SerializeField] private float _maxWaitTime = 2f;

    private bool _canAttack;
    public bool CanAttack => _canAttack;

    private Coroutine _attackTimerRoutine;

    private void OnEnable()
    {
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

