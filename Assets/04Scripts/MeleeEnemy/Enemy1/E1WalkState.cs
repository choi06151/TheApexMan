using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class E1WalkState : State<Enemy1>
{
    private float _walkSpeed;
    private float _moveToAttackStanceDistance;

    public E1WalkState(float walkSpeed, float moveToAttackStanceDistance)
    {
        _walkSpeed = walkSpeed;
        _moveToAttackStanceDistance = moveToAttackStanceDistance;
    }

    public override void Enter(Enemy1 enemy)
    {
        Debug.Log("WalkState");
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updatePosition = true;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.speed = _walkSpeed;

        SoundController.Instance.PlayBGMOn(enemy.BGM, $"E1Walk");
    }

    public override void Execute(Enemy1 enemy)
    {
        if (enemy.Target == null) return;

        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Enemy1State.Damaged);
            return;
        }

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if (distance <= _moveToAttackStanceDistance)
        {
            enemy.ChangeState(Enemy1State.AttackStance);
            return;
        }

        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
        enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
    }

    public override void FixedExecute(Enemy1 enemy)
    {
    }

    public override void Exit(Enemy1 enemy)
    {
    } 
}
