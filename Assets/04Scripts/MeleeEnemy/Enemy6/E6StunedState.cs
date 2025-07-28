using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E6StunedState : State<Enemy6>
{
    private float _stunTime;
    private int _curStunIndex;

    public E6StunedState(float stunTime)
    {
        _stunTime = stunTime;
    }

    public override void Enter(Enemy6 enemy)
    {
        Debug.Log("StunedState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.StunHandler.StartStun(_stunTime);
    }

    public override void Execute(Enemy6 enemy)
    {
        if (!enemy.StunHandler.IsStunned)
        {
            enemy.ChangeState(Enemy6State.AttackStance);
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

    public override void FixedExecute(Enemy6 enemy)
    {
    }

    public override void Exit(Enemy6 enemy)
    {
        enemy.DamageHandler.ResetIsDamaged();
    }
}
