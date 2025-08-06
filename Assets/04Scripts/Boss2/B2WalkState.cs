using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2WalkState : State<Boss2>
{
    private float _walkSpeed = 1f;
    private float _moveToAttackStanceDistance = 7f;
    private float _minCircleDistance = 4f;
    private float _maxCircleDistance = 7f;
    private float _changeTime = 3f;

    private Vector3 _currentDestination;
    private float _curTime = 0f;

    public B2WalkState(float walkSpeed, float moveToAttackStanceDistance, float minCircleDistance, float maxCircleDistance, float changeTime)
    {
        _walkSpeed = walkSpeed;
        _moveToAttackStanceDistance = moveToAttackStanceDistance;
        _minCircleDistance = minCircleDistance;
        _maxCircleDistance = maxCircleDistance;
        _changeTime = changeTime;
    }

    public override void Enter(Boss2 enemy)
    {
        Debug.Log("WalkState");
        enemy.SoundHandler.MoveBGM();

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.ResetPath();
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.NavMeshAgent.updatePosition = true;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.speed = _walkSpeed;

        _curTime = 0f;

        SetRandomDestinationAroundTarget(enemy);
    }

    public override void Execute(Boss2 enemy)
    {
        if (enemy.Target == null) return;

        float distanceToPlayer = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Boss2State.Damaged);
            return;
        }

        if (distanceToPlayer <= _moveToAttackStanceDistance)
        {
            enemy.ChangeState(Boss2State.AttackStance);
            return;
        }

        _curTime += Time.deltaTime;
        if (_curTime >= _changeTime || ReachedDestination(enemy))
        {
            SetRandomDestinationAroundTarget(enemy);
            _curTime = 0f;
        }

        enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);

        Vector3 lookDirection = enemy.Target.transform.position - enemy.transform.position;
        lookDirection.y = 0;
        if (lookDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }

    public override void FixedExecute(Boss2 enemy) { }

    public override void Exit(Boss2 enemy) { }

    private void SetRandomDestinationAroundTarget(Boss2 enemy)
    {
        if (enemy.Target == null) return;

        Vector2 randomDir = Random.insideUnitCircle.normalized;
        float randomDistance = Random.Range(_minCircleDistance, _maxCircleDistance);

        Vector3 offset = new Vector3(randomDir.x, 0, randomDir.y) * randomDistance;
        _currentDestination = enemy.Target.transform.position + offset;

        enemy.NavMeshAgent.SetDestination(_currentDestination);
    }

    private bool ReachedDestination(Boss2 enemy)
    {
        if (!enemy.NavMeshAgent.pathPending &&
            enemy.NavMeshAgent.remainingDistance <= enemy.NavMeshAgent.stoppingDistance &&
            !enemy.NavMeshAgent.hasPath)
        {
            return true;
        }
        return false;
    }
}

