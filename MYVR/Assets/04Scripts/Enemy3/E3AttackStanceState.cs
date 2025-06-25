using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E3AttackStanceState : State<Enemy3>
{
    public override void Enter(Enemy3 enemy)
    {
        Debug.Log("AttackStanceState");
        //enemy.Animator.Play("Movement", 0, 0f);
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = 1;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    public override void Execute(Enemy3 enemy)
    {
        if (enemy.Target == null) return;

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);


        //if (enemy.DamageHandler.IsDamaged)
        //{
        //    enemy.ChangeState(Enemy1State.Damaged);
        //}

        if (distance <= enemy.attackDistance)
        {
            //if (enemy.AttackTimeHandler.CanAttack)
            //{
            //    enemy.ChangeState(Enemy1State.Attack);
            //    enemy.AttackTimeHandler.ResetAttackFlag();
            //}

            enemy.NavMeshAgent.isStopped = true;
            enemy.NavMeshAgent.speed = 0;
            //enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
            return;
        }

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = 1;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
        //enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
    }

    public override void FixedExecute(Enemy3 enemy)
    {
    }

    public override void Exit(Enemy3 enemy)
    {
    }
}

