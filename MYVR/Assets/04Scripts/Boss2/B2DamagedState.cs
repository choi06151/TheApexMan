using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2DamagedState : State<Boss2>
{
    public override void Enter(Boss2 enemy)
    {
        Debug.Log("DamagedState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;

        int random = Random.Range(0, 5);
        enemy.Animator.Play($"Damaged{random}", 0, 0);
    }

    public override void Execute(Boss2 enemy)
    {
        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.AvoidHandler.GetDamagedWhileDamagedState();
        }
    }

    public override void FixedExecute(Boss2 enemy)
    {
    }

    public override void Exit(Boss2 enemy)
    {
        enemy.DamageHandler.ResetIsDamaged();
    }
}
