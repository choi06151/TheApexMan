using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E6StunedState : State<Enemy6>
{
    private float _stunTime;

    public E6StunedState(float stunTime)
    {
        _stunTime = stunTime;
    }

    public override void Enter(Enemy6 enemy)
    {
        Debug.Log("StunedState");
        enemy.StunHandler.StartStun(_stunTime);
    }

    public override void Execute(Enemy6 enemy)
    {
        if (enemy.DamageHandler.IsDamaged)
        {
            int random = Random.Range(0, 8);
            enemy.Animator.Play($"Stun{random}", 0, 1);
            enemy.DamageHandler.ResetIsDamaged();
        }

        if (!enemy.StunHandler.IsStunned)
        {
            enemy.ChangeState(Enemy6State.AttackStance);
        }
    }

    public override void FixedExecute(Enemy6 enemy)
    {
    }

    public override void Exit(Enemy6 enemy)
    {
    }
}
