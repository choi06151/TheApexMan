using System.Collections;
using System.Collections.Generic;
using System.Net;
using Unity.VisualScripting;
using UnityEngine;

public class E3AttackState : State<Enemy3>
{
    private float _curTime;
    private float _maxTime = 2f;

    private Vector3 _midPoint;
    private Vector3 _direction;
    private float _distance;

    public override void Enter(Enemy3 enemy)
    {
        Debug.Log("AttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        _curTime = 0f;

        Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
        dir.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(dir);

        Vector3 from = enemy.transform.position;

        Vector3 to = enemy.Target.transform.position;
        to.y -= 0.1f;

        _midPoint = (from + to) * 0.5f;

        _direction = (to - from).normalized;
        _distance = Vector3.Distance(from, to);

        ParingMaker.instance.SpawnBulletParing(1f, enemy.gameObject, _midPoint, _distance, _direction);
    }

    public override void Execute(Enemy3 enemy)
    {
        if(_curTime > _maxTime)
        {
            enemy.ShootHandler.SpawnBullet(1f, _midPoint, _distance, _direction);
            Debug.Log("shoot");
            enemy.ChangeState(Enemy3State.AttackStance);
            _curTime = -999;
        }
        else
        {
            _curTime += Time.deltaTime;
        }
    }

    public override void FixedExecute(Enemy3 enemy)
    {
    }

    public override void Exit(Enemy3 enemy)
    {
    }
}
