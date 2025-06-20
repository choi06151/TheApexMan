using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagedState : State<Enemy>
{
    public override void Enter(Enemy enemy)
    {
        Debug.Log("DamagedState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;

        int random = Random.Range(0, 5);
        enemy.Animator.Play($"Damaged{random}", 0, 0);
    }

    public override void Execute(Enemy enemy)
    {
        if (!enemy.AvoidHandler.IsAvoid)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                enemy.AvoidHandler.GetDamagedWhileDamagedState();
            }
        }
    }

    public override void FixedExecute(Enemy enemy)
    {
    }

    public override void Exit(Enemy enemy)
    {
    }
}
