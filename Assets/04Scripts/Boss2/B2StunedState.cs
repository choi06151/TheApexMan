using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2StunedState : State<Boss2>
{
    private float _stunTime;
    private int _curStunIndex;

    public B2StunedState(float stunTime)
    {
        _stunTime = stunTime;
    }

    public override void Enter(Boss2 enemy)
    {
        Debug.Log("StunedState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.ResetPath();
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.StunHandler.StartStun(_stunTime);
    }

    public override void Execute(Boss2 enemy)
    {
        if (!enemy.StunHandler.IsStunned)
        {
            enemy.ChangeState(Boss2State.AttackStance);
            enemy.Animator.Play("Movement", 0, 0f);
            enemy.DamageHandler.ResetIsDamaged();
            return;
        }

        if (enemy.DamageHandler.IsDamaged)
        {
            _curStunIndex = (_curStunIndex + 1) % 3;
            enemy.Animator.Play($"Stun{_curStunIndex}", 0, 1f);
            enemy.DamageHandler.ResetIsDamaged();
            return;
        }
    }

    public override void FixedExecute(Boss2 enemy)
    {
    }

    public override void Exit(Boss2 enemy)
    {
        enemy.DamageHandler.ResetIsDamaged();
    }
}