using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1Phaze2AttackStanceState : State<Boss1>
{
    private float _attackStanceSpeed;
    private float _attackDistance;
    private float _attackStanceToWalkDistance;

    public B1Phaze2AttackStanceState(float attackStanceSpeed, float attackDistance, float attackStanceToWalkDistance)
    {
        _attackStanceSpeed = attackStanceSpeed;
        _attackDistance = attackDistance;
        _attackStanceToWalkDistance = attackStanceToWalkDistance;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("AttackStanceState");
        enemy.Animator.Play("Phaze2Movement", 0, 0f);
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;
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

        if (distance <= _attackDistance)
        {
            if(Random.value >= 0.5f)
            {
                enemy.ChangeState(Boss1State.Phaze2AlbowAttack);
            }
            else
            {
                enemy.ChangeState(Boss1State.Phaze2ComboAttack);
            }
            return;
        }
        else if (distance >= _attackStanceToWalkDistance)
        {
            enemy.ChangeState(Boss1State.Phaze2Walk);
            return;
        }

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;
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
