using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E2StunedState : State<Enemy2>
{
    private float _stunTime;
    private int _curStunIndex;

    public E2StunedState(float stunTime)
    {
        _stunTime = stunTime;
    }

    public override void Enter(Enemy2 enemy)
    {
        Debug.Log("StunedState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.StunHandler.StartStun(_stunTime);
    }

    public override void Execute(Enemy2 enemy)
    {
        if (!enemy.StunHandler.IsStunned)
        {
            enemy.ChangeState(Enemy2State.AttackStance);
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

    public override void FixedExecute(Enemy2 enemy)
    {
    }

    public override void Exit(Enemy2 enemy)
    {
        enemy.DamageHandler.ResetIsDamaged();
    }
}
