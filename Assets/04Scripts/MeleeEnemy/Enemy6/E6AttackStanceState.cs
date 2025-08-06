using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E6AttackStanceState : State<Enemy6>
{
    private float _attackStanceSpeed;
    private float _attackDistance;
    private float _attackStanceToWalkDistance;

    public E6AttackStanceState(float attackStanceSpeed, float attackDistance, float attackStanceToWalkDistance)
    {
        _attackStanceSpeed = attackStanceSpeed;
        _attackDistance = attackDistance;
        _attackStanceToWalkDistance = attackStanceToWalkDistance;
    }

    public override void Enter(Enemy6 enemy)
    {
        Debug.Log("AttackStanceState");
        enemy.SoundHandler.StopBGM();

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updatePosition = true;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;
    }

    public override void Execute(Enemy6 enemy)
    {
        if (enemy.Target == null) return;
        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Enemy6State.Damaged);
            return;
        }

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if (distance <= _attackDistance)
        {
            HandleWithinAttackRange(enemy);
        }
        else if (distance >= _attackStanceToWalkDistance)
        {
            enemy.ChangeState(Enemy6State.Walk);
        }
        else
        {
            HandleChase(enemy);
        }

        UpdateAnimation(enemy);
    }
    private void HandleWithinAttackRange(Enemy6 enemy)
    {
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0f;

        if (enemy.AttackTimeHandler.CanAttack)
        {
            enemy.ChangeState(Enemy6State.Attack);
            enemy.AttackTimeHandler.ResetAttackFlag();
        }
    }

    private void HandleChase(Enemy6 enemy)
    {
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    private void UpdateAnimation(Enemy6 enemy)
    {
        float velocity = enemy.NavMeshAgent.velocity.magnitude;
        enemy.Animator.SetFloat("moveSpeed", velocity);
    }
    public override void FixedExecute(Enemy6 enemy)
    {
    }

    public override void Exit(Enemy6 enemy)
    {
    }
}
