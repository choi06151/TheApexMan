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
        enemy.Animator.Play("Movement", 0, 0f);
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    public override void Execute(Enemy6 enemy)
    {
        if (enemy.Target == null) return;

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);


        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Enemy6State.Damaged);
        }

        if (distance <= _attackDistance)
        {
            if (enemy.AttackTimeHandler.CanAttack)
            {
                enemy.ChangeState(Enemy6State.Attack);
                enemy.AttackTimeHandler.ResetAttackFlag();
            }
            else
            {
                enemy.NavMeshAgent.isStopped = true;
                enemy.NavMeshAgent.speed = 0;
                enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
            }

            return;
        }
        else if (distance >= _attackStanceToWalkDistance)
        {
            enemy.ChangeState(Enemy6State.Walk);
            return;
        }

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;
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
