using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1PhazeChangeState : State<Boss1>
{
    private float _elapsedTime;
    private const float _changeDelay = 3.29f;

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("B1PhazeChangeState");

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.updateRotation = false;
        enemy.NavMeshAgent.updatePosition = false;
        enemy.NavMeshAgent.speed = 0f;

        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.Animator.applyRootMotion = true;

        enemy.Animator.SetTrigger("doPutRifle");
        _elapsedTime = 0f;
    }

    public override void Execute(Boss1 enemy)
    {
        _elapsedTime += Time.deltaTime;

        if (_elapsedTime >= _changeDelay)
        {
            enemy.ChangeState(Boss1State.Phaze2JumpAttack);
        }
    }

    public override void FixedExecute(Boss1 enemy) { }

    public override void Exit(Boss1 enemy)
    {
        enemy.NavMeshAgent.Warp(enemy.transform.position);
        enemy.Animator.applyRootMotion = false;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.updatePosition = true;

        enemy.AvoidHandler.ResetIsAvoid();
        enemy.DamageHandler.ResetIsDamaged();
    }
}
