using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E2StunedState : State<Enemy2>
{
    private float _stunTime;

    public E2StunedState(float stunTime)
    {
        _stunTime = stunTime;
    }

    public override void Enter(Enemy2 enemy)
    {
        Debug.Log("StunedState");
        enemy.StunHandler.StartStun(_stunTime);
    }

    public override void Execute(Enemy2 enemy)
    {
        if (enemy.DamageHandler.IsDamaged)
        {
            int random = Random.Range(0, 8);
            enemy.Animator.Play($"Stun{random}",0, 1);
            enemy.DamageHandler.ResetIsDamaged();
        }

        if(!enemy.StunHandler.IsStunned)
        {
            enemy.ChangeState(Enemy2State.AttackStance);
        }
    }

    public override void FixedExecute(Enemy2 enemy)
    {
    }

    public override void Exit(Enemy2 enemy)
    {
    }
}
