using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1StunedState : State<Enemy1>
{
    private float _stunTime;

    public E1StunedState(float stunTime)
    {
        _stunTime = stunTime;
    }

    public override void Enter(Enemy1 enemy)
    {
        Debug.Log("StunedState");
        enemy.StunHandler.StartStun(_stunTime);
    }

    public override void Execute(Enemy1 enemy)
    {
        if (enemy.DamageHandler.IsDamaged)
        {
            int random = Random.Range(0, 8);
            enemy.Animator.Play($"Stun{random}",0, 1);
            enemy.DamageHandler.ResetIsDamaged();
        }

        if(!enemy.StunHandler.IsStunned)
        {
            enemy.ChangeState(Enemy1State.AttackStance);
        }
    }

    public override void FixedExecute(Enemy1 enemy)
    {
    }

    public override void Exit(Enemy1 enemy)
    {
    }
}
