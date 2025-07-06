using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1Phaze1RollState : State<Boss1>
{
    private float _elapsedTime;
    private const float _rollDuration = 4f;

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("B1RollState");

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.updatePosition = false;
        enemy.NavMeshAgent.speed = 0f;

        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.Animator.applyRootMotion = true;

        Vector3 toPlayer = (enemy.Target.transform.position - enemy.transform.position).normalized;
        toPlayer.y = 0f;
        if (toPlayer == Vector3.zero) toPlayer = enemy.transform.forward;

        float angle = Random.Range(120f, 240f);
        Quaternion rot = Quaternion.AngleAxis(angle, Vector3.up);
        Vector3 randomDir = rot * toPlayer;

        enemy.transform.rotation = Quaternion.LookRotation(randomDir);

        enemy.Animator.SetTrigger("doRoll");

        _elapsedTime = 0f;
    }

    public override void Execute(Boss1 enemy)
    {
        _elapsedTime += Time.deltaTime;

        if (_elapsedTime >= _rollDuration)
        {
            enemy.ChangeState(Boss1State.Phaze1AttackStance);
        }
    }

    public override void FixedExecute(Boss1 enemy) { }

    public override void Exit(Boss1 enemy)
    {
        enemy.NavMeshAgent.Warp(enemy.transform.position);
        enemy.Animator.applyRootMotion = false;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.updatePosition = true;
    }
}
