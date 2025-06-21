using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StunedState : State<Enemy>
{
    public override void Enter(Enemy enemy)
    {
        Debug.Log("StunedState");
        enemy.StunHandler.StartStun(2f);
    }

    public override void Execute(Enemy enemy)
    {
        if (enemy.DamageHandler.IsDamaged)
        {
            int random = Random.Range(0, 8);
            enemy.Animator.Play($"Stun{random}",0, 1);
            enemy.DamageHandler.ResetIsDamaged();
        }

        if(!enemy.StunHandler.IsStunned)
        {
            enemy.ChangeState(EnemyState.AttackStance);
        }
    }

    public override void FixedExecute(Enemy enemy)
    {
    }

    public override void Exit(Enemy enemy)
    {
    }
}
