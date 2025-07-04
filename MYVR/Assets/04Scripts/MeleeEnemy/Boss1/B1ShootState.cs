using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1ShootState : State<Boss1>
{
    private float _shootDelay = 0.433f;         // 패링 및 Shoot 애니메이션 시작 시간
    private float _bulletDelay = 0.633f;        // 총알 생성 시간
    private int _maxRepeatCount = 3;            // 반복 횟수

    private float _curTime;
    private float _curParringTime;

    private bool _hasShot;
    private bool _hasSpawnedBullet;

    private Vector3 _midPoint;
    private Vector3 _direction;
    private float _distance;

    private int _repeatCounter;

    public B1ShootState(float maxTime, float parringExistTime)
    {
        //_maxTime = maxTime;
        //_parringExistTime = parringExistTime;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("ShootState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        _curTime = 0f;
        _curParringTime = 0f;
        _hasShot = false;
        _hasSpawnedBullet = false;
        _repeatCounter = 0;

        Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
        dir.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(dir);

        enemy.Animator.Play("FireReady", 0, 0f);
    }

    public override void Execute(Boss1 enemy)
    {
        _curTime += Time.deltaTime;

        if (!_hasShot && _curTime >= _shootDelay)
        {
            Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
            dir.y = 0f;
            enemy.transform.rotation = Quaternion.LookRotation(dir);

            Vector3 from = enemy.RifleShootPos.position;
            Vector3 to = enemy.Target.transform.position;// + new Vector3(0, 0.6f, 0);
            to.y -= 0.1f;

            _midPoint = Vector3.Lerp(from, to, 0.5f);
            _direction = (to - from).normalized;
            _distance = Vector3.Distance(from, to);

            enemy.Animator.Play("Fire", 0, 0f);
            ParingMaker.instance.SpawnBulletParing(_bulletDelay, enemy.gameObject, _midPoint, _distance, _direction);

            _hasShot = true;
            _curParringTime = 0f;
        }

        if (_hasShot)
        {
            _curParringTime += Time.deltaTime;

            if (!_hasSpawnedBullet && _curParringTime >= _bulletDelay)
            {
                enemy.ShootHandler.SpawnBullet(0.1f, _midPoint, _distance, _direction);
                _hasSpawnedBullet = true;

                _repeatCounter++;
                if (_repeatCounter < _maxRepeatCount)
                {
                    _curTime = 0f;
                    _curParringTime = 0f;
                    _hasShot = false;
                    _hasSpawnedBullet = false;
                }
                else
                {
                    enemy.ChangeState(Boss1State.AttackStance);
                }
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
