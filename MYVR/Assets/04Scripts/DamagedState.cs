using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagedState : State<Enemy>
{
    private int _maxAvoidCount;
    private int _curAvoidCount;
    public override void Enter(Enemy enemy)
    {
        Debug.Log("DamagedState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;

        int random = Random.Range(0, 5);
        enemy.Animator.Play($"Damaged{random}", 0, 0);
        //enemy.Animator.SetInteger("damagedIndex", index);
        //enemy.Animator.SetTrigger("doDamaged");
    }

    public override void Execute(Enemy enemy)
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (_curAvoidCount < _maxAvoidCount)
            {
                enemy.ChangeState(EnemyState.Damaged);
                _curAvoidCount++;
                return;
            }
            else
            {
                _maxAvoidCount = Random.Range(2, 8);
                _curAvoidCount=0;
                float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

                if (distance <= enemy.attackDistance)
                {
                    enemy.ChangeState(EnemyState.AvoidAttack);
                    return;
                }
            }
        }
    }

    public override void FixedExecute(Enemy enemy)
    {
    }

    public override void Exit(Enemy enemy)
    {
    }
}
