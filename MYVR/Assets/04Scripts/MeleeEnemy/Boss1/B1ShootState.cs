using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class B1ShootState : State<Boss1>
{
    private float _maxTime;
    private float _parringExistTime;

    private Vector3 _midPoint;
    private Vector3 _direction;
    private float _distance;

    private float _curTime;
    private float _curParringTime;

    private bool _hasShot;
    private bool _hasSpawnedParing; 

    public B1ShootState(float maxTime, float parringExistTime)
    {
        _maxTime = maxTime;
        _parringExistTime = parringExistTime;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("AttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        _curTime = 0f;
        _curParringTime = 0f;
        _hasShot = false;
        _hasSpawnedParing = false;

        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);

        enemy.Animator.Play("FireReady", 0, 0);
    }

    public override void Execute(Boss1 enemy)
    {
        _curTime += Time.deltaTime;

        if (!_hasShot && _curTime > _maxTime)
        {
            Vector3 from = enemy.RifleShootPos.position;
            Vector3 to = enemy.Target.transform.position + new Vector3(0,0.6f,0);
            to.y -= 0.1f;

            _midPoint = Vector3.Lerp(from, to, 0.5f);
            _direction = (to - from).normalized;
            _distance = Vector3.Distance(from, to);

            ParingMaker.instance.SpawnBulletParing(_parringExistTime, enemy.gameObject, _midPoint, _distance, _direction);

            _hasShot = true;
        }

        if (_hasShot)
        {
            _curParringTime += Time.deltaTime;

            if (!_hasSpawnedParing && _curParringTime > _parringExistTime)
            {
                enemy.ShootHandler.SpawnBullet(0.1f, _midPoint, _distance, _direction);

                _hasSpawnedParing = true;
            }
        }

        if (enemy.StunHandler.IsStunned)
            enemy.ChangeState(Boss1State.Stuned);

        if (enemy.DamageHandler.IsDamaged)
            enemy.AvoidHandler.GetDamagedWhileAttackState();
    }


    public override void FixedExecute(Boss1 obj) { }

    public override void Exit(Boss1 enemy)
    {
        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }
}
