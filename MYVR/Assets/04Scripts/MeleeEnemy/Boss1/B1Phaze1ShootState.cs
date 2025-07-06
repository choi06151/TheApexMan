using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1Phaze1ShootState : State<Boss1>
{
    private float _standShootWaitTime;
    private float _kneelShootWaitTime;
    private float _parringExistTime;
    
    //공격 횟수 지정
    private int _minShootCount;
    private int _maxShootCount;
    private int _shootCount;
    private int _curShootCount;

    //사격 후 or 사격 애니메이션 및 패링 생성 대기시간
    private float _curWaitTime;
    private float _curShootWaitTime;

    //공격 패링 생성 후 사격 대기시간
    private float _shootDelay;
    private float _curShootDelayTime;

    //사격 준비 시간 - 상태 진입 후 대기시간
    private float _waitBeforeFirstParringTime;

    //사격 종류 지정
    private string _shootAnimClipName;
    private string _shootTriggerName;

    //상태 변수
    private bool _isWaitingAfterShoot;
    private bool _hasShot;
    private bool _hasSpawnedBullet;

    //패링, 공격 생성용
    private Vector3 _midPoint;
    private Vector3 _direction;
    private float _distance;

    //사격 종료 후 대기
    private bool _isWaiting;
    private float _afterShootWaitTime;
    private float _curAfterShootWaitTime;

    public B1Phaze1ShootState(float parringExistTime,float standShootWaitTime,float kneelShootWaitTime,int minRepeatCount,int maxRepeatCount,float shootDelay)
    {
        _parringExistTime = parringExistTime;
        _standShootWaitTime = standShootWaitTime;
        _kneelShootWaitTime = kneelShootWaitTime;
        _minShootCount = minRepeatCount;
        _maxShootCount = maxRepeatCount;
        _shootDelay = shootDelay;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("ShootState");

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        _curShootCount = 0;
        _shootCount = Random.Range(_minShootCount, _maxShootCount);
        _curWaitTime = 0f;
        _isWaitingAfterShoot = false;
        _isWaiting = true;

        if (Random.value > 0.5f)
        {
            _waitBeforeFirstParringTime = _standShootWaitTime;
            _shootAnimClipName = "StandShoot";
            _shootTriggerName = "doStandShoot";
        }
        else
        {
            _waitBeforeFirstParringTime = _kneelShootWaitTime;
            _shootAnimClipName = "KneelShoot";
            _shootTriggerName = "doKneelShoot";
        }

        ResetShootCycle(enemy);
        enemy.Animator.SetTrigger(_shootTriggerName);
    }

    public override void Execute(Boss1 enemy)
    {
        if (Input.GetKeyDown(KeyCode.H)) //표창 날아오는거 감지후 일정확률로 회피
        {
            enemy.ChangeState(Boss1State.Phaze1Roll);
        }

        if (_isWaiting)
        {
            _curWaitTime += Time.deltaTime;
            if (_curWaitTime >= _waitBeforeFirstParringTime)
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
                enemy.ChangeState(Boss1State.Phaze1AttackStance);
                return;
            }
            if (enemy.DamageHandler.IsDamaged)
            {
                enemy.ChangeState(Boss1State.Phaze1Damaged);
                return;
            }
            return;
        }

        if (!_hasShot)
        {
            _curShootWaitTime += Time.deltaTime;

            if (_curShootWaitTime >= 0.1f && _curShootWaitTime < 0.433f)
            {
                Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
                dir.y = 0f;
                enemy.transform.rotation = Quaternion.LookRotation(dir);
            }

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
                _curShootCount++;
        
                if (_curShootCount < _shootCount)
                {
                    ResetShootCycle(enemy);
                }
                else
                {
                    _isWaitingAfterShoot = true;
                    _afterShootWaitTime = Random.Range(2f, 4f);
                    _curAfterShootWaitTime = 0f;
                    if (enemy.AvoidHandler.IsAvoid)
                    {
                        enemy.AvoidHandler.ResetIsAvoid();
                        enemy.DamageHandler.ResetIsDamaged();
                    }
                }
            }
        }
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
