using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E2StunHandler : MonoBehaviour, IStunable
{
    private Coroutine _stunCoroutine;
    private bool _isStunned = false;
    private Enemy2 _enemy;

    public bool IsStunned => _isStunned;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
            ParingSuccessed();
    }
    public void Initialize(Enemy2 enemy)
    {
        _enemy = enemy;
    }

    public void ParingSuccessed()
    {
        _isStunned = true;
    }

    public void StartStun(float duration = 0.5f)
    {
        if (_stunCoroutine != null)
            StopCoroutine(_stunCoroutine);

        _stunCoroutine = StartCoroutine(StunCoroutine(duration));
    }

    public void StopStun()
    {
        if (_stunCoroutine != null)
        {
            StopCoroutine(_stunCoroutine);
            _stunCoroutine = null;
        }

        _enemy.Animator.speed = 1;
        _enemy.NavMeshAgent.speed = 1;
        _isStunned = false;
    }

    private IEnumerator StunCoroutine(float duration)
    {
        _isStunned = true;
        _enemy.Animator.speed = 0;
        _enemy.NavMeshAgent.speed = 0;
        Debug.Log("스턴 시작");

        yield return new WaitForSeconds(duration);

        _enemy.Animator.speed = 1;
        _enemy.NavMeshAgent.speed = 1;
        _isStunned = false;
        _stunCoroutine = null;
        Debug.Log("스턴 종료");
    }
}
