using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2DamagedState : State<Boss2>
{
    public override void Enter(Boss2 enemy)
    {
        Debug.Log("DamagedState");

        enemy.DamageHandler.ResetIsDamaged();
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.ResetPath();
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        int random = 0;
        enemy.Animator.SetFloat("damageIndex", random); 
        enemy.Animator.SetTrigger("doDamage");      
    }

    public override void Execute(Boss2 enemy)
    {
        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.AvoidHandler.GetDamagedWhileDamagedState();
        }
    }

    public override void FixedExecute(Boss2 enemy) { }

    public override void Exit(Boss2 enemy)
    {
        enemy.DamageHandler.ResetIsDamaged();
    }
}
