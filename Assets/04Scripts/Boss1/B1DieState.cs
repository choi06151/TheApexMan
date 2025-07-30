using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1DieState : State<Boss1>
{
    public override void Enter(Boss1 enemy)
    {
        Debug.Log("B1DieState");

        enemy.DamageHandler.ResetIsDamaged();
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        int random = Random.Range(0, 3);
        enemy.Animator.SetFloat("dieIndex", random);
        enemy.Animator.SetTrigger("doDie");

        enemy.GetComponent<CapsuleCollider>().enabled = false;
    }

    public override void Execute(Boss1 enemy)
    {
    }

    public override void FixedExecute(Boss1 enemy) { }

    public override void Exit(Boss1 enemy)
    {
        enemy.DamageHandler.ResetIsDamaged();
    }
}
