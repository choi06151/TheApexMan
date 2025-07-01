using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class E6WalkState : State<Enemy6>
{
    private float _walkSpeed;
    private float _moveToAttackStanceDistance;

    public E6WalkState(float walkSpeed, float moveToAttackStanceDistance)
    {
        _walkSpeed = walkSpeed;
        _moveToAttackStanceDistance = moveToAttackStanceDistance;
    }

    public override void Enter(Enemy6 enemy)
    {
        Debug.Log("WalkState");
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _walkSpeed;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    public override void Execute(Enemy6 enemy)
    {
        if (enemy.Target == null) return;

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if (distance <= _moveToAttackStanceDistance)
        {
            enemy.ChangeState(Enemy6State.AttackStance);
            return;
        }
        else if (enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Enemy6State.Damaged);
        }

        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
        enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
    }

    public override void FixedExecute(Enemy6 enemy)
    {
    }

    public override void Exit(Enemy6 enemy)
    {
    }
}
