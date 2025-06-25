using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class E1WalkState : State<Enemy1>
{
    public override void Enter(Enemy1 enemy)
    {
        Debug.Log("WalkState");
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = 3;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    public override void Execute(Enemy1 enemy)
    {
        if (enemy.Target == null) return;

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if (distance <= enemy.moveToAttackStanceDistance)
        {
            enemy.ChangeState(Enemy1State.AttackStance);
            return;
        }
        else if (Input.GetKeyDown(KeyCode.R))
        {
            enemy.ChangeState(Enemy1State.Damaged);
        }

        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
        enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
    }

    public override void FixedExecute(Enemy1 enemy)
    {
    }

    public override void Exit(Enemy1 enemy)
    {
    } 
}
