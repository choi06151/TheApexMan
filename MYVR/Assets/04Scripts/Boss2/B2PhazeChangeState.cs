using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2PhazeChangeState : State<Boss2>
{
    private float _elapsedTime;
    private const float _changeDelay = 3f;

    public override void Enter(Boss2 enemy)
    {
        Debug.Log("B2PhazeChange");

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        enemy.Animator.SetTrigger("doPhazeChange");
        _elapsedTime = 0f;
    }

    public override void Execute(Boss2 enemy)
    {
        _elapsedTime += Time.deltaTime;

        if (_elapsedTime >= _changeDelay)
        {
            enemy.ChangeState(Boss2State.AttackStance);
            return;
        }
    }

    public override void FixedExecute(Boss2 enemy) { }

    public override void Exit(Boss2 enemy)
    {
        enemy.DamageHandler.ResetIsDamaged();
    }
}
