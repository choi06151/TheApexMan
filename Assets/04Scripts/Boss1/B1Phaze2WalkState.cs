using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1Phaze2WalkState : State<Boss1>
{
    private float _walkSpeed;
    private float _moveToAttackStanceDistance;

    public B1Phaze2WalkState(float walkSpeed, float moveToAttackStanceDistance)
    {
        _walkSpeed = walkSpeed;
        _moveToAttackStanceDistance = moveToAttackStanceDistance;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("WalkState2");
        enemy.SoundHandler.Phaze2MoveBGM();

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _walkSpeed;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    public override void Execute(Boss1 enemy)
    {
        if (enemy.Target == null) return;

        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Boss1State.Damaged);
            return;
        }

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if (distance <= _moveToAttackStanceDistance)
        {
            enemy.ChangeState(Boss1State.Phaze2AttackStance);
            return;
        }

        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
        enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
    }

    public override void FixedExecute(Boss1 enemy)
    {
    }

    public override void Exit(Boss1 enemy)
    {
    }
}
