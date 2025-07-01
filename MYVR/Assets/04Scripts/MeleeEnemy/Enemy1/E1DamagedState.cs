using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1DamagedState : State<Enemy1>
{
    public override void Enter(Enemy1 enemy)
    {
        Debug.Log("DamagedState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;

        int random = Random.Range(0, 5);
        enemy.Animator.Play($"Damaged{random}", 0, 0);
    }

    public override void Execute(Enemy1 enemy)
    {
        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.AvoidHandler.GetDamagedWhileDamagedState();
        }
    }

    public override void FixedExecute(Enemy1 enemy)
    {
    }

    public override void Exit(Enemy1 enemy)
    {
        enemy.DamageHandler.ResetIsDamaged();
    }
}
