using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E6DamagedState : State<Enemy6>
{
    public override void Enter(Enemy6 enemy)
    {
        Debug.Log("DamagedState");

        enemy.DamageHandler.ResetIsDamaged();
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        int random = 0;
        enemy.Animator.SetFloat("damageIndex", random);
        enemy.Animator.SetTrigger("doDamage");
    }

    public override void Execute(Enemy6 enemy)
    {
        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.AvoidHandler.GetDamagedWhileDamagedState();
            if (enemy.AvoidHandler.IsAvoid)
                return;
            else
            {
                enemy.Animator.Play("DamageTree", 0, 0);
            }
        }
    }

    public override void FixedExecute(Enemy6 enemy)
    {
    }

    public override void Exit(Enemy6 enemy)
    {
        enemy.DamageHandler.ResetIsDamaged();
    }
}