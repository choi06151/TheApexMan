using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class WalkState : State<Enemy>
{
    public override void Enter(Enemy enemy)
    {
        Debug.Log("WalkState");
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = 3;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    public override void Execute(Enemy enemy)
    {
        if (enemy.Target == null) return;

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if (distance <= enemy.moveToAttackStanceDistance)
        {
            enemy.ChangeState(EnemyState.AttackStance);
            return;
        }
        else if (Input.GetKeyDown(KeyCode.R))
        {
            enemy.ChangeState(EnemyState.Damaged);
        }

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
