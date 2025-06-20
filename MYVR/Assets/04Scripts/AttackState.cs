using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackState : State<Enemy>
{
    private float _curTime;
    private float _maxTime = 0.5f;

    int randomAttackIndex;

    public override void Enter(Enemy enemy)
    {
        Debug.Log("AttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        _curTime = 0f;

        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);

        randomAttackIndex = Random.Range(0, 2);
        float rot = 0;
        switch(randomAttackIndex)
        {
            case 0:
                rot = 15f;
                break;
            case 1:
                rot = -40f;
                break;
        }
        ParingMaker.instance.SpawnSwordParing(0.5f, enemy.gameObject, rot);
    }

    public override void Execute(Enemy enemy)
    {
        _curTime += Time.deltaTime;

        if(_curTime>_maxTime)
        {            
            enemy.Animator.Play($"Attack{randomAttackIndex}", 0, 0);
            _curTime = -10f;
        }

        if(Input.GetKeyDown(KeyCode.T))
        {
            enemy.ChangeState(EnemyState.Stuned);
        }


        if (!enemy.AvoidHandler.IsAvoid)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                enemy.AvoidHandler.GetDamagedWhileAttackState();
            }
        }
    }

    public override void FixedExecute(Enemy enemy)
    {
    }

    public override void Exit(Enemy enemy)
    {
        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
        }
    }
}
