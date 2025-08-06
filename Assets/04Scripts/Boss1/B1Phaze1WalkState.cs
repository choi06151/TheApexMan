using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class B1Phaze1WalkState : State<Boss1>
{
    private float _walkSpeed;
    private float _moveToAttackStanceDistance;

    public B1Phaze1WalkState(float walkSpeed, float moveToAttackStanceDistance)
    {
        _walkSpeed = walkSpeed;
        _moveToAttackStanceDistance = moveToAttackStanceDistance;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("WalkState1");
        enemy.SoundHandler.Phaze1MoveBGM();

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updatePosition = true;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.speed = _walkSpeed;
    }

    public override void Execute(Boss1 enemy)
    {
        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Boss1State.Damaged);
            return;
        }

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if (distance <= _moveToAttackStanceDistance)
        {
            enemy.ChangeState(Boss1State.Phaze1AttackStance);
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
