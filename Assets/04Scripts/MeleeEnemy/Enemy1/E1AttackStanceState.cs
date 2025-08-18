using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1AttackStanceState : State<Enemy1>
{
    private float _attackStanceSpeed;
    private float _attackDistance;
    private float _attackStanceToWalkDistance;

    public E1AttackStanceState(float attackStanceSpeed, float attackDistance, float attackStanceToWalkDistance)
    {
        _attackStanceSpeed = attackStanceSpeed;
        _attackDistance = attackDistance;
        _attackStanceToWalkDistance = attackStanceToWalkDistance;
    }

    public override void Enter(Enemy1 enemy)
    {
        Debug.Log("AttackStanceState");
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updatePosition = true;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;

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

        if (distance <= _attackDistance)
        {
            HandleWithinAttackRange(enemy);
        }
        else if (distance >= _attackStanceToWalkDistance)
        {
            enemy.ChangeState(Enemy1State.Walk);
        }
        else
        {
            HandleChase(enemy);
        }

        UpdateAnimation(enemy);
    }

    private void HandleWithinAttackRange(Enemy1 enemy)
    {
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0f;

        if (enemy.AttackTimeHandler.CanAttack)
        {
            enemy.ChangeState(Enemy1State.Attack);
            enemy.AttackTimeHandler.ResetAttackFlag();
        }
    }

    private void HandleChase(Enemy1 enemy)
    {
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    private void UpdateAnimation(Enemy1 enemy)
    {
        float velocity = enemy.NavMeshAgent.velocity.magnitude;
        enemy.Animator.SetFloat("moveSpeed", velocity);
    }

    public override void FixedExecute(Enemy1 enemy)
    {
    }

    public override void Exit(Enemy1 enemy)
    {
    }
}
