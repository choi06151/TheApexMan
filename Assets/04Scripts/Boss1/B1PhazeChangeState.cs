using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1PhazeChangeState : State<Boss1>
{
    private float _curTime;
    private const float _changeDelay = 1.8f;

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("B1PhazeChangeState");
        enemy.SoundHandler.StopBGM();

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        enemy.SetBossPhaze(Boss1Phaze.PhazeChanging);
        enemy.Animator.SetTrigger("doPutRifle");
        _curTime = 0f;
    }

    public override void Execute(Boss1 enemy)
    {
        _curTime += Time.deltaTime;

        if (_curTime >= _changeDelay)
        {
            enemy.ChangeState(Boss1State.Phaze2JumpAttack);
        }
    }

    public override void FixedExecute(Boss1 enemy) { }

    public override void Exit(Boss1 enemy)
    {
        enemy.SetBossPhaze(Boss1Phaze.Phaze2);
        enemy.DamageHandler.ResetIsDamaged();
    }
}
