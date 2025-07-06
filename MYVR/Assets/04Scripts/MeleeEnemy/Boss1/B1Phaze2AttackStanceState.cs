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
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    public override void Execute(Boss1 enemy)
    {
        if (enemy.Target == null) return;

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);


        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Boss1State.Phaze2Damaged);
        }

        if (distance <= _attackDistance)
        {
            enemy.ChangeState(Boss1State.Phaze2AlbowAttack);
            //if (enemy.AttackTimeHandler.CanAttack)
            //{
            //    enemy.ChangeState(Boss1State.Phaze2AlbowAttack);
            //    enemy.AttackTimeHandler.ResetAttackFlag();
            //}
            //else
            //{
            //    enemy.NavMeshAgent.isStopped = true;
            //    enemy.NavMeshAgent.speed = 0;
            //    enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
            //}

            return;
        }
        else if (distance >= _attackStanceToWalkDistance)
        {
            enemy.ChangeState(Boss1State.Phaze1Walk);
            return;
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            enemy.ChangeState(Boss1State.Phaze1Roll);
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
