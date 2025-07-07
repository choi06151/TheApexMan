using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2AttackStanceState : State<Boss2>
{
    private float _attackStanceSpeed = 1;
    private float _attackDistance = 6f;
    private float _attackStanceToWalkDistance = 8f;

    public B2AttackStanceState()
    {
    }

    public override void Enter(Boss2 enemy)
    {
        Debug.Log("AttackStanceState");
        enemy.Animator.Play("Movement", 0, 0f);
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    public override void Execute(Boss2 enemy)
    {
        if (enemy.Target == null) return;

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if (distance <= _attackDistance)
        {
            enemy.ChangeState(Boss2State.Attack);
            return;
        }
        else if (distance >= _attackStanceToWalkDistance)
        {
            enemy.ChangeState(Boss2State.Walk);
            return;
        }

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
        enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
    }

    public override void FixedExecute(Boss2 enemy)
    {
    }

    public override void Exit(Boss2 enemy)
    {
    }
}
