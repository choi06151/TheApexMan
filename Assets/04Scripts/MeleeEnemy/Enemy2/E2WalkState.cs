using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class E2WalkState : State<Enemy2>
{
    private float _walkSpeed;
    private float _moveToAttackStanceDistance;

    public E2WalkState(float walkSpeed, float moveToAttackStanceDistance)
    {
        _walkSpeed = walkSpeed;
        _moveToAttackStanceDistance = moveToAttackStanceDistance;
    }

    public override void Enter(Enemy2 enemy)
    {
        Debug.Log("WalkState");
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updatePosition = true;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.speed = _walkSpeed;
        enemy.SoundHandler.MoveBGM();
    }

    public override void Execute(Enemy2 enemy)
    {
        if (enemy.Target == null) return;

        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Enemy2State.Damaged);
            return;
        }

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if (distance <= _moveToAttackStanceDistance)
        {
            enemy.ChangeState(Enemy2State.AttackStance);
            return;
        }

        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
        enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
    }

    public override void FixedExecute(Enemy2 enemy)
    {
    }

    public override void Exit(Enemy2 enemy)
    {
    } 
}
