using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2BlockState : State<Boss2>
{
    public override void Enter(Boss2 enemy)
    {
        Debug.Log("B2BlockState");

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        enemy.Animator.SetTrigger("doBlock");
    }

    public override void Execute(Boss2 enemy)
    {
    }

    public override void FixedExecute(Boss2 enemy) { }

    public override void Exit(Boss2 enemy)
    {
    }
}

