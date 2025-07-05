using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1ShootState : State<Boss1>
{
    private float _standShootWaitTime;
    private float _kneelShootWaitTime;
    private float _shootDelay;
    private float _parringExistTime;

    private int _minRepeatCount;
    private int _maxRepeatCount;
    private int _repeatCount;
    private int _repeatCounter;

    private float _curWaitTime;
    private float _curShootWaitTime;
    private float _curShootDelayTime;

    private float _waitDuration;
    private string _shootAnimClipName;
    private string _shootTriggerName;

    private bool _hasShot;
    private bool _hasSpawnedBullet;

    private Vector3 _midPoint;
    private Vector3 _direction;
    private float _distance;

    private bool _isWaiting;
    private bool _isWaitingAfterShoot;
    private float _afterShootWaitTime;
    private float _curAfterShootWaitTime;

    public B1ShootState(
        float parringExistTime,
        float standShootWaitTime,
        float kneelShootWaitTime,
        int minRepeatCount,
        int maxRepeatCount,
        float shootDelay)
    {
        _parringExistTime = parringExistTime;
        _standShootWaitTime = standShootWaitTime;
        _kneelShootWaitTime = kneelShootWaitTime;
        _minRepeatCount = minRepeatCount;
        _maxRepeatCount = maxRepeatCount;
        _shootDelay = shootDelay;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("ShootState");

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        _repeatCounter = 0;
        _repeatCount = Random.Range(_minRepeatCount, _maxRepeatCount);
        _curWaitTime = 0f;
        _isWaitingAfterShoot = false;
        _isWaiting = true;

        Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
        dir.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(dir);

        if (Random.value > 0.5f)
        {
            _waitDuration = _standShootWaitTime;
            _shootAnimClipName = "StandShoot";
            _shootTriggerName = "doStandShoot";
        }
        else
        {
            _waitDuration = _kneelShootWaitTime;
            _shootAnimClipName = "KneelShoot";
            _shootTriggerName = "doKneelShoot";
        }

        ResetShootCycle(enemy);
        enemy.Animator.SetTrigger(_shootTriggerName);
    }

    public override void Execute(Boss1 enemy)
    {
        if (_isWaiting)
        {
            _curWaitTime += Time.deltaTime;
            if (_curWaitTime >= _waitDuration)
            {
                _isWaiting = false;
            }
            return;
        }

        if (_isWaitingAfterShoot)
        {
            _curAfterShootWaitTime += Time.deltaTime;
            if (_curAfterShootWaitTime >= _afterShootWaitTime)
            {
                enemy.ChangeState(Boss1State.AttackStance);
            }
            return;
        }

        if (!_hasShot)
        {
            _curShootWaitTime += Time.deltaTime;
            if (_curShootWaitTime >= 0.433f)
            {
                Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
                dir.y = 0f;
                enemy.transform.rotation = Quaternion.LookRotation(dir);

                Vector3 from = enemy.RifleShootPos.position;
                Vector3 to = enemy.Target.transform.position;
                to.y -= 0.1f;

                _midPoint = Vector3.Lerp(from, to, 0.5f);
                _direction = (to - from).normalized;
                _distance = Vector3.Distance(from, to);

                enemy.Animator.Play(_shootAnimClipName, 0, 0f);
                ParingMaker.instance.SpawnBulletParing(_parringExistTime, enemy.gameObject, _midPoint, _distance, _direction);

                _hasShot = true;
                _curShootDelayTime = 0f;
            }
        }
        else
        {
            _curShootDelayTime += Time.deltaTime;

            if (!_hasSpawnedBullet && _curShootDelayTime >= _shootDelay)
            {
                enemy.ShootHandler.SpawnBullet(0.1f, _midPoint, _distance, _direction);
                _hasSpawnedBullet = true;
                _repeatCounter++;

                if (_repeatCounter < _repeatCount)
                {
                    ResetShootCycle(enemy);
                }
                else
                {
                    // 사격 끝났을 때 대기 시작
                    _isWaitingAfterShoot = true;
                    _afterShootWaitTime = Random.Range(2f, 4f);
                    _curAfterShootWaitTime = 0f;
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

    private void ResetShootCycle(Boss1 enemy)
    {
        _curShootWaitTime = 0f;
        _curShootDelayTime = 0f;
        _hasShot = false;
        _hasSpawnedBullet = false;
    }
}
