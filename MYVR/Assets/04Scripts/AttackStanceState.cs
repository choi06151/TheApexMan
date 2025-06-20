using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackStanceState : State<Enemy>
{
    private float _waitTime;
    private float _curWaitTime;

    public override void Enter(Enemy enemy)
    {
        Debug.Log("AttackStanceState");
        enemy.Animator.Play("Movement", 0, 0f);
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = 1;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    public override void Execute(Enemy enemy)
    {
        if (enemy.Target == null) return;

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if(!enemy.IsAvoid)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                enemy.ChangeState(EnemyState.Damaged);
            }
        }

        if (distance <= enemy.attackDistance)
        {
            if (_curWaitTime > _waitTime)
            {
                enemy.ChangeState(EnemyState.Attack);
                _waitTime = Random.Range(2f, 4f);
                _curWaitTime = 0f;
                return;
            }

            enemy.NavMeshAgent.isStopped = true;
            enemy.NavMeshAgent.speed = 0;
            enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);

            _curWaitTime += Time.deltaTime;
            return;
        }
        else if (distance >= enemy.AttackStanceToMoveDistance)
        {
            enemy.ChangeState(EnemyState.Walk);
            return;
        }

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = 1;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
        enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
    }

    public override void FixedExecute(Enemy enemy)
    {
    }

    public override void Exit(Enemy enemy)
    {
    }
}
