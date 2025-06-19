using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvoidAttackState : State<Enemy>
{
    private float _curTime;
    private float _maxTime = 0.5f;

    public override void Enter(Enemy enemy)
    {
        Debug.Log("AvoidAttackState");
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

        if (_curTime > _maxTime)
        {
            int random = Random.Range(0, 2);
            enemy.Animator.Play($"Attack{random}", 0, 0);
            _curTime = -10f;
        }
    }

    public override void FixedExecute(Enemy enemy)
    {
    }

    public override void Exit(Enemy enemy)
    {
    }
}
