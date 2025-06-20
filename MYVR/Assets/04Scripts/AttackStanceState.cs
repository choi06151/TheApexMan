using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackStanceState : State<Enemy>
{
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

        if(!enemy.AvoidHandler.IsAvoid)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                enemy.ChangeState(EnemyState.Damaged);
            }
        }

        if (distance <= enemy.attackDistance)
        {
            if(enemy.AttackTimeHandler.CanAttack)
            {
                enemy.ChangeState(EnemyState.Attack);
                enemy.AttackTimeHandler.ResetAttackFlag();
            }

            enemy.NavMeshAgent.isStopped = true;
            enemy.NavMeshAgent.speed = 0;
            enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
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
