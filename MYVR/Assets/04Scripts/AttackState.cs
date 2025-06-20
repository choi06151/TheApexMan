using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackState : State<Enemy>
{
    private float _curTime;
    private float _maxTime = 0.5f;

    private int _maxAvoidCount;
    private int _curAvoidCount;

    public override void Enter(Enemy enemy)
    {
        Debug.Log("AttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        _curTime = 0f;

        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);

        ParingMaker.instance.SpawnSwordParing(0.5f, enemy.gameObject);
    }

    public override void Execute(Enemy enemy)
    {
        _curTime += Time.deltaTime;

        if(_curTime>_maxTime)
        {            
            int random = Random.Range(0, 2);
            enemy.Animator.Play($"Attack{random}", 0, 0);
            _curTime = -10f;
        }

        if(Input.GetKeyDown(KeyCode.T))
        {
            enemy.ChangeState(EnemyState.Stuned);
        }

        if(!enemy.IsAvoid)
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
                    //enemy.ChangeState(EnemyState.AvoidAttack);
                    enemy.IsAvoid = true;
                    _maxAvoidCount = Random.Range(2, 4);
                    _curAvoidCount = 0;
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
