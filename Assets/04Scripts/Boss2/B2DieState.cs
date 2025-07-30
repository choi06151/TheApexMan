using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2DieState : State<Boss2>
{
    public override void Enter(Boss2 enemy)
    {
        Debug.Log("B2DieState");

        enemy.DamageHandler.ResetIsDamaged();
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.ResetPath();
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        int random = Random.Range(0,3);
        enemy.Animator.SetFloat("dieIndex", random);
        enemy.Animator.SetTrigger("doDie");

        enemy.GetComponent<CapsuleCollider>().enabled = false;
    }

    public override void Execute(Boss2 enemy)
    {
    }

    public override void FixedExecute(Boss2 enemy) { }

    public override void Exit(Boss2 enemy)
    {
        enemy.DamageHandler.ResetIsDamaged();
    }
}
