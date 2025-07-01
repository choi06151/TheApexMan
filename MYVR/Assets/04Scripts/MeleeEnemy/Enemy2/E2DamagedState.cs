using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E2DamagedState : State<Enemy2>
{
    public override void Enter(Enemy2 enemy)
    {
        Debug.Log("DamagedState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;

        int random = Random.Range(0, 5);
        enemy.Animator.Play($"Damaged{random}", 0, 0);
    }

    public override void Execute(Enemy2 enemy)
    {
        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.AvoidHandler.GetDamagedWhileDamagedState();
        }
    }

    public override void FixedExecute(Enemy2 enemy)
    {
    }

    public override void Exit(Enemy2 enemy)
    {
        enemy.DamageHandler.ResetIsDamaged();
    }
}
