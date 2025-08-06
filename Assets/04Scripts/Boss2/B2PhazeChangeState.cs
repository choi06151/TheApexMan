using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2PhazeChangeState : State<Boss2>
{
    private float _curTime;
    private float _changeDelay = 3f;

    public B2PhazeChangeState(float changeDelay)
    {
        _changeDelay = changeDelay;
    }

    public override void Enter(Boss2 enemy)
    {
        Debug.Log("B2PhazeChange");
        enemy.SoundHandler.StopBGM();

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.ResetPath();
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        enemy.Animator.SetTrigger("doPhazeChange");
        _curTime = 0f;
    }

    public override void Execute(Boss2 enemy)
    {
        _curTime += Time.deltaTime;

        if (_curTime >= _changeDelay)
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
