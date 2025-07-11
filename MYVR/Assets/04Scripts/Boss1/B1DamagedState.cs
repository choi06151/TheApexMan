using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1DamagedState : State<Boss1>
{
    public override void Enter(Boss1 enemy)
    {
        Debug.Log("DamagedState");
        enemy.DamageHandler.ResetIsDamaged();
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        int random = 0;
        enemy.Animator.SetFloat("damageIndex", random);

        if (enemy.Boss1Phaze == Boss1Phaze.Phaze1)
            enemy.Animator.SetTrigger("doPhaze1Damage");
        else if (enemy.Boss1Phaze == Boss1Phaze.Phaze2)
            enemy.Animator.SetTrigger("doPhaze2Damage");
    }

    public override void Execute(Boss1 enemy)
    {
        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.AvoidHandler.GetDamagedWhileDamagedState();
        }
    }

    public override void FixedExecute(Boss1 enemy)
    {
    }

    public override void Exit(Boss1 enemy)
    {
        enemy.DamageHandler.ResetIsDamaged();
    }
}