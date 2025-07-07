using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1Phaze2DamagedState : State<Boss1>
{
    public override void Enter(Boss1 enemy)
    {
        Debug.Log("DamagedState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;

        int random = Random.Range(0, 5);
        enemy.Animator.Play($"Phaze2Damaged{random}", 0, 0);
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