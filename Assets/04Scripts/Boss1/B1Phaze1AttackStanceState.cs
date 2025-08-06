using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1Phaze1AttackStanceState : State<Boss1>
{
    private float _attackStanceSpeed;
    private float _shootDistance;
    private float _attackStanceToWalkDistance;

    public B1Phaze1AttackStanceState(float attackStanceSpeed, float attackDistance, float attackStanceToWalkDistance)
    {
        _attackStanceSpeed = attackStanceSpeed;
        _shootDistance = attackDistance;
        _attackStanceToWalkDistance = attackStanceToWalkDistance;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("AttackStanceState1");
        enemy.SoundHandler.StopBGM();

        enemy.Animator.Play("Phaze1Movement", 0, 0f);
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updatePosition = true;
        enemy.NavMeshAgent.updateRotation = true;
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

        if (distance <= _shootDistance)
        {
            if(Random.value > 0.5f)
                enemy.ChangeState(Boss1State.Phaze1KneelShoot);
            else
                enemy.ChangeState(Boss1State.Phaze1StandShoot);
            return;
        }
        else if (distance >= _attackStanceToWalkDistance)
        {
            enemy.ChangeState(Boss1State.Phaze1Walk);
            return;
        }

        if(Input.GetKeyDown(KeyCode.H)) //표창 날아오는거 감지후 일정확률로 회피
        {
            enemy.ChangeState(Boss1State.Phaze1Roll);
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
