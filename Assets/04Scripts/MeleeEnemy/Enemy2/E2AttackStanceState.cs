using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E2AttackStanceState : State<Enemy2>
{
    private float _attackStanceSpeed;
    private float _attackDistance;
    private float _attackStanceToWalkDistance;

    public E2AttackStanceState(float attackStanceSpeed, float attackDistance, float attackStanceToWalkDistance)
    {
        _attackStanceSpeed = attackStanceSpeed;
        _attackDistance = attackDistance;
        _attackStanceToWalkDistance = attackStanceToWalkDistance;
    }

    public override void Enter(Enemy2 enemy)
    {
        Debug.Log("AttackStanceState");
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updatePosition = true;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;

        enemy.SoundHandler.StopBGM();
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

        if (distance <= _attackDistance)
        {
            HandleWithinAttackRange(enemy);
        }
        else if (distance >= _attackStanceToWalkDistance)
        {
            enemy.ChangeState(Enemy2State.Walk);
        }
        else
        {
            HandleChase(enemy);
        }

        UpdateAnimation(enemy);
    }

    private void HandleWithinAttackRange(Enemy2 enemy)
    {
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0f;

        if (enemy.AttackTimeHandler.CanAttack)
        {
            enemy.ChangeState(Enemy2State.Attack);
            enemy.AttackTimeHandler.ResetAttackFlag();
        }
    }

    private void HandleChase(Enemy2 enemy)
    {
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    private void UpdateAnimation(Enemy2 enemy)
    {
        float velocity = enemy.NavMeshAgent.velocity.magnitude;
        enemy.Animator.SetFloat("moveSpeed", velocity);
    }

    public override void FixedExecute(Enemy2 enemy) { }

    public override void Exit(Enemy2 enemy) { }
}

